# LetheChat Ren'Py Bridge (v1)
# Localhost HTTP/JSON bridge allowing LetheChat tool-calling to read dialogue,
# inspect selectable and disabled/greyed-out choices, capture native screenshots,
# select choices, and advance dialogue.
#
# Compatible with Ren'Py 7 (Python 2.7) and Ren'Py 8 (Python 3.x).
# Uses `init 999 python hide:` so no bridge runtime objects ever enter renpy.store
# or affect save files / rollback.

init 999 python hide:
    import atexit
    import hashlib
    import json
    import os
    import re
    import sys
    import threading
    import time
    import types
    import uuid

    try:
        import queue as _queue
    except ImportError:
        import Queue as _queue

    try:
        from http.server import BaseHTTPRequestHandler, HTTPServer
        from socketserver import ThreadingMixIn
        from urllib.parse import urlparse, parse_qs
    except ImportError:
        from BaseHTTPServer import BaseHTTPRequestHandler, HTTPServer
        from SocketServer import ThreadingMixIn
        from urlparse import urlparse, parse_qs

    BRIDGE_VERSION = 2
    DEFAULT_PORT = 17823
    MAX_LOG_ENTRIES = 400
    DISCOVERY_FILENAME = "lethe_renpy_bridge.json"
    CONFIG_FILENAME = "lethe_renpy_bridge_config.json"

    # Guard against double initialization on Shift+R reload.
    _EXISTING_MOD_KEY = "_lethe_renpy_bridge_state"
    _tag_re = re.compile(r"\{.*?\}")
    _escape_open_re = re.compile(r"\[\[")

    def _to_text(val):
        if val is None:
            return u""
        try:
            if isinstance(val, bytes):
                return val.decode("utf-8", "replace")
        except Exception:
            pass
        try:
            return u"{}".format(val)
        except Exception:
            try:
                return str(val)
            except Exception:
                return u""

    def _clean_text(raw, do_substitute=True):
        text = _to_text(raw)
        if not text:
            return u""
        if do_substitute:
            try:
                text = _to_text(renpy.substitute(text))
            except Exception:
                pass
        try:
            text = _to_text(renpy.filter_text_tags(text, allow=set()))
        except Exception:
            text = _tag_re.sub(u"", text)
        text = _escape_open_re.sub(u"[", text)
        text = text.replace(u"{{", u"{")
        return text.strip()

    def _clean_choice_caption(raw):
        text = _clean_text(raw, do_substitute=True)
        # Strip leading bullet marker common in visual novels (e.g. Slay the Princess).
        text = text.lstrip(u"\u2022").strip()
        return text

    def _extract_speaker(who):
        if who is None:
            return u"Narrator"
        try:
            if hasattr(who, "name"):
                name = _clean_text(getattr(who, "name", None), do_substitute=True)
                return name if name else u"Narrator"
        except Exception:
            pass
        name = _clean_text(who, do_substitute=True)
        return name if name else u"Narrator"

    class _ThreadingHTTPServer(ThreadingMixIn, HTTPServer):
        daemon_threads = True
        allow_reuse_address = True

    class _LetheBridge(object):
        def __init__(self):
            self.session_id = uuid.uuid4().hex
            self.lock = threading.Lock()
            self.cmd_queue = _queue.Queue()
            self.entries = []
            self.next_seq = 1
            self.last_history_len = 0
            self.last_history_tail = None
            self.server = None
            self.server_thread = None
            self.port = None
            self.discovery_path = os.path.join(config.basedir, DISCOVERY_FILENAME)
            self.config_path = os.path.join(config.basedir, CONFIG_FILENAME)
            self._old_say = None

        def _configured_port(self):
            env_port = os.environ.get("LETHE_RENPY_PORT")
            if env_port:
                try:
                    p = int(env_port)
                    if 1024 <= p <= 65535:
                        return p
                except Exception:
                    pass
            try:
                if os.path.isfile(self.config_path):
                    with open(self.config_path, "r") as f:
                        cfg = json.load(f)
                    p = int(cfg.get("port", DEFAULT_PORT))
                    if 1024 <= p <= 65535:
                        return p
            except Exception:
                pass
            return DEFAULT_PORT

        def _game_name(self):
            try:
                name = _clean_text(getattr(config, "name", None), do_substitute=False)
                if name:
                    return name
            except Exception:
                pass
            return os.path.basename(os.path.normpath(config.basedir)) or u"Ren'Py Game"

        def _game_version(self):
            try:
                return _to_text(getattr(config, "version", u""))
            except Exception:
                return u""

        def _renpy_version(self):
            try:
                return _to_text(getattr(renpy, "version_only", renpy.version()))
            except Exception:
                return u""

        def record_say(self, who, what):
            clean_what = _clean_text(what, do_substitute=True)
            if not clean_what:
                return
            speaker = _extract_speaker(who)
            now = time.time()
            with self.lock:
                if self.entries:
                    last = self.entries[-1]
                    if last["speaker"] == speaker and last["text"] == clean_what:
                        return
                    # Handle `extend "..."` appending text onto the immediately preceding line.
                    if last["speaker"] == speaker and clean_what.startswith(last["text"]) and len(clean_what) > len(last["text"]):
                        last["text"] = clean_what
                        last["timestamp"] = now
                        last["seq"] = self.next_seq
                        self.next_seq += 1
                        return
                entry = {
                    "seq": self.next_seq,
                    "speaker": speaker,
                    "text": clean_what,
                    "timestamp": now,
                }
                self.next_seq += 1
                self.entries.append(entry)
                if len(self.entries) > MAX_LOG_ENTRIES:
                    del self.entries[:-MAX_LOG_ENTRIES]

        def install_hooks(self):
            self._old_say = renpy.exports.say
            bridge = self

            def _hooked_say(who, what, interact=True, *args, **kwargs):
                try:
                    if what is not None:
                        bridge.record_say(who, what)
                except Exception:
                    pass
                return bridge._old_say(who, what, interact=interact, *args, **kwargs)

            renpy.exports.say = _hooked_say
            config.periodic_callbacks.append(self.periodic_tick)
            config.quit_callbacks.append(self.shutdown)
            atexit.register(self.shutdown)

        def start_server(self):
            preferred_port = self._configured_port()
            handler_cls = self._make_handler_class()
            server = None
            for port in (preferred_port, 0):
                try:
                    server = _ThreadingHTTPServer(("127.0.0.1", port), handler_cls)
                    break
                except Exception:
                    server = None
            if server is None:
                return

            self.server = server
            self.port = server.server_address[1]
            self._write_discovery()

            t = threading.Thread(target=self._serve_forever, name="LetheRenpyBridge")
            t.daemon = True
            self.server_thread = t
            t.start()

        def _serve_forever(self):
            try:
                if self.server is not None:
                    self.server.serve_forever(poll_interval=0.2)
            except Exception:
                pass

        def _write_discovery(self):
            payload = {
                "bridge_version": BRIDGE_VERSION,
                "port": self.port,
                "pid": os.getpid(),
                "session_id": self.session_id,
                "game_name": self._game_name(),
                "game_version": self._game_version(),
                "renpy_version": self._renpy_version(),
                "basedir": _to_text(config.basedir),
                "started_at": time.time(),
            }
            try:
                tmp_path = self.discovery_path + ".tmp"
                with open(tmp_path, "w") as f:
                    json.dump(payload, f, indent=2)
                try:
                    if os.path.exists(self.discovery_path):
                        os.remove(self.discovery_path)
                except Exception:
                    pass
                os.rename(tmp_path, self.discovery_path)
            except Exception:
                pass

        def shutdown(self):
            srv = self.server
            self.server = None
            if srv is not None:
                try:
                    srv.shutdown()
                    srv.server_close()
                except Exception:
                    pass
            try:
                if os.path.exists(self.discovery_path):
                    with open(self.discovery_path, "r") as f:
                        info = json.load(f)
                    if info.get("pid") == os.getpid():
                        os.remove(self.discovery_path)
            except Exception:
                pass

        # --- Main-thread execution via periodic_callbacks ---

        def dispatch_main_thread(self, fn, timeout=5.0):
            done = threading.Event()
            box = {"ok": False, "data": None, "error": None}
            self.cmd_queue.put((fn, box, done))
            if not done.wait(timeout):
                return False, None, u"Timed out waiting for Ren'Py main thread (game may be transitioning or busy)."
            return box["ok"], box["data"], box["error"]

        def periodic_tick(self):
            # Process at most one interaction-ending action per tick; read queries drain immediately.
            while True:
                try:
                    fn, box, done = self.cmd_queue.get_nowait()
                except _queue.Empty:
                    return
                end_interaction_value = None
                has_end_value = False
                try:
                    res = fn()
                    if isinstance(res, dict) and res.get("_end_interaction"):
                        end_interaction_value = res.get("_end_value")
                        has_end_value = True
                        box["data"] = res.get("payload")
                    else:
                        box["data"] = res
                    box["ok"] = True
                except Exception as ex:
                    box["ok"] = False
                    box["error"] = _to_text(ex)
                finally:
                    done.set()

                if has_end_value and end_interaction_value is not None:
                    renpy.end_interaction(end_interaction_value)
                    return

        # --- Ren'Py state inspection (runs on main thread) ---

        def _get_history_entries(self, count=20):
            hist = getattr(renpy.store, "_history_list", None) or []
            out = []
            if hist:
                slice_items = hist[-count:] if count > 0 else hist
                for h in slice_items:
                    what = _clean_text(getattr(h, "what", u""), do_substitute=False)
                    if not what:
                        continue
                    who = _extract_speaker(getattr(h, "who", None))
                    out.append({"speaker": who, "text": what})
                return out

            with self.lock:
                slice_items = self.entries[-count:] if count > 0 else self.entries
                for e in slice_items:
                    out.append({"speaker": e["speaker"], "text": e["text"]})
            return out

        def _detect_history_jump(self):
            hist = getattr(renpy.store, "_history_list", None)
            if hist is None:
                return False
            cur_len = len(hist)
            cur_tail = None
            if cur_len > 0:
                last_h = hist[-1]
                cur_tail = (
                    _extract_speaker(getattr(last_h, "who", None)),
                    _clean_text(getattr(last_h, "what", u""), do_substitute=False),
                )
            jumped = False
            if self.last_history_len > 0 and cur_len < self.last_history_len:
                jumped = True
            elif cur_len == self.last_history_len and cur_len > 0 and self.last_history_tail is not None and cur_tail != self.last_history_tail:
                jumped = True
            self.last_history_len = cur_len
            self.last_history_tail = cur_tail
            return jumped

        def _get_choice_screen_and_items(self):
            si = renpy.display.screen.get_screen("choice")
            if si is not None:
                scope = getattr(si, "scope", None) or {}
                if "items" in scope and scope["items"]:
                    return si, "choice", scope["items"]

            si_nvl = renpy.display.screen.get_screen("nvl")
            if si_nvl is not None:
                scope = getattr(si_nvl, "scope", None) or {}
                items = scope.get("items")
                if items:
                    return si_nvl, "nvl", items

            return None, None, None

        def _extract_choices(self):
            si, screen_name, items = self._get_choice_screen_and_items()
            if not items:
                return None, [], []

            selectable = []
            disabled = []
            sig_parts = []
            selectable_idx = 1

            for raw_idx, item in enumerate(items):
                caption = _clean_choice_caption(getattr(item, "caption", u""))
                if not caption:
                    continue
                action = getattr(item, "action", None)
                is_sel = False
                if action is not None:
                    try:
                        is_sel = bool(renpy.is_sensitive(action))
                    except Exception:
                        is_sel = True
                chosen = bool(getattr(item, "chosen", False))
                sig_parts.append(u"{}:{}:{}".format(raw_idx, u"1" if is_sel else u"0", caption))
                if is_sel:
                    selectable.append({
                        "index": selectable_idx,
                        "raw_index": raw_idx,
                        "caption": caption,
                        "chosen": chosen,
                    })
                    selectable_idx += 1
                else:
                    disabled.append({
                        "raw_index": raw_idx,
                        "caption": caption,
                        "chosen": chosen,
                    })

            if not selectable and not disabled:
                return None, [], []

            sig_str = u"\n".join(sig_parts).encode("utf-8", "replace")
            menu_id = hashlib.md5(sig_str).hexdigest()[:12]
            return menu_id, selectable, disabled

        def _extract_current_dialogue(self):
            si_say = renpy.display.screen.get_screen("say")
            if si_say is not None:
                scope = getattr(si_say, "scope", None) or {}
                what = _clean_text(scope.get("what"), do_substitute=True)
                who = _extract_speaker(scope.get("who"))
                if what:
                    return {"speaker": who, "text": what}

            si_nvl = renpy.display.screen.get_screen("nvl")
            if si_nvl is not None:
                scope = getattr(si_nvl, "scope", None) or {}
                dialogue = scope.get("dialogue") or []
                for entry in reversed(dialogue):
                    what = _clean_text(getattr(entry, "what", u""), do_substitute=True)
                    if what:
                        who = _extract_speaker(getattr(entry, "who", None))
                        return {"speaker": who, "text": what}

            return None

        def _extract_input_prompt(self):
            si_inp = renpy.display.screen.get_screen("input")
            if si_inp is None:
                return None
            scope = getattr(si_inp, "scope", None) or {}
            return _clean_text(scope.get("prompt", u""), do_substitute=True)

        def _extract_confirm_message(self):
            si_conf = renpy.display.screen.get_screen("confirm")
            if si_conf is None:
                return None
            scope = getattr(si_conf, "scope", None) or {}
            return _clean_text(scope.get("message", u""), do_substitute=True)

        def _visible_screen_names(self):
            names = []
            try:
                sl = renpy.exports.scene_lists()
                for layer_name, entries in getattr(sl, "layers", {}).items():
                    for sle in entries:
                        d = getattr(sle, "displayable", None)
                        sn = None
                        if isinstance(d, renpy.display.screen.ScreenDisplayable):
                            sn = getattr(d, "screen_name", None)
                        elif layer_name == "screens":
                            sn = getattr(sle, "tag", None) or getattr(sle, "name", None)
                        if isinstance(sn, (list, tuple)) and sn:
                            sn = sn[0]
                        if sn:
                            sn_txt = _to_text(sn)
                            if sn_txt and sn_txt not in names:
                                names.append(sn_txt)
            except Exception:
                pass
            return names

        def _detect_mode(self, has_choices, current_dialogue):
            if renpy.display.screen.get_screen("confirm") is not None:
                return u"confirm"
            if getattr(renpy.store, "main_menu", False):
                return u"main_menu"
            if getattr(renpy.store, "_menu", False):
                return u"game_menu"
            if renpy.display.screen.get_screen("input") is not None:
                return u"input"
            if has_choices:
                return u"choice"
            if current_dialogue is not None or renpy.display.screen.get_screen("say") is not None or renpy.display.screen.get_screen("nvl") is not None:
                return u"dialogue"
            return u"other"

        def _build_state_main(self, since_seq):
            timeline_changed = self._detect_history_jump()
            menu_id, selectable, disabled = self._extract_choices()
            current_dialogue = self._extract_current_dialogue()
            mode = self._detect_mode(bool(selectable or disabled), current_dialogue)

            with self.lock:
                latest_seq = self.next_seq - 1
                if since_seq <= 0:
                    new_lines = list(self.entries[-30:])
                else:
                    new_lines = [e for e in self.entries if e["seq"] > since_seq]

            state = {
                "bridge_version": BRIDGE_VERSION,
                "session_id": self.session_id,
                "game_name": self._game_name(),
                "game_version": self._game_version(),
                "renpy_version": self._renpy_version(),
                "mode": mode,
                "latest_seq": latest_seq,
                "timeline_changed": timeline_changed,
                "new_dialogue": new_lines,
                "current_dialogue": current_dialogue,
                "menu_id": menu_id,
                "selectable_choices": selectable,
                "disabled_choices": disabled,
                "visible_screens": self._visible_screen_names(),
            }

            if mode == u"input":
                state["input_prompt"] = self._extract_input_prompt()
            elif mode == u"confirm":
                state["confirm_message"] = self._extract_confirm_message()

            if timeline_changed:
                state["recent_history"] = self._get_history_entries(10)

            return state

        def _capture_screenshot_main(self, max_dim):
            target_size = None
            try:
                w = int(getattr(config, "screen_width", 1920))
                h = int(getattr(config, "screen_height", 1080))
                if max_dim and max_dim > 0 and (w > max_dim or h > max_dim):
                    scale = float(max_dim) / float(max(w, h))
                    target_size = (max(1, int(round(w * scale))), max(1, int(round(h * scale))))
                else:
                    target_size = (w, h)
            except Exception:
                target_size = None

            png_bytes = renpy.screenshot_to_bytes(target_size)
            if not png_bytes:
                raise RuntimeError("Ren'Py returned empty screenshot (no frame drawn yet).")
            return png_bytes

        def _find_button_action(self, screen_disp, target_action):
            """Locate the Button displayable bound to target_action so game-specific side actions (e.g. add_history) run too."""
            if screen_disp is None or target_action is None:
                return None
            visited = set()
            stack = [screen_disp]
            while stack:
                d = stack.pop()
                if d is None or id(d) in visited:
                    continue
                visited.add(id(d))
                if isinstance(d, renpy.display.behavior.Button):
                    act = getattr(d, "action", None)
                    if act is target_action:
                        return act
                    if isinstance(act, (list, tuple)):
                        for sub in act:
                            if sub is target_action:
                                return act
                try:
                    children = d.visit()
                    if children:
                        for c in children:
                            if c is not None and id(c) not in visited:
                                stack.append(c)
                except Exception:
                    pass
            return None

        def _select_choice_main(self, choice_index, expected_menu_id):
            if getattr(renpy.store, "main_menu", False) or getattr(renpy.store, "_menu", False):
                return {"selected": False, "error": u"Game is currently in a menu screen, not an in-game choice."}
            if renpy.display.screen.get_screen("confirm") is not None:
                return {"selected": False, "error": u"A confirmation dialog is currently open in the game."}

            si, screen_name, items = self._get_choice_screen_and_items()
            menu_id, selectable, disabled = self._extract_choices()
            if not selectable:
                return {"selected": False, "error": u"No selectable choices are currently displayed on screen."}

            if expected_menu_id and menu_id and expected_menu_id != menu_id:
                return {
                    "selected": False,
                    "stale": True,
                    "error": u"The visible choices have changed since the last screen read. Call RenpyReadScreen first.",
                }

            chosen_entry = None
            for entry in selectable:
                if entry["index"] == choice_index:
                    chosen_entry = entry
                    break

            if chosen_entry is None:
                return {
                    "selected": False,
                    "error": u"Choice {} is out of range. Valid selectable choices are 1 to {}.".format(choice_index, len(selectable)),
                }

            raw_item = items[chosen_entry["raw_index"]]
            target_action = getattr(raw_item, "action", None)
            if target_action is None or not renpy.is_sensitive(target_action):
                return {
                    "selected": False,
                    "error": u"Choice {} is disabled/greyed out and cannot be selected.".format(choice_index),
                }

            full_action = self._find_button_action(si, target_action) or target_action
            rv = renpy.run(full_action)

            payload = {
                "selected": True,
                "index": choice_index,
                "caption": chosen_entry["caption"],
                "menu_id": menu_id,
            }

            if rv is not None:
                return {
                    "_end_interaction": True,
                    "_end_value": rv,
                    "payload": payload,
                }
            return payload

        def _advance_dialogue_main(self):
            menu_id, selectable, disabled = self._extract_choices()
            current_dialogue = self._extract_current_dialogue()
            mode = self._detect_mode(bool(selectable or disabled), current_dialogue)

            if mode != u"dialogue":
                return {
                    "advanced": False,
                    "mode": mode,
                    "error": u"Cannot advance dialogue while game is in '{}' mode.".format(mode),
                }

            renpy.display.behavior.queue_event("dismiss")
            return {
                "advanced": True,
                "mode": mode,
                "seq": self.next_seq - 1,
            }

        # --- HTTP request handler ---

        def _make_handler_class(self):
            bridge = self

            class _Handler(BaseHTTPRequestHandler):
                def log_message(self, format, *args):
                    # Silence stdout/stderr request logs inside Ren'Py.
                    return

                def _send_json(self, status_code, obj):
                    body = json.dumps(obj, ensure_ascii=False).encode("utf-8")
                    self.send_response(status_code)
                    self.send_header("Content-Type", "application/json; charset=utf-8")
                    self.send_header("Content-Length", str(len(body)))
                    self.send_header("Connection", "close")
                    self.end_headers()
                    self.wfile.write(body)

                def _send_bytes(self, status_code, content_type, data):
                    self.send_response(status_code)
                    self.send_header("Content-Type", content_type)
                    self.send_header("Content-Length", str(len(data)))
                    self.send_header("Connection", "close")
                    self.end_headers()
                    self.wfile.write(data)

                def _drain_body(self):
                    length = int(self.headers.get("Content-Length", "0") or "0")
                    if length > 0:
                        return self.rfile.read(length)
                    return b""

                def _read_json_body(self):
                    raw = self._drain_body()
                    if not raw:
                        return {}
                    return json.loads(raw.decode("utf-8"))

                def do_GET(self):
                    try:
                        self._handle_get()
                    except Exception as ex:
                        try:
                            self._send_json(500, {"ok": False, "error": _to_text(ex)})
                        except Exception:
                            pass

                def _handle_get(self):
                    parsed = urlparse(self.path)
                    path = parsed.path.rstrip("/") or "/"
                    qs = parse_qs(parsed.query)

                    if path == "/health":
                        self._send_json(200, {
                            "ok": True,
                            "bridge_version": BRIDGE_VERSION,
                            "session_id": bridge.session_id,
                            "pid": os.getpid(),
                            "port": bridge.port,
                            "game_name": bridge._game_name(),
                            "game_version": bridge._game_version(),
                            "renpy_version": bridge._renpy_version(),
                        })
                        return

                    if path == "/state":
                        since = 0
                        try:
                            if "since" in qs and qs["since"]:
                                since = int(qs["since"][0])
                        except Exception:
                            since = 0
                        ok, data, err = bridge.dispatch_main_thread(lambda: bridge._build_state_main(since))
                        if not ok:
                            self._send_json(503, {"ok": False, "error": err})
                            return
                        data["ok"] = True
                        self._send_json(200, data)
                        return

                    if path == "/history":
                        count = 20
                        try:
                            if "count" in qs and qs["count"]:
                                count = max(1, min(100, int(qs["count"][0])))
                        except Exception:
                            count = 20
                        ok, data, err = bridge.dispatch_main_thread(lambda: bridge._get_history_entries(count))
                        if not ok:
                            self._send_json(503, {"ok": False, "error": err})
                            return
                        self._send_json(200, {
                            "ok": True,
                            "game_name": bridge._game_name(),
                            "entries": data,
                        })
                        return

                    if path == "/screenshot":
                        max_dim = 0
                        try:
                            if "maxDim" in qs and qs["maxDim"]:
                                max_dim = max(0, int(qs["maxDim"][0]))
                        except Exception:
                            max_dim = 0
                        ok, png_bytes, err = bridge.dispatch_main_thread(lambda: bridge._capture_screenshot_main(max_dim))
                        if not ok:
                            self._send_json(503, {"ok": False, "error": err})
                            return
                        self._send_bytes(200, "image/png", png_bytes)
                        return

                    self._send_json(404, {"ok": False, "error": u"Unknown endpoint."})

                def do_POST(self):
                    try:
                        self._handle_post()
                    except Exception as ex:
                        try:
                            self._send_json(500, {"ok": False, "error": _to_text(ex)})
                        except Exception:
                            pass

                def _handle_post(self):
                    parsed = urlparse(self.path)
                    path = parsed.path.rstrip("/") or "/"

                    if path == "/select":
                        try:
                            body = self._read_json_body()
                            choice_index = int(body.get("index", 0))
                            expected_menu_id = body.get("menu_id")
                        except Exception as ex:
                            self._send_json(400, {"ok": False, "error": u"Invalid JSON payload: {}".format(ex)})
                            return

                        ok, data, err = bridge.dispatch_main_thread(
                            lambda: bridge._select_choice_main(choice_index, expected_menu_id)
                        )
                        if not ok:
                            self._send_json(503, {"ok": False, "error": err})
                            return
                        data["ok"] = bool(data.get("selected", False))
                        self._send_json(200, data)
                        return

                    if path == "/advance":
                        # Always drain any request body before closing the HTTP/1.0 socket
                        # so Windows TCP does not emit RST on unread bytes.
                        self._drain_body()
                        ok, data, err = bridge.dispatch_main_thread(bridge._advance_dialogue_main)
                        if not ok:
                            self._send_json(503, {"ok": False, "error": err})
                            return
                        data["ok"] = bool(data.get("advanced", False))
                        self._send_json(200, data)
                        return

                    self._drain_body()
                    self._send_json(404, {"ok": False, "error": u"Unknown endpoint."})

            return _Handler

    # Clean up previous bridge instance if Shift+R reloaded scripts.
    prev_mod = sys.modules.get(_EXISTING_MOD_KEY)
    if prev_mod is not None:
        prev_bridge = getattr(prev_mod, "bridge", None)
        if prev_bridge is not None and hasattr(prev_bridge, "shutdown"):
            try:
                prev_bridge.shutdown()
            except Exception:
                pass

    _bridge = _LetheBridge()
    _state_mod = types.ModuleType(_EXISTING_MOD_KEY)
    _state_mod.bridge = _bridge
    sys.modules[_EXISTING_MOD_KEY] = _state_mod
    _bridge.install_hooks()
    _bridge.start_server()
