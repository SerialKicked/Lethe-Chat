/* LetheChat chat log renderer.
   The app drives this page with JSON commands over the WebView2 message bridge
   (chrome.webview.postMessage / 'message' event). The page owns the DOM: it builds
   message rows, applies streaming updates, renders tool-call cards, manages scroll.
   All HTML payloads arrive pre-rendered (Markdig on the app side); this script never
   parses markdown itself. */
(function () {
    'use strict';

    var container = document.getElementById('chatContainer');
    var jumpBtn = document.getElementById('jump-bottom');
    var bridge = (window.chrome && window.chrome.webview) ? window.chrome.webview : null;
    var hasHljs = typeof window.hljs !== 'undefined';

    var ICONS = {
        pencil: '<svg viewBox="0 0 16 16"><path d="M12.146.146a.5.5 0 0 1 .708 0l3 3a.5.5 0 0 1 0 .708l-10 10a.5.5 0 0 1-.168.11l-5 2a.5.5 0 0 1-.65-.65l2-5a.5.5 0 0 1 .11-.168l10-10zM11.207 2.5 13.5 4.793 14.793 3.5 12.5 1.207 11.207 2.5zm1.586 3L10.5 3.207 4 9.707V10h.5a.5.5 0 0 1 .5.5v.5h.5a.5.5 0 0 1 .5.5v.5h.293l6.5-6.5zm-9.761 5.175-.106.106-1.528 3.821 3.821-1.528.106-.106A.5.5 0 0 1 5 12.5V12h-.5a.5.5 0 0 1-.5-.5V11h-.5a.5.5 0 0 1-.468-.325z"/></svg>',
        copy: '<svg viewBox="0 0 16 16"><path d="M4 1.5H3a2 2 0 0 0-2 2V14a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V3.5a2 2 0 0 0-2-2h-1v1h1a1 1 0 0 1 1 1V14a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1V3.5a1 1 0 0 1 1-1h1v-1z"/><path d="M9.5 1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-3a.5.5 0 0 1-.5-.5v-1a.5.5 0 0 1-.5-.5v-1a.5.5 0 0 1 .5-.5h3zm-3-1A1.5 1.5 0 0 0 5 1.5v1A1.5 1.5 0 0 0 6.5 4h3A1.5 1.5 0 0 0 11 2.5v-1A1.5 1.5 0 0 0 9.5 0h-3z"/></svg>',
        wrench: '<svg viewBox="0 0 512 512"><path d="M352 320c88.4 0 160-71.6 160-160 0-17.7-2.8-34.7-7.9-50.8-1.6-5.1-7.7-6.6-11.8-3.4L384 192c-6.5 6.5-17.7 1.9-19.8-6.8l-8-32c-2-8.7 2.7-17.4 10.5-21.1l54.3-27.2c4.3-2.2 5.8-7.6 3.1-11.6C407.4 65.5 380.3 48 352 48c-88.4 0-160 71.6-160 160 0 8.8.7 17.5 2.1 25.9L25.9 402.1c-8.7 8.7-8.7 22.8 0 31.5l62.6 62.6c8.7 8.7 22.8 8.7 31.5 0L288.2 328c8.4 1.4 17.1 2.1 25.9 2.1z"/></svg>'
    };

    // ---------- generic helpers ----------

    function el(tag, className, text) {
        var node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined && text !== null) node.textContent = text;
        return node;
    }

    function findMessage(guid) {
        return container.querySelector('.msg[data-guid="' + guid + '"]');
    }

    function prettyJson(text) {
        if (!text) return '';
        try {
            return JSON.stringify(JSON.parse(text), null, 2);
        } catch (e) {
            return text;
        }
    }

    function postProcessCode(root) {
        // Wrap code blocks in a container with a copy button, highlight when a language is known.
        var blocks = root.querySelectorAll('pre');
        for (var i = 0; i < blocks.length; i++) {
            var pre = blocks[i];
            if (pre.parentElement && pre.parentElement.classList.contains('codeblock')) continue;
            var wrapper = el('div', 'codeblock');
            pre.parentNode.insertBefore(wrapper, pre);
            wrapper.appendChild(pre);
            var btn = el('button', 'code-copy', 'copy');
            btn.type = 'button';
            wrapper.appendChild(btn);
            var code = pre.querySelector('code');
            if (hasHljs && code && code.className.indexOf('language-') === 0) {
                try { window.hljs.highlightElement(code); } catch (e) { /* unknown language */ }
            }
        }
    }

    function copyText(text, feedbackEl) {
        var done = function () {
            if (!feedbackEl) return;
            feedbackEl.classList.add('is-copied');
            setTimeout(function () { feedbackEl.classList.remove('is-copied'); }, 900);
        };
        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(text).then(done, function () { });
        }
    }

    // ---------- smart scrolling ----------

    var stickToBottom = true;
    var hideJump = false;

    function nearBottom() {
        var doc = document.scrollingElement || document.documentElement;
        return doc.scrollHeight - doc.scrollTop - doc.clientHeight < 80;
    }

    function scrollToBottom() {
        var doc = document.scrollingElement || document.documentElement;
        doc.scrollTop = doc.scrollHeight;
        stickToBottom = true;
        updateJumpBtn();
    }

    function maybeScroll(force) {
        if (force || stickToBottom) scrollToBottom();
        else updateJumpBtn();
    }

    function updateJumpBtn() {
        jumpBtn.classList.toggle('is-visible', !hideJump && !stickToBottom);
    }

    window.addEventListener('scroll', function () {
        stickToBottom = nearBottom();
        updateJumpBtn();
    }, { passive: true });

    jumpBtn.addEventListener('click', function () { scrollToBottom(); });

    // ---------- message construction ----------

    function buildMessage(msg) {
        var row = el('div', 'msg msg-' + (msg.role || 'system'));
        row.setAttribute('data-guid', msg.guid);

        var portrait = el('div', 'msg-portrait');
        var img = el('img');
        img.src = 'https://appassets.test/img/' + (msg.icon || 'gears.png');
        img.alt = '';
        portrait.appendChild(img);
        row.appendChild(portrait);

        var body = el('div', 'msg-body');

        var meta = el('div', 'msg-meta');
        meta.appendChild(el('span', 'msg-author', msg.author || ''));
        meta.appendChild(el('span', 'msg-time', msg.time || ''));

        var actions = el('span', 'msg-actions');
        var copyBtn = el('button', 'msg-action');
        copyBtn.type = 'button';
        copyBtn.title = 'Copy message';
        copyBtn.innerHTML = ICONS.copy;
        copyBtn.setAttribute('data-act', 'copy');
        actions.appendChild(copyBtn);
        if (!msg.locked) {
            var editBtn = el('button', 'msg-action');
            editBtn.type = 'button';
            editBtn.title = 'Edit message';
            editBtn.innerHTML = ICONS.pencil;
            editBtn.setAttribute('data-act', 'edit');
            actions.appendChild(editBtn);
        }
        meta.appendChild(actions);
        body.appendChild(meta);
        if (msg.locked) row.setAttribute('data-locked', '1');

        // Thinking block (collapsible); assistant-only, hidden until it has content.
        if ((msg.role || 'assistant') === 'assistant' || msg.thinkHtml) {
            var think = el('details', 'msg-think is-empty');
            var summary = el('summary', null, msg.thinkLabel || 'Thinking');
            think.appendChild(summary);
            think.appendChild(el('div', 'msg-think-content'));
            body.appendChild(think);
        }

        body.appendChild(el('div', 'tool-cards'));

        var text = el('div', 'msg-text');
        text.innerHTML = msg.html || '';
        body.appendChild(text);

        if (msg.imagesHtml) {
            var imgs = el('div', 'msg-images');
            imgs.innerHTML = msg.imagesHtml;
            body.appendChild(imgs);
        }

        row.appendChild(body);

        if (msg.thinkHtml) setThink(row, msg.thinkHtml);
        if (msg.toolCalls) {
            for (var i = 0; i < msg.toolCalls.length; i++) upsertToolCard(row, msg.toolCalls[i]);
        }
        postProcessCode(text);
        return row;
    }

    function setThink(row, thinkHtml) {
        var think = row.querySelector('.msg-think');
        var target = row.querySelector('.msg-think-content');
        if (!think || !target) return;
        target.innerHTML = thinkHtml || '';
        think.classList.toggle('is-empty', !thinkHtml);
    }

    // ---------- tool cards ----------

    function cardKey(call) {
        // Some backends emit calls without an id: fall back to the name so the card is still addressable.
        return (call.callId && call.callId.length) ? call.callId : 'name:' + (call.name || '');
    }

    function upsertToolCard(row, call) {
        var cards = row.querySelector('.tool-cards');
        if (!cards) return;
        var key = cardKey(call);
        var card = cards.querySelector('.tool-card[data-call-key="' + key + '"]');
        if (!card) {
            card = el('div', 'tool-card');
            card.setAttribute('data-call-key', key);

            var head = el('div', 'tool-card-head');
            var glyph = el('span', 'tool-glyph');
            glyph.innerHTML = ICONS.wrench;
            head.appendChild(glyph);
            head.appendChild(el('span', 'tool-name', call.name || 'tool'));
            head.appendChild(el('span', 'tool-spinner'));
            head.appendChild(el('span', 'tool-pill', 'running'));
            head.appendChild(el('span', 'tool-chevron', '\u203A'));
            head.addEventListener('click', function () { card.classList.toggle('is-open'); });
            card.appendChild(head);

            var detail = el('div', 'tool-card-detail');
            detail.appendChild(el('div', 'tool-section', 'Arguments'));
            var argsPre = el('pre');
            argsPre.className = 'tool-args';
            detail.appendChild(argsPre);
            detail.appendChild(el('div', 'tool-section', 'Result'));
            var resPre = el('pre');
            resPre.className = 'tool-result';
            detail.appendChild(resPre);
            var imgBox = el('div', 'tool-images');
            detail.appendChild(imgBox);
            card.appendChild(detail);
            cards.appendChild(card);
        }
        fillToolCard(card, call);
    }

    function fillToolCard(card, call) {
        var argsPre = card.querySelector('.tool-args');
        if (call.args !== undefined && call.args !== null) argsPre.textContent = prettyJson(call.args);

        var running = !call.done;
        card.classList.toggle('is-running', running);
        card.classList.toggle('is-ok', !running && !!call.success);
        card.classList.toggle('is-err', !running && !call.success);

        var pill = card.querySelector('.tool-pill');
        if (running) {
            pill.textContent = 'running';
        } else if (call.success) {
            pill.textContent = (call.durationMs !== undefined && call.durationMs !== null)
                ? call.durationMs + ' ms'
                : 'done';
        } else {
            pill.textContent = 'failed';
        }

        var resPre = card.querySelector('.tool-result');
        var resText = call.success ? call.result : (call.error || call.result || '');
        if (resText) resPre.textContent = prettyJson(resText);

        if (call.imagesHtml) {
            var imgBox = card.querySelector('.tool-images');
            imgBox.innerHTML = call.imagesHtml;
        }
    }

    // ---------- command handlers ----------

    var handlers = {
        init: function (cmd) { handlers.theme(cmd); },

        theme: function (cmd) {
            if (cmd.fontSize) document.documentElement.style.setProperty('--fs', cmd.fontSize + 'px');
            if (cmd.background) {
                document.body.style.backgroundImage =
                    "url('https://appassets.test/background/" + encodeURIComponent(cmd.background) + "')";
            }
        },

        reset: function (cmd) {
            handlers.theme(cmd);
            if (cmd.hideJump !== undefined) hideJump = !!cmd.hideJump;
            container.textContent = '';
            var msgs = cmd.messages || [];
            if (msgs.length === 0 && cmd.emptyText) {
                container.appendChild(el('div', 'chat-empty', cmd.emptyText));
            } else {
                for (var i = 0; i < msgs.length; i++) container.appendChild(buildMessage(msgs[i]));
            }
            if (cmd.scrollToTop) {
                var doc = document.scrollingElement || document.documentElement;
                doc.scrollTop = 0;
                stickToBottom = false;
                updateJumpBtn();
            } else {
                scrollToBottom();
            }
        },

        append: function (cmd) {
            if (!cmd.message || !cmd.message.guid) return;
            if (findMessage(cmd.message.guid)) return;
            container.appendChild(buildMessage(cmd.message));
            maybeScroll();
        },

        update: function (cmd) {
            var row = findMessage(cmd.guid);
            if (!row) return;
            if (cmd.html !== undefined && cmd.html !== null) {
                var text = row.querySelector('.msg-text');
                text.innerHTML = cmd.html;
                postProcessCode(text);
            }
            if (cmd.thinkHtml !== undefined) setThink(row, cmd.thinkHtml);
            if (cmd.newGuid) row.setAttribute('data-guid', cmd.newGuid);
            maybeScroll();
        },

        remove: function (cmd) {
            var row = findMessage(cmd.guid);
            if (row) row.remove();
        },

        removeLast: function () {
            var last = container.querySelector('.msg:last-of-type');
            if (last) last.remove();
        },

        toolStart: function (cmd) {
            var row = findMessage(cmd.guid);
            if (!row || !cmd.call) return;
            cmd.call.done = false;
            upsertToolCard(row, cmd.call);
            maybeScroll();
        },

        toolEnd: function (cmd) {
            // Be lenient about the row: cards are looked up by call key across the whole log.
            var key = (cmd.callId && cmd.callId.length) ? cmd.callId : 'name:' + (cmd.name || '');
            var card = container.querySelector('.tool-card[data-call-key="' + key + '"]');
            var payload = {
                callId: cmd.callId,
                name: cmd.name,
                args: cmd.args,
                success: cmd.success,
                result: cmd.result,
                error: cmd.error,
                durationMs: cmd.durationMs,
                imagesHtml: cmd.imagesHtml,
                done: true
            };
            if (!card) {
                var row = findMessage(cmd.guid);
                if (!row) return;
                upsertToolCard(row, payload);
                return;
            }
            fillToolCard(card, payload);
            maybeScroll();
        }
    };

    function dispatch(cmd) {
        if (!cmd || !cmd.type) return;
        var handler = handlers[cmd.type];
        if (!handler) return;
        try { handler(cmd); } catch (err) { console.error('chat command failed', cmd.type, err); }
    }

    // Escape hatch for the host app and for tests: window.__letheChat.dispatch({...})
    window.__letheChat = { dispatch: dispatch };

    if (bridge) {
        bridge.addEventListener('message', function (e) {
            dispatch(e.data);
        });
        bridge.postMessage({ type: 'ready' });
    }

    // ---------- user interaction ----------

    // Edit on double-click (anywhere on the message except interactive elements), and through the action buttons.
    container.addEventListener('dblclick', function (event) {
        if (!bridge) return;
        var t = event.target;
        if (t && t.closest && t.closest('.chat-thumb, button, a, .tool-card-head, summary')) return;
        var row = t && t.closest ? t.closest('.msg') : null;
        if (!row || row.getAttribute('data-locked')) return;
        bridge.postMessage({ type: 'EditMessage', guid: row.getAttribute('data-guid') });
    });

    container.addEventListener('click', function (event) {
        var t = event.target;
        if (!t) return;

        var thumb = t.closest ? t.closest('.chat-thumb') : null;
        if (thumb) {
            var url = thumb.getAttribute('data-full');
            if (url) showImageLightbox(url);
            return;
        }

        var copyBlock = t.closest ? t.closest('.code-copy') : null;
        if (copyBlock) {
            var pre = copyBlock.parentElement ? copyBlock.parentElement.querySelector('pre') : null;
            if (pre) copyText(pre.textContent || '', copyBlock);
            return;
        }

        var action = t.closest ? t.closest('.msg-action') : null;
        if (action) {
            var row = action.closest('.msg');
            if (!row) return;
            if (action.getAttribute('data-act') === 'copy') {
                var textEl = row.querySelector('.msg-text');
                copyText(textEl ? textEl.innerText : '', action);
            } else if (action.getAttribute('data-act') === 'edit' && bridge) {
                bridge.postMessage({ type: 'EditMessage', guid: row.getAttribute('data-guid') });
            }
        }
    });

    // ---------- lightbox ----------

    function showImageLightbox(url) {
        var lb = document.getElementById('img-lightbox');
        if (!lb) {
            lb = el('div');
            lb.id = 'img-lightbox';
            lb.appendChild(el('img'));
            lb.addEventListener('click', function () {
                lb.style.display = 'none';
                lb.querySelector('img').src = '';
            });
            document.body.appendChild(lb);
        }
        lb.querySelector('img').src = url;
        lb.style.display = 'flex';
    }

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') {
            var lb = document.getElementById('img-lightbox');
            if (lb && lb.style.display !== 'none') {
                lb.style.display = 'none';
                lb.querySelector('img').src = '';
            }
        }
    });

    // ---------- standalone demo (no WebView2 bridge, ?demo in the URL) ----------

    if (!bridge && location.search.indexOf('demo') >= 0) {
        handlers.theme({ fontSize: 15 });
        handlers.reset({
            messages: [
                {
                    guid: 'm1', role: 'user', icon: 'user.png', author: 'EsKa', time: '14:20',
                    html: '<p>Hey! Can you check what the weather is like in <em>Tokyo</em> right now, then show me a small JavaScript function that formats it nicely?</p>'
                },
                {
                    guid: 'm2', role: 'assistant', icon: 'Assistant.png', author: 'Assistant', time: '14:20',
                    thinkLabel: 'Assistant\'s thinking',
                    thinkHtml: '<p>The user wants live weather. I should call the weather tool first, then write the snippet. Tokyo is a well-covered location, no ambiguity.</p>',
                    html: '<p>Sure — let me grab that for you.</p>',
                    toolCalls: [
                        { callId: 'c1', name: 'get_weather', args: '{"city":"Tokyo","units":"metric"}', done: false }
                    ]
                },
                {
                    guid: 'm3', role: 'assistant', icon: 'Assistant.png', author: 'Assistant', time: '14:21',
                    thinkLabel: 'Assistant\'s thinking',
                    html: '<p>It is currently <strong>18\u00B0C and clear</strong> in Tokyo. Here is the formatter:</p><pre><code class="language-js">function formatWeather(city, data) {\n  return `${city}: ${data.temp}\u00B0C, ${data.sky}`;\n}\n\nconsole.log(formatWeather("Tokyo", { temp: 18, sky: "clear" }));</code></pre><p>Want me to adapt it for a specific API response shape?</p>',
                    toolCalls: [
                        {
                            callId: 'c1', name: 'get_weather', args: '{"city":"Tokyo","units":"metric"}',
                            result: '{"temp":18,"sky":"clear","humidity":0.42,"wind_kph":9}',
                            success: true, durationMs: 312, done: true
                        },
                        {
                            callId: 'c2', name: 'web_search', args: '{"query":"tokyo weather annual averages"}',
                            error: 'HTTP 503: search provider unavailable',
                            success: false, durationMs: 1204, done: true
                        }
                    ]
                },
                {
                    guid: 'm4', role: 'tool', icon: 'tools.png', author: 'Tool activity', time: '14:21',
                    html: '', locked: true,
                    toolCalls: [
                        {
                            callId: 'c9', name: 'read_file', args: '{"path":"notes/tokyo.md"}',
                            result: '{"ok":true,"bytes":342}', success: true, durationMs: 8, done: true
                        }
                    ]
                },
                {
                    guid: 'm5', role: 'system', icon: 'gears.png', author: 'System', time: '14:22',
                    html: '<p><em>Session saved.</em></p>'
                }
            ]
        });
        // long filler to exercise the jump-to-bottom button
        for (var i = 0; i < 12; i++) {
            handlers.append({
                message: {
                    guid: 'f' + i, role: i % 2 ? 'assistant' : 'user',
                    icon: i % 2 ? 'Assistant.png' : 'user.png',
                    author: i % 2 ? 'Assistant' : 'EsKa', time: '14:2' + (i % 10),
                    html: '<p>Filler message ' + i + ' to make the log long enough to scroll. <em>Emphasis</em> and <strong>strong</strong> styling check.</p>'
                }
            });
        }
    }
})();
