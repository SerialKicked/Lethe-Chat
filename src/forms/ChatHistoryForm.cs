using LetheAISharp;
using LetheAISharp.Agent;
using LetheAISharp.Files;
using LetheAISharp.LLM;
using LetheAISharp.Memory;
using LetheAISharp.Moods;
using LetheChat.AgentPlugins;
using LetheChat.Controls;
using System.Collections;
using System.ComponentModel;
using System.Text;

namespace LetheChat.Forms
{
    public partial class ChatHistoryForm : Form
    {
        private ChatSession? _selectedSession;
        private PeriodSummary? _selectedPeriod;
        private bool _isLoadingFields = true;
        private bool _dirty;
        private bool _periodsLayoutInitialized;
        private bool _formShown;

        // Sorting state — Sessions
        private int _sessionSortCol = 1; // Date
        private bool _sessionSortAsc = false; // Newest first

        // Sorting state — Period Summaries
        private int _periodSortCol = 1; // Period start date
        private bool _periodSortAsc = false; // Newest first

        // Shared chatlog renderer (reuses MainForm's WebUI + data/webchat/chat.html)
        private WebUI? _transcriptWebUI;
        private readonly ToolTip _toolTip = new();

        // Context menus
        private ContextMenuStrip? _sessionContextMenu;
        private ContextMenuStrip? _periodContextMenu;

        // Tracked styled controls for theme polish
        private Button[] _accentButtons = [];
        private Button[] _dangerButtons = [];
        private Label[] _mutedLabels = [];
        private SplitContainer[] _splitContainers = [];

        public ChatHistoryForm()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _accentButtons = [_btRegenerateSession, _btUpdatePeriods, _btRerollPeriod];
            _dangerButtons = [_btDeleteAll, _btDeletePeriod];
            _mutedLabels = [_lblHeaderStats, _lblSessionMeta, _lblSessionTokens, _lblActivationHint, _lblPeriodListStatus, _lblPeriodBadge, _lblPeriodMeta, _lblPeriodTokens, _lblSourcesHint];
            _splitContainers = [_sessionsSplit, _sessionDetailSplit, _periodsSplit, _periodDetailSplit];

            _headerPanel.Paint += PaintBottomBorder;
            _transcriptHeader.Paint += PaintBottomBorder;
            _sourcesHeader.Paint += PaintBottomBorder;

            _cbSessionFilter.SelectedIndex = 0;
            _cbKwLink.SelectedIndex = 0;
            _cbPeriodFilter.SelectedIndex = 0;
            _ckShowHidden.Checked = Program.Settings.ShowHiddenMessages;

            SetupSessionContextMenu();
            SetupPeriodContextMenu();
            SetupTooltips();

            _transcriptWebUI = new WebUI(this, _webSessionContent, readOnly: true);
            ThemeManager.ThemeChanged += OnThemeChanged;

            _isLoadingFields = false;
        }

        private void CleanupResources()
        {
            ThemeManager.ThemeChanged -= OnThemeChanged;
            _toolTip.Dispose();
            _sessionContextMenu?.Dispose();
            _periodContextMenu?.Dispose();
        }

        private static void PaintBottomBorder(object? sender, PaintEventArgs e)
        {
            if (sender is not Control c)
                return;
            using var pen = new Pen(ThemeManager.CurrentTheme.Border);
            e.Graphics.DrawLine(pen, 0, c.Height - 1, c.Width, c.Height - 1);
        }

        #region *** Context Menus & Tooltips ***

        private void SetupSessionContextMenu()
        {
            var menu = new ContextMenuStrip();

            var switchItem = new ToolStripMenuItem("Set Session As Active");
            switchItem.Click += (_, _) => SwitchToSelectedSession();

            var insertItem = new ToolStripMenuItem("Insert New Session Below");
            insertItem.Click += async (_, _) => await InsertSessionAfterSelected();

            var moveTopItem = new ToolStripMenuItem("Move to Top (Most Recent)");
            moveTopItem.Click += btMoveToTop_Click;

            var recheckRpItem = new ToolStripMenuItem("Recheck if Roleplay");
            recheckRpItem.Click += async (_, _) => await RefreshRPInfo();

            var deleteItem = new ToolStripMenuItem("Delete Selected Session");
            deleteItem.Click += (_, _) => DeleteSelectedSession();

            menu.Items.AddRange([switchItem, insertItem, moveTopItem, recheckRpItem, new ToolStripSeparator(), deleteItem]);
            menu.Opening += (_, e) =>
            {
                if (_listSessions.SelectedItems.Count == 0)
                {
                    e.Cancel = true;
                    return;
                }
                switchItem.Enabled = true;
                insertItem.Enabled = true;
                moveTopItem.Enabled = true;
                recheckRpItem.Enabled = true;
                deleteItem.Enabled = true;
            };

            _sessionContextMenu = menu;
            _listSessions.ContextMenuStrip = menu;
        }

        private void SetupPeriodContextMenu()
        {
            var menu = new ContextMenuStrip();

            var rerollItem = new ToolStripMenuItem("Reroll Summary");
            rerollItem.Click += async (_, _) => await RerollSelectedPeriodAsync();

            var deleteItem = new ToolStripMenuItem("Delete Summary");
            deleteItem.Click += (_, _) => DeleteSelectedPeriod();

            menu.Items.AddRange([rerollItem, new ToolStripSeparator(), deleteItem]);
            menu.Opening += (_, e) =>
            {
                if (_listPeriods.SelectedItems.Count == 0)
                {
                    e.Cancel = true;
                    return;
                }
                rerollItem.Enabled = true;
                deleteItem.Enabled = true;
            };

            _periodContextMenu = menu;
            _listPeriods.ContextMenuStrip = menu;
        }

        private void SetupTooltips()
        {
            _toolTip.SetToolTip(_btSetActive, "Switch the active chat window to this session.");
            _toolTip.SetToolTip(_btInsertSession, "Archive the current state and insert a new session immediately after this one.");
            _toolTip.SetToolTip(_btDeleteSession, "Permanently delete the selected session.");
            _toolTip.SetToolTip(_btEmbedAll, "Rebuild RAG vector embeddings for all sessions and brain memories.");
            _toolTip.SetToolTip(_btDeleteAll, "Permanently clear all chat sessions and period summaries for this character.");
            _toolTip.SetToolTip(_btUpdateEmbeds, "Rebuild the RAG vector embedding for the selected session.");
            _toolTip.SetToolTip(_btMoodCheck, "Run mood analysis on the selected session.");
            _toolTip.SetToolTip(_btRecheckRp, "Ask the LLM to re-evaluate whether this session is roleplay-only.");
            _toolTip.SetToolTip(_btMoveToTop, "Move this session to the end of the list (most recent order) without changing its date.");
            _toolTip.SetToolTip(_btRegenerateSession, "Ask the LLM to regenerate this session's title, summary, metadata, and embedding.");
            _toolTip.SetToolTip(_btUpdatePeriods, "Generate missing period summaries and refresh only those whose source sessions changed. Preserves manual edits.");
            _toolTip.SetToolTip(_btRegenerateAllPeriods, "Regenerate every closed week, month, and quarter summary from scratch (overwrites manual edits).");
            _toolTip.SetToolTip(_btRerollPeriod, "Regenerate just this period summary from its current sources.");
            _toolTip.SetToolTip(_btDeletePeriod, "Remove this period summary from long-term history.");
        }

