using LetheAISharp;
using LetheAISharp.Files;
using LetheAISharp.LLM;
using LetheChat.Files;
using LetheChat.Forms;
using Markdig;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace LetheChat
{
    public static class HelpTool
    {
        public static string? Tip<T>(string propertyName) => typeof(T).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
        ?.GetCustomAttribute<DescriptionAttribute>()
        ?.Description;

        public static void ApplyTooltip(ToolTip tipmanager, Control target, string? tip)
        {
            if (string.IsNullOrEmpty(tip))
                return;
            tipmanager.SetToolTip(target, tip);
            foreach (Control child in target.Controls)
            {
                tipmanager.SetToolTip(child, tip);
                foreach (Control grandChild in child.Controls)
                    tipmanager.SetToolTip(grandChild, tip);
            }
        }

        public static void ApplyTooltip<T>(ToolTip tipmanager, Control target, string propertyName)
        {
            var tip = Tip<T>(propertyName);
            if (string.IsNullOrEmpty(tip))
                return;
            tipmanager.SetToolTip(target, tip);
            foreach (Control child in target.Controls)
            {
                tipmanager.SetToolTip(child, tip);
                foreach (Control grandChild in child.Controls)
                    tipmanager.SetToolTip(grandChild, tip);
            }
        }
    }

    /// <summary>
    /// Drives the chat WebView2. The page (data/webchat/chat.html) is a small self-contained renderer:
    /// it loads once, signals "ready", and from then on every change arrives as a JSON command
    /// (append/update/remove/reset/toolStart/toolEnd/theme) posted with PostWebMessageAsJson. Markdown
    /// is rendered here with Markdig and travels as HTML inside those commands; the page never re-parses
    /// markdown and C# never builds JS string literals. Commands sent before the page is ready are
    /// queued and flushed in order when it signals.
    /// </summary>
    public class WebUI(Form form, WebView2 webview, bool readOnly = false)
    {
        /// <summary>
        /// Custom markdown pipeline with extensions
        /// </summary>
        public static MarkdownPipeline CustomMarkDownPipeline { get; } = new MarkdownPipelineBuilder()
            .UseSoftlineBreakAsHardlineBreak().UseAdvancedExtensions()
            .UseEmojiAndSmiley()
            .UseAutoLinks()
            .Use(new QuoteColorExtension())
            .Build();

        private const string PageUrl = "https://appassets.test/webchat/chat.html";

        private readonly WebView2 web_chat = webview;
        private readonly Form ownerForm = form;
        private readonly bool _readOnly = readOnly;

        /// <summary>
        /// Helper method to use Invoke with async methods
        /// </summary>
        private Task<bool> InvokeAsync(Func<Task> func)
        {
            // Completed on the UI thread: without RunContinuationsAsynchronously, every caller awaiting this with
            // ConfigureAwait(false) (RunDom, the edit pump, engine event handlers) would continue inline on the UI thread.
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            if (ownerForm.IsDisposed || ownerForm.Disposing)
            {
                tcs.SetResult(false);
                return tcs.Task;
            }
            ownerForm.BeginInvoke(new Action(async () =>
            {
                try
                {
                    if (!ownerForm.IsDisposed && !ownerForm.Disposing)
                        await func();
                    tcs.SetResult(true);
                }
                catch (ObjectDisposedException)
                {
                    tcs.SetResult(false);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            }));
            return tcs.Task;
        }

        #region *** DOM operation serialization ***

        // Every operation touching the page goes through RunDom: they run one at a time, in arrival order,
        // on the UI thread. PostWebMessageAsJson preserves that order on the page side, so the DOM state
        // mirrored in _onScreen always matches what the page has (or will have once the queue flushes).
        private readonly SemaphoreSlim _domGate = new(1, 1);

        private async Task RunDom(Func<Task> op)
        {
            await _domGate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (ownerForm.IsDisposed || ownerForm.Disposing || web_chat.IsDisposed)
                    return;
                if (ownerForm.InvokeRequired)
                    await InvokeAsync(op).ConfigureAwait(false);
                else
                    await op();
            }
            catch (ObjectDisposedException)
            {
                // Form or WebView2 was closed while an async DOM operation was in flight.
            }
            finally
            {
                _domGate.Release();
            }
        }

        private Task RunDom(Action op) => RunDom(() =>
        {
            op();
            return Task.CompletedTask;
        });

        #endregion

        #region *** Page readiness and command queue ***

        // True once the page has loaded and signaled "ready". Until then commands queue up and flush
        // in order on the ready signal, so callers never need to care about navigation timing.
        private bool _pageReady;
        private readonly Queue<string> _pendingCommands = new();

        /// <summary> Guids of the messages currently on the page, in display order. </summary>
        private readonly List<string> _onScreen = [];

        /// <summary> Runs inside the gate. Queues when the page is not up yet. </summary>
        private void SendCore(string json)
        {
            if (web_chat.IsDisposed)
                return;
            if (!_pageReady || web_chat.CoreWebView2 == null)
            {
                _pendingCommands.Enqueue(json);
                return;
            }
            web_chat.CoreWebView2.PostWebMessageAsJson(json);
        }

        /// <summary>
        /// Serializes and posts a command to the page. <paramref name="beforeSend"/> mutates mirrored
        /// DOM state (and runs whether or not the command ends up queued: a queued command still lands).
        /// </summary>
        private Task PostAsync(object command, Action? beforeSend = null)
        {
            var json = WebChatProtocol.Serialize(command);
            return RunDom(() =>
            {
                beforeSend?.Invoke();
                SendCore(json);
            });
        }

        private object BuildThemeCommand(string type) => new
        {
            type,
            fontSize = Program.Settings.FontSize,
            background = Program.Settings.BackgroundFile
        };

        /// <summary> Reapplies font size and background to the page without touching the messages. </summary>
        public Task ApplyTheme() => PostAsync(BuildThemeCommand("theme"));

        /// <summary> Runs on the page's "ready" signal: apply the theme, then flush queued commands. </summary>
        private Task OnPageReady() => RunDom(() =>
        {
            if (_pageReady || web_chat.CoreWebView2 == null)
                return;
            _pageReady = true;
            web_chat.CoreWebView2.PostWebMessageAsJson(WebChatProtocol.Serialize(BuildThemeCommand("init")));
            while (_pendingCommands.Count > 0)
                web_chat.CoreWebView2.PostWebMessageAsJson(_pendingCommands.Dequeue());
        });

        #endregion

        #region *** Live message tracking ***

        // The "live" message is the placeholder of the response being generated. Streaming edits address it by guid
        // (never "the last message"), so an edit that arrives late - after a cancel, a reload, or once the message got its
        // final guid - finds nothing and is dropped instead of overwriting an unrelated message.
        private readonly object _liveLock = new();
        private Guid _liveGuid = Guid.Empty;

        /// <summary>
        /// Guid of the message currently being generated on screen, or <see cref="Guid.Empty"/> when there is none.
        /// </summary>
        public Guid LiveMessageGuid
        {
            get { lock (_liveLock) return _liveGuid; }
        }

        private void SetLive(Guid guid)
        {
            lock (_liveLock) _liveGuid = guid;
        }

        private void ClearLiveIf(Guid guid)
        {
            lock (_liveLock)
            {
                if (_liveGuid == guid)
                    _liveGuid = Guid.Empty;
            }
        }

        #endregion

        /// <summary>
        /// Removes the last message element of the page (reroll / delete-last). For a message you know the guid of, prefer <see cref="RemoveMessage"/>.
        /// </summary>
        public Task RemoveLastMessage() => PostAsync(new { type = "removeLast" }, () =>
        {
            if (_onScreen.Count > 0)
                _onScreen.RemoveAt(_onScreen.Count - 1);
        });

        /// <summary>
        /// Removes the message with the given guid from the page (no effect on the chat history).
        /// </summary>
        /// <returns>true if the message was on the page</returns>
        public async Task<bool> RemoveMessage(Guid messageGuid)
        {
            var found = false;
            var key = messageGuid.ToString();
            await PostAsync(new { type = "remove", guid = key }, () => found = _onScreen.Remove(key));
            ClearLiveIf(messageGuid);
            return found;
        }

        #region *** Message edits (coalesced) ***

        // Streaming edits are produced faster than the page can apply them. Instead of piling them up, edits for the same
        // message that are still waiting are merged (the newest wins). A "final" edit (one that renames the message to its
        // history guid) is never overwritten by a streaming edit, and edits for different messages are never merged.
        private sealed class PendingEdit(string messageHtml, string thinkingHtml, Guid? newGuid, Guid target)
        {
            public string MessageHtml { get; private set; } = messageHtml;
            public string ThinkingHtml { get; private set; } = thinkingHtml;
            public Guid? NewGuid { get; private set; } = newGuid;
            public Guid Target { get; } = target;
            public TaskCompletionSource<bool> Done { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

            public void Update(string messageHtml, string thinkingHtml, Guid? newGuid)
            {
                MessageHtml = messageHtml;
                ThinkingHtml = thinkingHtml;
                NewGuid = newGuid;
            }
        }

        private readonly object _editLock = new();
        private readonly List<PendingEdit> _editQueue = [];
        private bool _editPumpRunning;

        /// <summary>
        /// Replaces the content of a message on the page. The message is addressed by guid: <paramref name="targetGuid"/>, or
        /// the live (being generated) message when omitted. If that message is not on the page (cancelled, reloaded, already
        /// finalized) nothing is touched and false is returned: it never falls back to "the last message".
        /// </summary>
        /// <param name="message">markdown of the message</param>
        /// <param name="thinking">markdown of the thinking block</param>
        /// <param name="newGuid">when set, the message element is renamed to this guid (final edit, it becomes the history message)</param>
        /// <param name="targetGuid">message to edit; defaults to <see cref="LiveMessageGuid"/></param>
        /// <returns>true if the edit was applied</returns>
        public async Task<bool> EditMessage(string message, string? thinking = null, Guid? newGuid = null, Guid? targetGuid = null)
        {
            var target = targetGuid ?? LiveMessageGuid;
            if (target == Guid.Empty)
                return false;

            var messageHtml = Markdown.ToHtml(message, CustomMarkDownPipeline);
            var thinkingHtml = !string.IsNullOrEmpty(thinking)
                ? Markdown.ToHtml(thinking, CustomMarkDownPipeline)
                : string.Empty;

            Task<bool> waiter;
            var startPump = false;
            lock (_editLock)
            {
                var tail = _editQueue.Count > 0 ? _editQueue[^1] : null;
                if (tail != null && tail.Target == target && tail.NewGuid == null)
                {
                    // merge into the waiting streaming edit (a final edit simply makes it final)
                    tail.Update(messageHtml, thinkingHtml, newGuid);
                    waiter = tail.Done.Task;
                }
                else if (tail != null && tail.Target == target && tail.NewGuid != null && newGuid == null)
                {
                    // a streaming edit that trails the final one: obsolete
                    waiter = tail.Done.Task;
                }
                else
                {
                    var edit = new PendingEdit(messageHtml, thinkingHtml, newGuid, target);
                    _editQueue.Add(edit);
                    waiter = edit.Done.Task;
                    if (!_editPumpRunning)
                    {
                        _editPumpRunning = true;
                        startPump = true;
                    }
                }
            }
            if (startPump)
                _ = PumpEditsAsync();
            return await waiter.ConfigureAwait(false);
        }

        private async Task PumpEditsAsync()
        {
            while (true)
            {
                PendingEdit edit;
                lock (_editLock)
                {
                    if (_editQueue.Count == 0)
                    {
                        _editPumpRunning = false;
                        return;
                    }
                    edit = _editQueue[0];
                    _editQueue.RemoveAt(0);
                }
                var ok = false;
                try
                {
                    ok = await ApplyEditAsync(edit).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error while editing a message: {ex}");
                }
                edit.Done.TrySetResult(ok);
            }
        }

        private async Task<bool> ApplyEditAsync(PendingEdit edit)
        {
            var applied = false;
            var key = edit.Target.ToString();
            await PostAsync(new
            {
                type = "update",
                guid = key,
                html = edit.MessageHtml,
                thinkHtml = edit.ThinkingHtml,
                newGuid = edit.NewGuid?.ToString()
            }, () =>
            {
                var idx = _onScreen.IndexOf(key);
                if (idx < 0)
                    return;
                applied = true;
                if (edit.NewGuid.HasValue)
                    _onScreen[idx] = edit.NewGuid.Value.ToString();
            }).ConfigureAwait(false);
            if (applied && edit.NewGuid.HasValue)
                ClearLiveIf(edit.Target);
            return applied;
        }

        #endregion

        #region *** Tool activity ***

        /// <summary>
        /// Shows a tool call as a running card on the given message (usually the live one).
        /// A guid the page does not know (cancelled/reloaded placeholder) is ignored there.
        /// </summary>
        public Task ToolCallStarted(Guid messageGuid, ToolCallInfo call)
        {
            if (call == null)
                return Task.CompletedTask;
            return PostAsync(new
            {
                type = "toolStart",
                guid = messageGuid.ToString(),
                call = new ToolCardDto
                {
                    CallId = call.CallId,
                    Name = call.FunctionName,
                    Args = call.ArgumentsJson,
                    Done = false
                }
            });
        }

        /// <summary>
        /// Completes a running tool card with its result (or error). Matches the card by call id,
        /// so a card displaced by a reload simply stays as it was.
        /// </summary>
        public Task ToolCallFinished(Guid messageGuid, ToolResultInfo result)
        {
            if (result == null)
                return Task.CompletedTask;
            return PostAsync(new
            {
                type = "toolEnd",
                guid = messageGuid.ToString(),
                callId = result.CallId,
                name = result.FunctionName,
                success = result.Success,
                result = result.ResultJson,
                error = result.Error,
                durationMs = (long)result.Duration.TotalMilliseconds,
                imagesHtml = ChatImageBroker.BuildThumbsHtml(result.Images)
            });
        }

        #endregion

        /// <summary>
        /// Displays an arbitrary list of messages in the chat WebView (used both by <see cref="ReloadFullChat"/>
        /// and by read-only viewers such as <see cref="ChatHistoryForm"/>).
        /// </summary>
        public Task DisplayMessages(IReadOnlyList<SingleMessage> messages, bool scrollToTop = false, string? emptyText = null, bool? showHidden = null)
            => RunDom(() => DisplayMessagesCoreAsync(messages, scrollToTop, emptyText, showHidden));

        /// <summary>
        /// Rebuilds the message list from the chat history. Unlike the old NavigateToString rebuild this
        /// keeps the loaded page: a placeholder being generated is dropped from the mirrored state, but the
        /// page itself (scripts, scroll position semantics, theme) persists. Runs through the DOM gate:
        /// CoreWebView2 is UI-thread-only and callers of this arrive on engine threads.
        /// </summary>
        public Task ReloadFullChat() => RunDom(ReloadCoreAsync);

        private Task ReloadCoreAsync()
        {
            var messages = LLMEngine.History.CurrentSession.Messages;
            var start = messages.Count - Program.Settings.MaxMessagesOnScreen;
            if (start < 0)
                start = 0;
            var window = new List<SingleMessage>(messages.Count - start);
            for (int i = start; i < messages.Count; i++)
                window.Add(messages[i]);
            return DisplayMessagesCoreAsync(window, scrollToTop: false, emptyText: null, showHidden: null);
        }

        private async Task DisplayMessagesCoreAsync(IReadOnlyList<SingleMessage> messages, bool scrollToTop, string? emptyText, bool? showHidden)
        {
            if (web_chat.CoreWebView2 == null)
                await InitializeWebViewAsync();

            if (ownerForm.IsDisposed || ownerForm.Disposing || web_chat.IsDisposed)
                return;

            // The page is rebuilt from the supplied messages: a placeholder is not part of it.
            SetLive(Guid.Empty);

            var dtos = ChatRender.BuildView(messages, showHidden ?? Program.Settings.ShowHiddenMessages);
            if (_readOnly)
            {
                foreach (var dto in dtos)
                    dto.Locked = true;
            }

            // Inside the gate: no PostAsync here (the gate is not reentrant).
            var json = WebChatProtocol.Serialize(new
            {
                type = "reset",
                fontSize = Program.Settings.FontSize,
                background = Program.Settings.BackgroundFile,
                messages = dtos,
                scrollToTop,
                hideJump = _readOnly,
                emptyText
            });
            _onScreen.Clear();
            foreach (var dto in dtos)
                _onScreen.Add(dto.Guid);
            if (!_pageReady)
                _pendingCommands.Clear();
            SendCore(json);
        }

        private void OpenEditMessageMenu(Guid messageGuid)
        {
            if (_readOnly || LLMEngine.Status == SystemStatus.Busy)
                return;

            ownerForm.Enabled = false;
            using var _editMessage = new EditMessageForm(messageGuid)
            {
                TopMost = true,
                StartPosition = FormStartPosition.CenterParent
            };
            _editMessage.Refresh();
            try
            {
                if (_editMessage.ShowDialog() == DialogResult.OK && _editMessage.Message != null)
                {
                    ownerForm.BeginInvoke((System.Windows.Forms.MethodInvoker)async delegate
                    {
                        await LoadHistoryToUI();
                        LLMEngine.InvalidatePromptCache();
                    });
                }
            }
            finally
            {
                ownerForm.Enabled = true;
            }
        }

        public async Task InitializeWebViewAsync()
        {
            if (web_chat.IsDisposed || web_chat.CoreWebView2 != null) return;
            try { web_chat.DefaultBackgroundColor = Color.FromArgb(0x1C, 0x1C, 0x20); } catch { }
            await web_chat.EnsureCoreWebView2Async();
            if (ownerForm.IsDisposed || ownerForm.Disposing || web_chat.IsDisposed || web_chat.CoreWebView2 == null)
                return;
            web_chat.CoreWebView2.Settings.AreDevToolsEnabled = false;
            web_chat.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            web_chat.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "appassets.test",
                Path.Combine(AppContext.BaseDirectory, "data"),
                CoreWebView2HostResourceAccessKind.Allow);

            web_chat.CoreWebView2.WebMessageReceived += OnWebChatWebMessageReceived!;
            web_chat.CoreWebView2.NewWindowRequested += OnNewWindowRequested;
            web_chat.CoreWebView2.NavigationStarting += OnNavigationStarting;
            web_chat.CoreWebView2.AddWebResourceRequestedFilter(
                ChatImageBroker.UrlPrefix + "*",
                CoreWebView2WebResourceContext.Image);
            web_chat.CoreWebView2.WebResourceRequested += OnChatImageRequested;
            web_chat.ZoomFactor = 1D;
            web_chat.CoreWebView2.Navigate(PageUrl);
        }

        public Task LoadHistoryToUI() => ReloadFullChat();

        /// <summary>
        /// Appends a message after the last one on the page (the chat history is not touched).
        /// </summary>
        /// <param name="singleMessage">message to display</param>
        /// <param name="live">true for the placeholder of a response about to be generated: it becomes the live message, the
        /// target of <see cref="EditMessage"/> calls that do not name one</param>
        public async Task SendMessageToUI(SingleMessage singleMessage, bool live = false)
        {
            var dto = ChatRender.ToDto(singleMessage);
            await PostAsync(new { type = "append", message = dto }, () =>
            {
                _onScreen.Add(dto.Guid);
                // The page owns the element now: edits can address it.
                if (live)
                    SetLive(singleMessage.Guid);
            });
        }

        #region *** Event Handlers for WebView2 ***

        private static bool IsInternalUri(string url) =>
            url.StartsWith("https://appassets.test/", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://" + ChatImageBroker.HostName + "/", StringComparison.OrdinalIgnoreCase);

        private void OnNavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            var url = e.Uri;
            if (IsInternalUri(url))
                return; // our own page and its assets
            if (url.StartsWith("https://") || url.StartsWith("http://"))
            {
                e.Cancel = true; // Prevent the WebView2 control from opening the link
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
        }

        private void OnNewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true; // Prevent the WebView2 control from opening the link
            var url = e.Uri;
            if (IsInternalUri(url))
                return;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        /// <summary>
        /// Serves full-size versions of attached chat images on demand (lightbox view).
        /// Thumbnails are embedded inline as base64, so this only fires when a user
        /// actually clicks a thumbnail.
        /// </summary>
        private void OnChatImageRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            if (web_chat?.CoreWebView2 != null)
                ChatImageBroker.HandleWebResourceRequested(web_chat.CoreWebView2, e);
        }

        private void OnWebChatWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                var message = e.WebMessageAsJson;
                if (string.IsNullOrEmpty(message))
                    return;
                var json = JsonConvert.DeserializeObject<Dictionary<string, object>>(message);
                if (json == null || !json.TryGetValue("type", out object? value))
                    return;

                if (value.ToString() == "ready")
                {
                    _ = OnPageReady();
                    return;
                }

                if (_readOnly || value.ToString() != "EditMessage")
                    return;
                if (!json.TryGetValue("guid", out object? guidObj))
                    return;

                if (!Guid.TryParse(guidObj.ToString(), out Guid messageGuid))
                    return;

                // Use BeginInvoke instead of Invoke to avoid potential deadlocks
                ownerForm.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        if (!ownerForm.IsDisposed && ownerForm.IsHandleCreated)
                        {
                            OpenEditMessageMenu(messageGuid);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error in EditMessage: {ex}");
                    }
                }));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in OnWebChatWebMessageReceived: {ex}");
            }
        }

        #endregion
    }
}