        #endregion

        #region *** Theme Polish & Layout Sizing ***

        private void OnThemeChanged(object? sender, ThemeManager.Theme theme)
        {
            if (IsDisposed || Disposing)
                return;
            ApplyThemePolish();
        }

        private void ApplyThemePolish()
        {
            var t = ThemeManager.CurrentTheme;

            _headerPanel.BackColor = t.Back;
            _tblHeader.BackColor = t.Back;
            _lblFormTitle.BackColor = t.Back;
            _lblFormTitle.ForeColor = t.TextPrimary;
            _lblFormTitle.Font = new Font(t.Header.FontFamily, 11F, FontStyle.Bold);
            _lblSaveState.BackColor = t.Back;
            _lblSaveState.ForeColor = _dirty ? ThemeManager.curthemeInfoColor : t.TextMuted;
            _lblSaveState.Font = t.Base;

            foreach (var lbl in _mutedLabels)
            {
                lbl.ForeColor = t.TextMuted;
                lbl.Font = t.Base;
            }
            _lblHeaderStats.BackColor = t.Back;

            foreach (var sc in _splitContainers)
                sc.BackColor = t.Border;

            var accentBorder = ThemeManager.Lighten(t.Accent, -0.15);
            foreach (var btn in _accentButtons)
            {
                btn.BackColor = t.Accent;
                btn.ForeColor = Color.White;
                btn.Font = t.Button;
                btn.FlatAppearance.BorderColor = accentBorder;
                btn.FlatAppearance.MouseOverBackColor = ThemeManager.Lighten(t.Accent, 0.08);
            }

            var dangerBorder = ThemeManager.Lighten(t.Danger, -0.15);
            foreach (var btn in _dangerButtons)
            {
                btn.BackColor = t.Danger;
                btn.ForeColor = Color.White;
                btn.Font = t.Button;
                btn.FlatAppearance.BorderColor = dangerBorder;
                btn.FlatAppearance.MouseOverBackColor = ThemeManager.Lighten(t.Danger, 0.08);
            }

            bool isDark = t.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);
            var bannerBack = isDark ? Color.FromArgb(62, 52, 24) : Color.FromArgb(255, 244, 214);
            _periodDisabledBanner.BackColor = bannerBack;
            _lblPeriodDisabledNotice.BackColor = bannerBack;
            _lblPeriodDisabledNotice.ForeColor = isDark ? Color.FromArgb(240, 216, 130) : Color.FromArgb(110, 78, 0);
            _lblPeriodDisabledNotice.Font = t.Base;

            _headerPanel.Invalidate(true);
            _transcriptHeader.Invalidate();
            _sourcesHeader.Invalidate();
        }

        private void MainTabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (_mainTabs.SelectedTab == _tabPeriods)
            {
                if (!_periodsLayoutInitialized)
                {
                    _periodsLayoutInitialized = true;
                    SetSafeSplit(_periodsSplit, 380, 280, 520);
                    SetSafeSplit(_periodDetailSplit, 380, 220, 150);
                }
                AutoSizePeriodColumns();
                AutoSizeSourceColumns();
                RefreshPeriodListStatuses();
            }
            else if (_mainTabs.SelectedTab == _tabSessions)
            {
                AutoSizeSessionColumns();
            }
        }

        private void ApplySafeSplitDistances()
        {
            SetSafeSplit(_sessionsSplit, 380, 280, 520);
            SetSafeSplit(_sessionDetailSplit, 285, 220, 180);
            SetSafeSplit(_periodsSplit, 380, 280, 520);
            SetSafeSplit(_periodDetailSplit, 380, 220, 150);
        }

        private static void SetSafeSplit(SplitContainer sc, int desired, int min1, int min2)
        {
            int total = sc.Orientation == Orientation.Vertical ? sc.Width : sc.Height;
            if (total <= sc.SplitterWidth + 40)
                return;

            int effMin1 = Math.Min(min1, total / 3);
            int effMin2 = Math.Min(min2, total / 3);
            sc.Panel1MinSize = effMin1;
            sc.Panel2MinSize = effMin2;

            int maxDist = total - effMin2 - sc.SplitterWidth;
            int clamped = Math.Clamp(desired, effMin1, Math.Max(effMin1, maxDist));
            try { sc.SplitterDistance = clamped; } catch { }
        }

        private void ListSessions_SizeChanged(object? sender, EventArgs e) => AutoSizeSessionColumns();
        private void ListPeriods_SizeChanged(object? sender, EventArgs e) => AutoSizePeriodColumns();
        private void ListPeriodSources_SizeChanged(object? sender, EventArgs e) => AutoSizeSourceColumns();

        private void AutoSizeSessionColumns()
        {
            int fixedWidth = _colSessDate.Width + _colSessMsgs.Width + _colSessId.Width + SystemInformation.VerticalScrollBarWidth + 8;
            int remaining = Math.Max(120, _listSessions.ClientSize.Width - fixedWidth);
            _colSessTitle.Width = remaining;
        }

        private void AutoSizePeriodColumns()
        {
            int fixedWidth = _colPeriodType.Width + _colPeriodSources.Width + _colPeriodStatus.Width + SystemInformation.VerticalScrollBarWidth + 8;
            int remaining = Math.Max(120, _listPeriods.ClientSize.Width - fixedWidth);
            _colPeriodName.Width = remaining;
        }

        private void AutoSizeSourceColumns()
        {
            int fixedWidth = _colSrcType.Width + _colSrcName.Width + _colSrcDate.Width + SystemInformation.VerticalScrollBarWidth + 8;
            int remaining = Math.Max(140, _listPeriodSources.ClientSize.Width - fixedWidth);
            _colSrcPreview.Width = remaining;
        }

        #endregion

        #region *** Form Lifecycle & Global Status ***

        private void ChatHistoryForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
                return;

            var botName = LLMEngine.Bot?.Name;
            _lblFormTitle.Text = string.IsNullOrWhiteSpace(botName) ? "Chat History" : $"Chat History — {botName}";
            Text = string.IsNullOrWhiteSpace(botName) ? "Chat History Manager" : $"Chat History Manager — {botName}";

            ApplyThemePolish();
            ApplySafeSplitDistances();

            _periodDisabledBanner.Visible = !LLMEngine.Settings.SessionMemorySystem || LLMEngine.Settings.PeriodSummaryReservedTokens <= 0;

            LoadSessionsList(LLMEngine.History.Sessions.Count > 0 ? LLMEngine.History.CurrentSession : null, updateHeaderCounts: false);
            LoadPeriodsList(LLMEngine.History.PeriodSummaries.OrderByDescending(p => p.PeriodStart).FirstOrDefault(), updateHeaderCounts: false);
            UpdateHeaderAndTabCounts();
            UpdateSessionControlStates();
            UpdatePeriodControlStates();

            AutoSizeSessionColumns();
            AutoSizePeriodColumns();
            AutoSizeSourceColumns();
        }

        private void ChatHistoryForm_Shown(object? sender, EventArgs e)
        {
            if (DesignMode)
                return;

            _formShown = true;
            _headerPanel.Refresh();
            if (_selectedSession != null)
                _ = RenderSelectedSessionTranscriptAsync(_selectedSession);
            else if (_transcriptWebUI != null)
                _ = _transcriptWebUI.DisplayMessages([], scrollToTop: true, emptyText: "Select a session from the list to view its transcript.", showHidden: _ckShowHidden.Checked);
        }

        private void ChatHistoryForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_dirty)
            {
                MainForm.Bot?.SaveChatHistory();
                _dirty = false;
            }
        }

        private void ChatHistoryForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void BtSaveNow_Click(object? sender, EventArgs e) => SaveHistoryNow();

        private void MarkDirty()
        {
            if (_dirty)
                return;
            _dirty = true;
            _lblSaveState.Text = "Unsaved changes";
            _lblSaveState.ForeColor = ThemeManager.curthemeInfoColor;
        }

        private void SaveHistoryNow(bool backup = false)
        {
            MainForm.Bot?.SaveChatHistory(backup);
            _dirty = false;
            _lblSaveState.Text = "Saved";
            _lblSaveState.ForeColor = ThemeManager.CurrentTheme.TextMuted;
            RefreshPeriodListStatuses();
            UpdateHeaderAndTabCounts();
        }

        private void RefreshPeriodListStatuses()
        {
            if (_listPeriods.Items.Count == 0)
                return;

            _listPeriods.BeginUpdate();
            foreach (ListViewItem item in _listPeriods.Items)
            {
                if (item.Tag is not PeriodSummary summary)
                    continue;
                var outdated = LLMEngine.History.IsPeriodSummaryOutdated(summary);
                item.SubItems[3].Text = outdated ? "Outdated" : "Up to date";
                item.ForeColor = outdated ? ThemeManager.curthemeInfoColor : ThemeManager.CurrentTheme.TextPrimary;
            }
            _listPeriods.EndUpdate();

            if (_selectedPeriod != null)
            {
                var outdated = LLMEngine.History.IsPeriodSummaryOutdated(_selectedPeriod);
                var endDisplay = _selectedPeriod.PeriodEnd.AddDays(-1);
                var genStr = _selectedPeriod.GeneratedOn == default ? "unknown" : _selectedPeriod.GeneratedOn.ToString("g");
                _lblPeriodMeta.Text = $"Range: {_selectedPeriod.PeriodStart:yyyy-MM-dd} to {endDisplay:yyyy-MM-dd}  |  Generated: {genStr}  |  Status: {(outdated ? "Outdated" : "Up to date")}";
            }
        }

        private void UpdateHeaderAndTabCounts()
        {
            var sessionsCount = LLMEngine.History.Sessions.Count;
            var periodsCount = LLMEngine.History.PeriodSummaries.Count;
            var pendingPeriods = LLMEngine.History.CountPendingPeriodSummaries(regenerateAll: false);

            _tabSessions.Text = $"Sessions ({sessionsCount})";
            _tabPeriods.Text = $"Period Summaries ({periodsCount})";
            _mainTabs.Invalidate();

            var budgetText = (!LLMEngine.Settings.SessionMemorySystem || LLMEngine.Settings.PeriodSummaryReservedTokens <= 0)
                ? "Period memory: disabled"
                : $"Period budget: {LLMEngine.Settings.PeriodSummaryReservedTokens} tok";

            var pendingText = pendingPeriods > 0 ? $" ({pendingPeriods} pending)" : string.Empty;
            _lblHeaderStats.Text = $"{sessionsCount} sessions  |  {periodsCount} period summaries{pendingText}  |  {budgetText}";

            _lblPeriodListStatus.Text = pendingPeriods > 0
                ? $"{periodsCount} summaries  |  {pendingPeriods} missing or outdated"
                : $"{periodsCount} summaries  |  All closed periods up to date";
        }

        private bool EnsureLlmReady(string actionName)
        {
            if (LLMEngine.Client == null || LLMEngine.Status == SystemStatus.NotInit)
            {
                MessageBox.Show(this, $"No LLM backend is connected. Connect a model first to {actionName}.", "Backend Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (LLMEngine.Status == SystemStatus.Busy)
            {
                MessageBox.Show(this, "The LLM is currently busy. Please wait for the current operation to finish.", "LLM Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private LoadingForm ShowLoadingModal(string message, int max)
        {
            var loadingForm = new LoadingForm
            {
                Owner = this,
                StartPosition = FormStartPosition.Manual
            };
            ThemeManager.ApplyToForm(loadingForm);
            loadingForm.CenterToParent();
            loadingForm.SetMax(Math.Max(1, max));
            loadingForm.SetProgress(0);
            loadingForm.SetMessage(message);
            loadingForm.Show();
            loadingForm.BringToFront();
            loadingForm.Refresh();
            return loadingForm;
        }

        #endregion

        #region *** Sessions Tab Logic ***

        public void LoadChatHistoryTab() => LoadSessionsList(_selectedSession);

        private void SessionFilter_Changed(object? sender, EventArgs e)
        {
            if (_isLoadingFields)
                return;
            LoadSessionsList(_selectedSession);
        }

        private void CkShowHidden_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedSession == null)
                return;
            _ = RenderSelectedSessionTranscriptAsync(_selectedSession);
        }

        private void BtSetActive_Click(object? sender, EventArgs e) => SwitchToSelectedSession();
        private async void BtInsertSession_Click(object? sender, EventArgs e) => await InsertSessionAfterSelected();
        private void BtDeleteSession_Click(object? sender, EventArgs e) => DeleteSelectedSession();
        private async void BtRecheckRp_Click(object? sender, EventArgs e) => await RefreshRPInfo();

        private void LoadSessionsList(ChatSession? selectSession = null, bool updateHeaderCounts = true)
        {
            var search = _edSessionSearch.Text.Trim();
            var filter = _cbSessionFilter.SelectedItem as string ?? "All";
            var activeIdx = LLMEngine.History.CurrentSessionID >= 0 && LLMEngine.History.CurrentSessionID < LLMEngine.History.Sessions.Count
                ? LLMEngine.History.CurrentSessionID
                : LLMEngine.History.Sessions.Count - 1;

            _listSessions.BeginUpdate();
            _listSessions.Items.Clear();

            ListViewItem? itemToSelect = null;

            for (int i = 0; i < LLMEngine.History.Sessions.Count; i++)
            {
                var session = LLMEngine.History.Sessions[i];

                if (filter == "Normal" && session.MetaData.IsRoleplaySession)
                    continue;
                if (filter == "Roleplay" && !session.MetaData.IsRoleplaySession)
                    continue;
                if (filter == "Sticky" && !session.Sticky)
                    continue;

                if (!string.IsNullOrEmpty(search))
                {
                    bool matches =
                        (session.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (session.Content?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        session.MetaData.Keywords.Any(k => k.Contains(search, StringComparison.OrdinalIgnoreCase));
                    if (!matches)
                        continue;
                }

                var displayTitle = string.IsNullOrWhiteSpace(session.Name) ? "[Untitled Session]" : session.Name;
                if (i == activeIdx)
                    displayTitle += "  [Active]";

                var dateStr = session.StartTime == default ? "—" : session.StartTime.ToString("yyyy-MM-dd");
                var item = new ListViewItem([displayTitle, dateStr, session.Messages.Count.ToString(), i.ToString()])
                {
                    Tag = session
                };

                if (i == activeIdx)
                    item.Font = new Font(_listSessions.Font, FontStyle.Bold);

                if (session.Sticky)
                    item.ForeColor = ThemeManager.curthemeInfoColor;

                _listSessions.Items.Add(item);
                if (ReferenceEquals(session, selectSession))
                    itemToSelect = item;
            }

            _listSessions.ListViewItemSorter = new SessionListComparer(_sessionSortCol, _sessionSortAsc);
            _listSessions.Sort();
            _listSessions.EndUpdate();

            if (itemToSelect != null)
            {
                itemToSelect.Selected = true;
                itemToSelect.Focused = true;
                itemToSelect.EnsureVisible();
            }
            else if (_listSessions.Items.Count > 0)
            {
                _listSessions.Items[0].Selected = true;
            }
            else
            {
                _selectedSession = null;
                ClearSessionDetails();
            }

            UpdateSessionControlStates();
            if (updateHeaderCounts)
                UpdateHeaderAndTabCounts();
        }

        private void ListSessions_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (e.Column == _sessionSortCol)
            {
                _sessionSortAsc = !_sessionSortAsc;
            }
            else
            {
                _sessionSortCol = e.Column;
                _sessionSortAsc = _sessionSortCol is not (1 or 2 or 3);
            }

            _listSessions.ListViewItemSorter = new SessionListComparer(_sessionSortCol, _sessionSortAsc);
            _listSessions.Sort();
        }

        private void ListSessions_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_listSessions.SelectedItems.Count == 0)
            {
                _selectedSession = null;
                ClearSessionDetails();
                UpdateSessionControlStates();
                return;
            }

            _selectedSession = _listSessions.SelectedItems[0].Tag as ChatSession;
            if (_selectedSession != null)
                DisplaySessionDetails(_selectedSession);
            UpdateSessionControlStates();
        }

        private void ClearSessionDetails()
        {
            var prev = _isLoadingFields;
            _isLoadingFields = true;
            _edSessionTitle.Text = string.Empty;
            _edSessionSummary.Text = string.Empty;
            _lblSessionMeta.Text = string.Empty;
            _lblSessionTokens.Text = string.Empty;
            _ckIsRoleplay.Checked = false;
            _numRelevance.Value = 1;
            _edScenario.Text = string.Empty;
            _edMetaKeywords.Text = string.Empty;
            _edFutureGoals.Text = string.Empty;
            _ckKwEnabled.Checked = false;
            _ckSticky.Checked = false;
            _ckCaseSensitive.Checked = false;
            _edKw1.Text = string.Empty;
            _edKw2.Text = string.Empty;
            _cbKwLink.SelectedIndex = 0;
            _lblTranscriptTitle.Text = "Chat Transcript";
            _isLoadingFields = prev;

            if (_formShown && _transcriptWebUI != null)
                _ = _transcriptWebUI.DisplayMessages([], scrollToTop: true, emptyText: "Select a session from the list to view its transcript.", showHidden: _ckShowHidden.Checked);
        }

        private void DisplaySessionDetails(ChatSession session)
        {
            var prev = _isLoadingFields;
            _isLoadingFields = true;

            _edSessionTitle.Text = session.Name;
            _edSessionSummary.Text = session.Content.ToWinFormat();

            var startStr = session.StartTime == default ? "?" : session.StartTime.ToString("g");
            var endStr = session.EndTime == default ? "?" : session.EndTime.ToString("g");
            _lblSessionMeta.Text = $"{startStr} – {endStr}  |  {session.Messages.Count} messages";
            UpdateSessionTokenLabel();

            _ckIsRoleplay.Checked = session.MetaData.IsRoleplaySession;

            // Metadata tab
            _numRelevance.Value = Math.Clamp(session.MetaData.Relevance, 1, 5);
            _edScenario.Text = session.Scenario ?? string.Empty;
            _edMetaKeywords.Text = string.Join(", ", session.MetaData.Keywords);
            _edFutureGoals.Text = string.Join(Environment.NewLine, session.MetaData.FutureGoals);

            // Activation tab
            _edKw1.Text = string.Join(", ", session.KeyWordsMain);
            _edKw2.Text = string.Join(", ", session.KeyWordsSecondary);
            var linkIdx = (int)session.WordLink;
            _cbKwLink.SelectedIndex = linkIdx >= 0 && linkIdx < _cbKwLink.Items.Count ? linkIdx : 0;
            _ckCaseSensitive.Checked = session.CaseSensitive;
            _ckKwEnabled.Checked = session.Enabled;
            _ckSticky.Checked = session.Sticky;

            _lblTranscriptTitle.Text = $"Chat Transcript ({session.Messages.Count} messages)";
            _isLoadingFields = prev;

            if (_formShown)
                _ = RenderSelectedSessionTranscriptAsync(session);
        }

        private Task RenderSelectedSessionTranscriptAsync(ChatSession session)
        {
            if (_transcriptWebUI == null)
                return Task.CompletedTask;

            return _transcriptWebUI.DisplayMessages(
                session.Messages,
                scrollToTop: true,
                emptyText: "This session has no messages.",
                showHidden: _ckShowHidden.Checked);
        }

        private void UpdateSessionTokenLabel()
        {
            if (_selectedSession == null)
            {
                _lblSessionTokens.Text = string.Empty;
                return;
            }
            var tokens = TokenTools.CountTokens(_edSessionSummary.Text);
            _lblSessionTokens.Text = $"~{tokens} tokens";
        }

        private void UpdateSessionControlStates()
        {
            bool hasSession = _selectedSession != null;
            _btSetActive.Enabled = hasSession;
            _btInsertSession.Enabled = hasSession;
            _btDeleteSession.Enabled = hasSession;
            _btSaveSession.Enabled = hasSession;
            _btUpdateEmbeds.Enabled = hasSession;
            _btMoodCheck.Enabled = hasSession;
            _btRecheckRp.Enabled = hasSession;
            _btMoveToTop.Enabled = hasSession;
            _btRegenerateSession.Enabled = hasSession;
            _edSessionTitle.Enabled = hasSession;
            _edSessionSummary.Enabled = hasSession;
            _ckIsRoleplay.Enabled = hasSession;
            _numRelevance.Enabled = hasSession;
            _edScenario.Enabled = hasSession;
            _edMetaKeywords.Enabled = hasSession;
            _edFutureGoals.Enabled = hasSession;
            _ckKwEnabled.Enabled = hasSession;
            _ckSticky.Enabled = hasSession;
            _ckCaseSensitive.Enabled = hasSession;
            _edKw1.Enabled = hasSession;
            _edKw2.Enabled = hasSession;
            _cbKwLink.Enabled = hasSession;
        }

        private void EdSessionTitle_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedSession == null)
                return;
            _selectedSession.MetaData.Title = _edSessionTitle.Text;
            UpdateSelectedSessionRowLabel();
            MarkDirty();
        }

        private void EdSessionSummary_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedSession == null)
                return;
            _selectedSession.MetaData.Summary = _edSessionSummary.Text.ToLinuxFormat();
            UpdateSessionTokenLabel();
            MarkDirty();
        }

        private void UpdateSessionMetadataFields(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedSession == null)
                return;

            _selectedSession.MetaData.Relevance = (int)_numRelevance.Value;
            _selectedSession.Scenario = _edScenario.Text;
            _selectedSession.MetaData.Keywords = ParseCsv(_edMetaKeywords.Text);
            _selectedSession.MetaData.FutureGoals = _edFutureGoals.Text
                .Replace("\r\n", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            MarkDirty();
        }

        private void UpdateSessionActivationOrFlags(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedSession == null)
                return;

            _selectedSession.KeyWordsMain = ParseCsv(_edKw1.Text);
            _selectedSession.KeyWordsSecondary = ParseCsv(_edKw2.Text);
            if (_cbKwLink.SelectedIndex >= 0)
                _selectedSession.WordLink = (KeyWordLink)_cbKwLink.SelectedIndex;
            _selectedSession.CaseSensitive = _ckCaseSensitive.Checked;
            _selectedSession.Enabled = _ckKwEnabled.Checked;
            _selectedSession.Sticky = _ckSticky.Checked;
            _selectedSession.MetaData.IsRoleplaySession = _ckIsRoleplay.Checked;

            if (_listSessions.SelectedItems.Count > 0)
            {
                _listSessions.SelectedItems[0].ForeColor = _selectedSession.Sticky
                    ? ThemeManager.curthemeInfoColor
                    : ThemeManager.CurrentTheme.TextPrimary;
            }
            MarkDirty();
        }

        private void UpdateSelectedSessionRowLabel()
        {
            if (_selectedSession == null || _listSessions.SelectedItems.Count == 0)
                return;
            var idx = LLMEngine.History.Sessions.IndexOf(_selectedSession);
            var activeIdx = LLMEngine.History.CurrentSessionID >= 0 && LLMEngine.History.CurrentSessionID < LLMEngine.History.Sessions.Count
                ? LLMEngine.History.CurrentSessionID
                : LLMEngine.History.Sessions.Count - 1;
            var title = string.IsNullOrWhiteSpace(_selectedSession.Name) ? "[Untitled Session]" : _selectedSession.Name;
            if (idx == activeIdx)
                title += "  [Active]";
            _listSessions.SelectedItems[0].Text = title;
        }

        private static List<string> ParseCsv(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];
            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        }

        private void SwitchToSelectedSession()
        {
            if (_selectedSession == null)
                return;

            LLMEngine.Bot.History.CurrentSessionID = LLMEngine.Bot.History.Sessions.IndexOf(_selectedSession);
            SaveHistoryNow();
            DialogResult = DialogResult.OK;
            Close();
        }

        private async Task InsertSessionAfterSelected()
        {
            if (_selectedSession == null)
                return;

            LLMEngine.Bot.History.CurrentSessionID = LLMEngine.Bot.History.Sessions.IndexOf(_selectedSession);
            var id = LLMEngine.Bot.History.CurrentSessionID;
            if (id == LLMEngine.Bot.History.Sessions.Count - 1)
                LLMEngine.Bot.History.Sessions.Add(new ChatSession());
            else
                LLMEngine.Bot.History.Sessions.Insert(id + 1, new ChatSession());

            LLMEngine.Bot.History.CurrentSessionID++;
            _selectedSession = LLMEngine.History.CurrentSession;
            await LLMEngine.History.StartNewChatSession(true, false);
            SaveHistoryNow();
            DialogResult = DialogResult.OK;
            Close();
        }

        private async Task RefreshRPInfo()
        {
            if (_selectedSession == null || !EnsureLlmReady("recheck roleplay status"))
                return;

            Enabled = false;
            try
            {
                _selectedSession.MetaData.IsRoleplaySession = await _selectedSession.IsRoleplay();
                DisplaySessionDetails(_selectedSession);
                SaveHistoryNow();
            }
            finally
            {
                Enabled = true;
            }
        }

        private void DeleteSelectedSession()
        {
            if (_selectedSession == null)
                return;

            if (LLMEngine.History.Sessions.Count <= 1)
            {
                if (MessageBox.Show(this, "This is the only session. Deleting it will clear all chat history with this character permanently. Are you sure?",
                    "Delete All History?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    LLMEngine.History.DeleteAll(true);
                    var message = new SingleMessage(AuthorRole.Assistant, LLMEngine.Bot.GetWelcomeLine(LLMEngine.User.Name));
                    LLMEngine.History.LogMessage(message);
                    SaveHistoryNow();
                    LoadSessionsList(LLMEngine.History.CurrentSession);
                    LoadPeriodsList(null);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                return;
            }

            if (MessageBox.Show(this, $"Delete session \"{_selectedSession.Name}\" permanently?",
                "Delete Session?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            var removedIndex = LLMEngine.History.Sessions.IndexOf(_selectedSession);
            var wasCurrent = LLMEngine.History.CurrentSession == _selectedSession;
            LLMEngine.History.Sessions.Remove(_selectedSession);

            if (wasCurrent)
            {
                LLMEngine.History.CurrentSessionID = LLMEngine.History.Sessions.Count - 1;
            }
            else if (LLMEngine.History.CurrentSessionID > removedIndex)
            {
                LLMEngine.History.CurrentSessionID--;
            }

            var nextSelection = LLMEngine.History.Sessions.Count > 0
                ? LLMEngine.History.Sessions[Math.Clamp(removedIndex, 0, LLMEngine.History.Sessions.Count - 1)]
                : null;

            SaveHistoryNow();
            LoadSessionsList(nextSelection);
            LoadPeriodsList(_selectedPeriod);
        }

        private async void bt_sessionrefresh_Click(object? sender, EventArgs e)
        {
            if (_selectedSession == null || !EnsureLlmReady("regenerate this session summary"))
                return;

            if (_selectedSession.Messages.Count == 0)
            {
                MessageBox.Show(this, "This session has no messages to summarize.", "Empty Session", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Enabled = false;
            using var loadingForm = ShowLoadingModal(
                "Updating session summary and metadata. Depending on your hardware, model, and context size, this may take a moment.",
                100);
            loadingForm.SetProgress(5);

            void OnQuickInference(object? s, string r) => loadingForm.AddProgress(20);
            LLMEngine.OnQuickInferenceEnded += OnQuickInference;

            try
            {
                _selectedSession.StartTime = _selectedSession.Messages[0].Date;
                if (_selectedSession.StartTime == default)
                {
                    foreach (var item in _selectedSession.Messages)
                    {
                        if (item.Date != default)
                        {
                            _selectedSession.StartTime = item.Date;
                            break;
                        }
                    }
                }
                await _selectedSession.UpdateSession(true);
                loadingForm.SetMessage("Finalizing...");
                loadingForm.SetProgress(95);
                DisplaySessionDetails(_selectedSession);
                LoadSessionsList(_selectedSession);
                LoadPeriodsList(_selectedPeriod);
                SaveHistoryNow();
            }
            finally
            {
                LLMEngine.OnQuickInferenceEnded -= OnQuickInference;
                loadingForm.Close();
                Enabled = true;
            }
        }

        private async void bt_historyupdate_Click(object? sender, EventArgs e)
        {
            if (_selectedSession == null)
                return;
            if (!LLMEngine.Settings.RAGEnabled)
            {
                MessageBox.Show(this, "The RAG system is not enabled. Operation cancelled.", "RAG Disabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Enabled = false;
            try
            {
                await _selectedSession.BuildEmbedding();
                DisplaySessionDetails(_selectedSession);
                SaveHistoryNow();
            }
            finally
            {
                Enabled = true;
            }
        }

        private async void btEmbedAll_Click(object? sender, EventArgs e)
        {
            if (!LLMEngine.Settings.RAGEnabled)
            {
                MessageBox.Show(this, "The RAG system is not enabled. Operation cancelled.", "RAG Disabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Enabled = false;
            using var loadingForm = ShowLoadingModal(
                "Embedding all chat sessions. This might take a moment.",
                Math.Max(1, LLMEngine.History.Sessions.Count));

            void OnEmbed(object? s, string txt) => loadingForm.AddProgress(1);
            EmbedTools.OnEmbedText += OnEmbed;

            try
            {
                await LLMEngine.History.EmbedChatSessions();
                loadingForm.SetMessage("Saving history...");
                SaveHistoryNow(backup: true);
                loadingForm.SetMessage("Regenerating brain embeddings...");
                await LLMEngine.Bot.Brain.RegenEmbeds();
                loadingForm.SetMessage("Reloading vector database...");
                LLMEngine.Bot.Brain.ReloadMemories();
            }
            finally
            {
                EmbedTools.OnEmbedText -= OnEmbed;
                loadingForm.Close();
                Enabled = true;
            }

            MessageBox.Show(this, "All sessions have been embedded successfully.", "Embeddings Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bt_deleteAllHistory_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show(this, "This will delete all chat sessions and period summaries with this character permanently. Are you sure?",
                "Delete All History?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                LLMEngine.History.DeleteAll(true);
                var message = new SingleMessage(AuthorRole.Assistant, LLMEngine.Bot.GetWelcomeLine(LLMEngine.User.Name));
                LLMEngine.History.LogMessage(message);
                SaveHistoryNow();
                LoadSessionsList(LLMEngine.History.CurrentSession);
                LoadPeriodsList(null);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private async void btMoodCheck_Click(object? sender, EventArgs e)
        {
            if (_selectedSession == null || !EnsureLlmReady("run mood analysis"))
                return;

            var action = AgentRuntime.GetAction<Dictionary<string, Modifier>?, SessionMoodCheckParams>("SessionMoodCheckAction");
            if (action is null)
            {
                MessageBox.Show(this, "SessionMoodCheckAction is not registered.", "Mood Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Enabled = false;
            try
            {
                var result = await action.Execute(new SessionMoodCheckParams(_selectedSession), CancellationToken.None);
                if (result is not null && result.Count > 0)
                {
                    var strb = new StringBuilder();
                    foreach (var (key, modifier) in result)
                        strb.AppendLine($"{key}: {modifier}");
                    MessageBox.Show(this, strb.ToString(), "Mood Analysis Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, "Mood analysis failed or returned no data.", "Mood Analysis Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                Enabled = true;
            }
        }

        private void btMoveToTop_Click(object? sender, EventArgs e)
        {
            if (_selectedSession == null)
                return;

            var wasCurrent = LLMEngine.History.CurrentSession == _selectedSession;
            LLMEngine.History.Sessions.Remove(_selectedSession);
            LLMEngine.History.Sessions.Add(_selectedSession);
            if (wasCurrent)
                LLMEngine.History.CurrentSessionID = LLMEngine.History.Sessions.Count - 1;

            MarkDirty();
            LoadSessionsList(_selectedSession);
        }

        #endregion

        #region *** Period Summaries Tab Logic ***

        private void PeriodFilter_Changed(object? sender, EventArgs e)
        {
            if (_isLoadingFields)
                return;
            LoadPeriodsList(_selectedPeriod);
        }

        private async void BtUpdatePeriods_Click(object? sender, EventArgs e) => await RunUpdatePeriodSummariesAsync(regenerateAll: false);
        private async void BtRegenerateAllPeriods_Click(object? sender, EventArgs e) => await RunUpdatePeriodSummariesAsync(regenerateAll: true);
        private async void BtRerollPeriod_Click(object? sender, EventArgs e) => await RerollSelectedPeriodAsync();
        private void BtDeletePeriod_Click(object? sender, EventArgs e) => DeleteSelectedPeriod();

        private void LoadPeriodsList(PeriodSummary? selectPeriod = null, bool updateHeaderCounts = true)
        {
            var search = _edPeriodSearch.Text.Trim();
            var filter = _cbPeriodFilter.SelectedItem as string ?? "All";

            _listPeriods.BeginUpdate();
            _listPeriods.Items.Clear();

            ListViewItem? itemToSelect = null;

            foreach (var summary in LLMEngine.History.PeriodSummaries)
            {
                if (filter == "Weeks" && summary.Period != PeriodType.Week)
                    continue;
                if (filter == "Months" && summary.Period != PeriodType.Month)
                    continue;
                if (filter == "Quarters" && summary.Period != PeriodType.Quarter)
                    continue;

                if (!string.IsNullOrEmpty(search))
                {
                    bool matches =
                        (summary.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (summary.Content?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
                    if (!matches)
                        continue;
                }

                var outdated = LLMEngine.History.IsPeriodSummaryOutdated(summary);
                var statusText = outdated ? "Outdated" : "Up to date";
                var label = string.IsNullOrWhiteSpace(summary.Name)
                    ? PeriodSummary.GetLabel(summary.Period, summary.PeriodStart)
                    : summary.Name;

                var item = new ListViewItem([
                    summary.Period.ToString(),
                    label,
                    summary.SourceGuids.Count.ToString(),
                    statusText
                ])
                {
                    Tag = summary
                };

                if (outdated)
                    item.ForeColor = ThemeManager.curthemeInfoColor;

                _listPeriods.Items.Add(item);
                if (ReferenceEquals(summary, selectPeriod))
                    itemToSelect = item;
            }

            _listPeriods.ListViewItemSorter = new PeriodListComparer(_periodSortCol, _periodSortAsc);
            _listPeriods.Sort();
            _listPeriods.EndUpdate();

            if (itemToSelect != null)
            {
                itemToSelect.Selected = true;
                itemToSelect.Focused = true;
                itemToSelect.EnsureVisible();
            }
            else if (_listPeriods.Items.Count > 0)
            {
                _listPeriods.Items[0].Selected = true;
            }
            else
            {
                _selectedPeriod = null;
                ClearPeriodDetails();
            }

            UpdatePeriodControlStates();
            if (updateHeaderCounts)
                UpdateHeaderAndTabCounts();
        }

        private void ListPeriods_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (e.Column == _periodSortCol)
            {
                _periodSortAsc = !_periodSortAsc;
            }
            else
            {
                _periodSortCol = e.Column;
                _periodSortAsc = _periodSortCol is not (1 or 2);
            }

            _listPeriods.ListViewItemSorter = new PeriodListComparer(_periodSortCol, _periodSortAsc);
            _listPeriods.Sort();
        }

        private void ListPeriods_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_listPeriods.SelectedItems.Count == 0)
            {
                _selectedPeriod = null;
                ClearPeriodDetails();
                UpdatePeriodControlStates();
                return;
            }

            _selectedPeriod = _listPeriods.SelectedItems[0].Tag as PeriodSummary;
            if (_selectedPeriod != null)
                DisplayPeriodDetails(_selectedPeriod);
            UpdatePeriodControlStates();
        }

        private void ClearPeriodDetails()
        {
            var prev = _isLoadingFields;
            _isLoadingFields = true;
            _lblPeriodTitle.Text = LLMEngine.History.PeriodSummaries.Count == 0
                ? "No Period Summaries Yet"
                : "No Period Summary Selected";
            _lblPeriodBadge.Text = string.Empty;
            _lblPeriodMeta.Text = LLMEngine.History.PeriodSummaries.Count == 0
                ? "Click 'Update Missing' on the left to compile summaries for closed weeks, months, and quarters."
                : "Select a period summary from the left list to view, edit, or reroll it.";
            _lblPeriodTokens.Text = string.Empty;
            _edPeriodContent.Text = string.Empty;
            _lblSourcesTitle.Text = "Compiled From";
            _listPeriodSources.Items.Clear();
            _isLoadingFields = prev;
        }

        private void DisplayPeriodDetails(PeriodSummary summary)
        {
            var prev = _isLoadingFields;
            _isLoadingFields = true;

            var now = DateTime.Now;
            var label = string.IsNullOrWhiteSpace(summary.Name)
                ? PeriodSummary.GetLabel(summary.Period, summary.PeriodStart)
                : summary.Name;
            var relative = summary.GetRelativeLabel(now);
            var outdated = LLMEngine.History.IsPeriodSummaryOutdated(summary);
            var endDisplay = summary.PeriodEnd.AddDays(-1);
            var genStr = summary.GeneratedOn == default ? "unknown" : summary.GeneratedOn.ToString("g");

            _lblPeriodTitle.Text = label;
            _lblPeriodBadge.Text = string.IsNullOrEmpty(relative)
                ? summary.Period.ToString()
                : $"{summary.Period}  |  {relative}";
            _lblPeriodMeta.Text = $"Range: {summary.PeriodStart:yyyy-MM-dd} to {endDisplay:yyyy-MM-dd}  |  Generated: {genStr}  |  Status: {(outdated ? "Outdated" : "Up to date")}";
            _edPeriodContent.Text = (summary.Content ?? string.Empty).ToWinFormat();
            UpdatePeriodTokenLabel();

            PopulatePeriodSources(summary);
            _isLoadingFields = prev;
        }

        private void PopulatePeriodSources(PeriodSummary summary)
        {
            var sources = LLMEngine.History.GetPeriodSummarySources(summary.Period, summary.PeriodStart);
            _lblSourcesTitle.Text = $"Compiled From ({sources.Count} {(sources.Count == 1 ? "source" : "sources")})";

            _listPeriodSources.BeginUpdate();
            _listPeriodSources.Items.Clear();

            foreach (var src in sources)
            {
                string typeLabel;
                string nameLabel;
                string dateLabel;

                if (src is PeriodSummary ps)
                {
                    typeLabel = ps.Period.ToString();
                    nameLabel = string.IsNullOrWhiteSpace(ps.Name) ? PeriodSummary.GetLabel(ps.Period, ps.PeriodStart) : ps.Name;
                    dateLabel = ps.PeriodStart.ToString("yyyy-MM-dd");
                }
                else if (src is ChatSession cs)
                {
                    typeLabel = cs.MetaData.IsRoleplaySession ? "Session (RP)" : "Session";
                    nameLabel = string.IsNullOrWhiteSpace(cs.Name) ? "[Untitled Session]" : cs.Name;
                    dateLabel = cs.StartTime == default ? "—" : cs.StartTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    typeLabel = src.Category.ToString();
                    nameLabel = src.Name ?? string.Empty;
                    dateLabel = src.Added == default ? "—" : src.Added.ToString("yyyy-MM-dd");
                }

                var preview = (src.Content ?? string.Empty)
                    .Replace("\r\n", " ")
                    .Replace('\n', ' ')
                    .Trim();
                if (preview.Length > 180)
                    preview = preview[..180] + "...";

                var item = new ListViewItem([typeLabel, nameLabel, dateLabel, preview])
                {
                    Tag = src
                };
                _listPeriodSources.Items.Add(item);
            }

            _listPeriodSources.EndUpdate();
        }

        private void UpdatePeriodTokenLabel()
        {
            if (_selectedPeriod == null)
            {
                _lblPeriodTokens.Text = string.Empty;
                return;
            }
            var tokens = TokenTools.CountTokens(_edPeriodContent.Text);
            var budget = LLMEngine.Settings.PeriodSummaryReservedTokens;
            _lblPeriodTokens.Text = budget > 0
                ? $"~{tokens} tokens  (total budget: {budget})"
                : $"~{tokens} tokens";
        }

        private void UpdatePeriodControlStates()
        {
            bool hasPeriod = _selectedPeriod != null;
            _edPeriodContent.Enabled = hasPeriod;
            _btSavePeriod.Enabled = hasPeriod;
            _btDeletePeriod.Enabled = hasPeriod;
            _btRerollPeriod.Enabled = hasPeriod;
        }

        private void EdPeriodContent_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFields || _selectedPeriod == null)
                return;

            _selectedPeriod.Content = _edPeriodContent.Text.ToLinuxFormat();
            UpdatePeriodTokenLabel();
            MarkDirty();
        }

        private void ListPeriodSources_DoubleClick(object? sender, EventArgs e)
        {
            if (_listPeriodSources.SelectedItems.Count == 0)
                return;

            var tag = _listPeriodSources.SelectedItems[0].Tag;
            if (tag is ChatSession session)
            {
                _edSessionSearch.Text = string.Empty;
                _cbSessionFilter.SelectedIndex = 0;
                _mainTabs.SelectedTab = _tabSessions;
                LoadSessionsList(session);
            }
            else if (tag is PeriodSummary subPeriod)
            {
                _edPeriodSearch.Text = string.Empty;
                _cbPeriodFilter.SelectedIndex = 0;
                LoadPeriodsList(subPeriod);
            }
        }

        private async Task RerollSelectedPeriodAsync()
        {
            if (_selectedPeriod == null)
                return;

            var target = _selectedPeriod;
            var sources = LLMEngine.History.GetPeriodSummarySources(target.Period, target.PeriodStart);
            if (sources.Count == 0)
            {
                MessageBox.Show(this, "No eligible archived sessions were found for this period. It cannot be regenerated.",
                    "No Sources", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (sources.Count > 1 && !EnsureLlmReady("reroll this period summary"))
                return;

            Enabled = false;
            using var loadingForm = ShowLoadingModal($"Regenerating period summary for {target.Name}...", 100);
            loadingForm.SetProgress(15);

            void OnQuickInference(object? s, string r) => loadingForm.AddProgress(70);
            LLMEngine.OnQuickInferenceEnded += OnQuickInference;

            bool success = false;
            try
            {
                success = await LLMEngine.History.RegeneratePeriodSummary(target);
                if (success)
                {
                    loadingForm.SetMessage("Saving history...");
                    loadingForm.SetProgress(95);
                    SaveHistoryNow();
                }
            }
            finally
            {
                LLMEngine.OnQuickInferenceEnded -= OnQuickInference;
                loadingForm.Close();
                Enabled = true;
            }

            if (success)
            {
                LoadPeriodsList(target);
                DisplayPeriodDetails(target);
            }
            else
            {
                MessageBox.Show(this, "Failed to regenerate this period summary. Check that the LLM backend is connected and responding.",
                    "Regeneration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteSelectedPeriod()
        {
            if (_selectedPeriod == null)
                return;

            if (MessageBox.Show(this, $"Delete period summary \"{_selectedPeriod.Name}\"?",
                "Delete Period Summary?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            var idx = LLMEngine.History.PeriodSummaries.IndexOf(_selectedPeriod);
            LLMEngine.History.PeriodSummaries.Remove(_selectedPeriod);
            var next = LLMEngine.History.PeriodSummaries.Count > 0
                ? LLMEngine.History.PeriodSummaries[Math.Clamp(idx, 0, LLMEngine.History.PeriodSummaries.Count - 1)]
                : null;

            SaveHistoryNow();
            LoadPeriodsList(next);
        }

        private async Task RunUpdatePeriodSummariesAsync(bool regenerateAll)
        {
            var pendingCount = LLMEngine.History.CountPendingPeriodSummaries(regenerateAll);
            if (!regenerateAll && pendingCount == 0)
            {
                MessageBox.Show(this, "All closed period summaries are already up to date.",
                    "Period Summaries", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (regenerateAll)
            {
                var confirm = MessageBox.Show(
                    this,
                    $"This will regenerate all {pendingCount} closed period summaries from scratch and overwrite any manual edits.\n\nDepending on the history length, this may take a while. Continue?",
                    "Regenerate All Period Summaries?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                    return;
            }

            if (!EnsureLlmReady("generate period summaries"))
                return;

            Enabled = false;
            var msg = regenerateAll
                ? "Regenerating all long-term period summaries. This might take a while..."
                : "Updating missing and outdated period summaries. This might take a moment...";

            using var loadingForm = ShowLoadingModal(msg, Math.Max(1, pendingCount));

            void OnQuickInference(object? s, string r) => loadingForm.AddProgress(1);
            LLMEngine.OnQuickInferenceEnded += OnQuickInference;

            try
            {
                await LLMEngine.History.UpdatePeriodSummaries(regenerateAll);
                loadingForm.SetMessage("Saving history...");
                SaveHistoryNow(backup: true);
            }
            finally
            {
                LLMEngine.OnQuickInferenceEnded -= OnQuickInference;
                loadingForm.Close();
                Enabled = true;
            }

            LoadPeriodsList(_selectedPeriod ?? LLMEngine.History.PeriodSummaries.OrderByDescending(p => p.PeriodStart).FirstOrDefault());
            MessageBox.Show(this, "Period summaries have been updated successfully.", "Period Summaries", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }

    /// <summary>
    /// Comparer for sorting ChatSession items in the Sessions ListView.
    /// </summary>
    internal sealed class SessionListComparer(int columnIndex, bool ascending) : IComparer
    {
        private readonly int _columnIndex = columnIndex;
        private readonly bool _ascending = ascending;

        public int Compare(object? x, object? y)
        {
            if (x is not ListViewItem a || y is not ListViewItem b)
                return 0;

            var sessionA = a.Tag as ChatSession;
            var sessionB = b.Tag as ChatSession;

            int result = _columnIndex switch
            {
                0 => string.Compare(sessionA?.Name ?? a.Text, sessionB?.Name ?? b.Text, StringComparison.OrdinalIgnoreCase),
                1 => DateTime.Compare(sessionA?.StartTime ?? DateTime.MinValue, sessionB?.StartTime ?? DateTime.MinValue),
                2 => (sessionA?.Messages.Count ?? 0).CompareTo(sessionB?.Messages.Count ?? 0),
                3 => (sessionA != null ? LLMEngine.History.Sessions.IndexOf(sessionA) : -1)
                    .CompareTo(sessionB != null ? LLMEngine.History.Sessions.IndexOf(sessionB) : -1),
                _ => string.Compare(a.SubItems[_columnIndex].Text, b.SubItems[_columnIndex].Text, StringComparison.OrdinalIgnoreCase)
            };

            return _ascending ? result : -result;
        }
    }

    /// <summary>
    /// Comparer for sorting PeriodSummary items in the Period Summaries ListView.
    /// </summary>
    internal sealed class PeriodListComparer(int columnIndex, bool ascending) : IComparer
    {
        private readonly int _columnIndex = columnIndex;
        private readonly bool _ascending = ascending;

        public int Compare(object? x, object? y)
        {
            if (x is not ListViewItem a || y is not ListViewItem b)
                return 0;

            var pA = a.Tag as PeriodSummary;
            var pB = b.Tag as PeriodSummary;

            int result = _columnIndex switch
            {
                0 => (pA?.Period ?? PeriodType.Week).CompareTo(pB?.Period ?? PeriodType.Week),
                1 => pA != null && pB != null && pA.PeriodStart != pB.PeriodStart
                    ? pA.PeriodStart.CompareTo(pB.PeriodStart)
                    : (pA?.Period ?? PeriodType.Week).CompareTo(pB?.Period ?? PeriodType.Week),
                2 => (pA?.SourceGuids.Count ?? 0).CompareTo(pB?.SourceGuids.Count ?? 0),
                3 => string.Compare(a.SubItems[3].Text, b.SubItems[3].Text, StringComparison.OrdinalIgnoreCase),
                _ => 0
            };

            return _ascending ? result : -result;
        }
    }
}
