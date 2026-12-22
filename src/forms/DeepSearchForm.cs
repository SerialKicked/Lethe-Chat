using LetheAISharp;
using LetheAISharp.Agent.Actions;
using LetheAISharp.Agent.Research;
using LetheAISharp.Files;
using LetheAISharp.GBNF;
using LetheAISharp.LLM;
using LetheAISharp.Memory;
using LetheAISharp.SearchAPI;
using LetheChat.Controls;
using Markdig;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LetheChat.Forms
{
    public partial class DeepSearchForm : Form
    {
        private sealed class WebViewState
        {
            public string LatestHtml { get; set; } = string.Empty;
            public bool IsInitialized { get; set; }
            public bool IsDirty { get; set; }
            public Task? InitTask { get; set; }
        }

        private readonly Dictionary<WebView2, WebViewState> _webStates = new();
        private readonly List<DeepResearchFinding> _liveFindings = [];
        private readonly System.Windows.Forms.Timer _uiTimer;

        private CancellationTokenSource? _cts;
        private bool _isRunning;
        private DateTime _runStartedUtc;
        private int _currentRound;
        private int _maxRounds;
        private int _totalSources;
        private float _progressFraction;
        private float _pulseOffset;
        private DeepResearchPhase _currentPhase = DeepResearchPhase.Planning;

        // Cached content so theme changes can cleanly re-render all views
        private DeepResearchResult? _lastResult;
        private DeepSearchPlan? _livePlan;
        private string _liveEvolvingReport = string.Empty;
        private int _liveEvolvingRound;
        private string _activeQuery = string.Empty;
        private string? _lastError;
        private bool _addedToChat;

        private static readonly MarkdownPipeline MarkdownPipeline =
            new MarkdownPipelineBuilder()
                .UseSoftlineBreakAsHardlineBreak()
                .UseAdvancedExtensions()
                .UseAutoLinks()
                .Build();

        public DeepSearchForm()
        {
            InitializeComponent();

            EnableDoubleBuffering(listProgress);
            EnableDoubleBuffering(listSources);
            EnableDoubleBuffering(panProgressTrack);

            _webStates[webFinalReport] = new WebViewState();
            _webStates[webEvolvingReport] = new WebViewState();
            _webStates[webSourceDetail] = new WebViewState();
            _webStates[webPlan] = new WebViewState();

            _uiTimer = new System.Windows.Forms.Timer { Interval = 60 };
            _uiTimer.Tick += UiTimer_Tick;

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        // ── Lifecycle & theming ───────────────────────────────────────────────

        private void DeepSearchForm_Load(object? sender, EventArgs e)
        {
            ApplyCustomThemeStyling();
            ResizeProgressColumns();
            ResizeSourceColumns();
            RefreshConfigBanner();
            UpdateStatsLabel();
            UpdateActionButtons();
            RenderIdleStates();
            edQuery.Focus();
        }

        private void DeepSearchForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            ThemeManager.ThemeChanged -= OnThemeChanged;
            _uiTimer.Stop();
            _uiTimer.Dispose();
            _cts?.Cancel();
        }

        private void OnThemeChanged(object? sender, ThemeManager.Theme theme)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => OnThemeChanged(sender, theme)); return; }

            ThemeManager.ApplyToForm(this);
            ApplyCustomThemeStyling();
            ReRenderAllViews();
        }

        private static bool IsDarkTheme =>
            ThemeManager.CurrentTheme.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);

        private void ApplyCustomThemeStyling()
        {
            bool dark = IsDarkTheme;
            var theme = ThemeManager.CurrentTheme;

            // Subtle header/status colors
            lblLogHeader.ForeColor = theme.TextMuted;
            lblStats.ForeColor = theme.TextMuted;
            panLogHeader.BackColor = dark ? Color.FromArgb(29, 30, 35) : Color.FromArgb(228, 230, 234);

            listProgress.BackColor = dark ? Color.FromArgb(22, 23, 27) : Color.White;
            listProgress.ForeColor = theme.TextPrimary;
            listSources.BackColor = dark ? Color.FromArgb(22, 23, 27) : Color.White;
            listSources.ForeColor = theme.TextPrimary;

            // Warning banner palette
            panWarning.BackColor = dark ? Color.FromArgb(56, 36, 22) : Color.FromArgb(255, 244, 224);
            panWarningAccent.BackColor = dark ? Color.FromArgb(230, 152, 46) : Color.FromArgb(214, 126, 24);
            lblWarning.ForeColor = dark ? Color.FromArgb(255, 226, 178) : Color.FromArgb(115, 62, 12);
            btOpenSettings.BackColor = dark ? Color.FromArgb(86, 54, 28) : Color.FromArgb(245, 224, 188);
            btOpenSettings.ForeColor = dark ? Color.FromArgb(255, 238, 204) : Color.FromArgb(95, 50, 10);
            btOpenSettings.FlatAppearance.BorderColor = dark ? Color.FromArgb(196, 134, 48) : Color.FromArgb(204, 138, 52);

            // Primary action buttons
            StyleAccentButton(btSearch,
                back: dark ? Color.FromArgb(46, 138, 87) : Color.FromArgb(38, 136, 84),
                border: dark ? Color.FromArgb(34, 104, 65) : Color.FromArgb(28, 106, 64));
            StyleAccentButton(btCancel,
                back: dark ? Color.FromArgb(148, 48, 48) : Color.FromArgb(196, 58, 58),
                border: dark ? Color.FromArgb(110, 34, 34) : Color.FromArgb(156, 42, 42));
            StyleAccentButton(btSaveMemory,
                back: dark ? Color.FromArgb(48, 96, 158) : Color.FromArgb(42, 104, 182),
                border: dark ? Color.FromArgb(68, 124, 192) : Color.FromArgb(32, 82, 146));
            StyleAccentButton(btAddToChat,
                back: dark ? Color.FromArgb(52, 120, 86) : Color.FromArgb(44, 132, 86),
                border: dark ? Color.FromArgb(72, 152, 112) : Color.FromArgb(32, 104, 66));

            if (!_isRunning && string.IsNullOrEmpty(_lastError) && _lastResult == null)
                lblStatus.ForeColor = dark ? Color.FromArgb(132, 192, 245) : Color.FromArgb(32, 98, 168);

            var webBg = dark ? Color.FromArgb(15, 17, 23) : Color.FromArgb(250, 251, 253);
            foreach (var view in _webStates.Keys)
            {
                try { view.DefaultBackgroundColor = webBg; } catch { }
            }

            panProgressTrack.Invalidate();
            panBottom.Invalidate();
        }

        private static void StyleAccentButton(Button btn, Color back, Color border)
        {
            btn.BackColor = back;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = border;
        }

        private void panBottom_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(ThemeManager.curthemeBorderColor);
            e.Graphics.DrawLine(pen, 0, 0, panBottom.Width, 0);
        }

        private void panProgressTrack_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var rect = panProgressTrack.ClientRectangle;
            bool dark = IsDarkTheme;

            var trackColor = dark ? Color.FromArgb(36, 39, 46) : Color.FromArgb(218, 222, 228);
            using (var bg = new SolidBrush(trackColor))
                g.FillRectangle(bg, rect);

            if (_isRunning)
            {
                var fillColor = dark ? Color.FromArgb(77, 163, 255) : Color.FromArgb(45, 125, 235);
                int baseWidth = Math.Max(0, (int)(rect.Width * Math.Clamp(_progressFraction, 0.04f, 0.96f)));

                using (var bar = new SolidBrush(fillColor))
                    g.FillRectangle(bar, 0, 0, baseWidth, rect.Height);

                // Subtle moving shimmer bar so the user always sees live activity during long LLM calls
                int pulseW = Math.Max(60, rect.Width / 5);
                int pulseX = (int)((rect.Width + pulseW) * _pulseOffset) - pulseW;
                var shimmerColor = dark ? Color.FromArgb(140, 175, 220, 255) : Color.FromArgb(120, 255, 255, 255);
                using (var shimmer = new SolidBrush(shimmerColor))
                    g.FillRectangle(shimmer, pulseX, 0, pulseW, rect.Height);
            }
            else if (_lastResult != null)
            {
                var doneColor = _lastResult.Success
                    ? (dark ? Color.FromArgb(72, 186, 114) : Color.FromArgb(44, 154, 86))
                    : (dark ? Color.FromArgb(214, 86, 86) : Color.FromArgb(196, 56, 56));
                using (var bar = new SolidBrush(doneColor))
                    g.FillRectangle(bar, 0, 0, rect.Width, rect.Height);
            }
        }

        // ── Configuration validation & banner ─────────────────────────────────

        private string? GetConfigurationIssue()
        {
            if (LLMEngine.Client == null || LLMEngine.Status == SystemStatus.NotInit)
                return "No LLM backend is currently connected. Connect to a backend in LetheChat before running Deep Search.";

            if (!LLMEngine.SupportsWebSearch)
                return "The currently connected LLM backend does not support web search.";

            if (LLMEngine.Settings.WebSearchAPI != BackendSearchAPI.Brave)
            {
                return $"Deep Search requires Brave Search API (currently using {LLMEngine.Settings.WebSearchAPI}). " +
                       "Switch Web Search API to Brave and enter an API key in Settings.";
            }

            if (string.IsNullOrWhiteSpace(LLMEngine.Settings.WebSearchBraveAPIKey))
                return "No Brave Search API key is configured. Open Settings -> Web Search and enter your Brave API key.";

            return null;
        }

        private void RefreshConfigBanner(string? runtimeError = null)
        {
            var issue = runtimeError ?? GetConfigurationIssue();
            bool hasIssue = !string.IsNullOrWhiteSpace(issue);

            panWarning.Visible = hasIssue;
            lblWarning.Text = issue ?? string.Empty;

            bool isErrorBanner = runtimeError != null;
            bool dark = IsDarkTheme;
            if (isErrorBanner)
            {
                panWarning.BackColor = dark ? Color.FromArgb(66, 26, 28) : Color.FromArgb(254, 232, 232);
                panWarningAccent.BackColor = dark ? Color.FromArgb(224, 82, 82) : Color.FromArgb(204, 48, 48);
                lblWarning.ForeColor = dark ? Color.FromArgb(255, 206, 206) : Color.FromArgb(132, 28, 28);
            }
            else
            {
                panWarning.BackColor = dark ? Color.FromArgb(56, 36, 22) : Color.FromArgb(255, 244, 224);
                panWarningAccent.BackColor = dark ? Color.FromArgb(230, 152, 46) : Color.FromArgb(214, 126, 24);
                lblWarning.ForeColor = dark ? Color.FromArgb(255, 226, 178) : Color.FromArgb(115, 62, 12);
            }
        }

        // ── UI state helpers ──────────────────────────────────────────────────

        private void SetRunning(bool running)
        {
            _isRunning = running;
            btSearch.Enabled = !running;
            btCancel.Enabled = running;
            edQuery.Enabled = !running;
            btOpenSettings.Enabled = !running;

            if (running)
            {
                _runStartedUtc = DateTime.UtcNow;
                _progressFraction = 0.05f;
                _pulseOffset = 0f;
                _uiTimer.Start();
            }
            else
            {
                _uiTimer.Stop();
                UpdateStatsLabel();
                panProgressTrack.Invalidate();
            }

            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool hasReport = !_isRunning
                && _lastResult != null
                && _lastResult.Success
                && !string.IsNullOrWhiteSpace(_lastResult.FinalReport);

            bool hasBot = LLMEngine.Bot != null;
            bool hasChat = hasBot && Program.BigForm != null;

            btSaveMemory.Enabled = hasReport && hasBot;
            btAddToChat.Enabled = hasReport && hasChat;
            btCopyReport.Enabled = hasReport;
            btExportReport.Enabled = hasReport;
        }

        private void UpdateStatsLabel()
        {
            var maxRounds = _maxRounds > 0 ? _maxRounds : LLMEngine.Settings.DeepResearch.MaxRounds;
            var elapsed = _isRunning
                ? DateTime.UtcNow - _runStartedUtc
                : (_lastResult?.Duration ?? TimeSpan.Zero);

            lblStats.Text = $"Round {_currentRound}/{maxRounds}  |  Sources: {_totalSources}  |  Findings: {_liveFindings.Count}  |  {elapsed:mm\\:ss}";
        }

        private void UpdateTabTitles()
        {
            tabSources.Text = _liveFindings.Count > 0 ? $"Sources ({_liveFindings.Count})" : "Sources";
            tabEvolving.Text = _liveEvolvingRound > 0 ? $"Evolving Report (R{_liveEvolvingRound})" : "Evolving Report";
            tabPlan.Text = _livePlan != null && !string.IsNullOrWhiteSpace(_livePlan.Title) ? "Research Plan (Ready)" : "Research Plan";
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            if (!_isRunning || IsDisposed)
                return;

            _pulseOffset += 0.025f;
            if (_pulseOffset > 1f)
                _pulseOffset = 0f;

            panProgressTrack.Invalidate();
            UpdateStatsLabel();
        }

        // ── Live progress handling ────────────────────────────────────────────

        private void AppendProgress(DeepResearchProgress p)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => AppendProgress(p)); return; }

            _currentPhase = p.Phase;
            if (p.MaxRounds > 0) _maxRounds = p.MaxRounds;
            if (p.Round > 0) _currentRound = p.Round;
            _totalSources = Math.Max(_totalSources, p.TotalSources);

            // Estimate smooth progress across phases
            int totalRounds = Math.Max(1, _maxRounds > 0 ? _maxRounds : LLMEngine.Settings.DeepResearch.MaxRounds);
            _progressFraction = p.Phase switch
            {
                DeepResearchPhase.Planning => p.ResearchPlan != null ? 0.14f : 0.07f,
                DeepResearchPhase.Searching => 0.15f + (0.68f * (Math.Max(0, p.Round - 1) + 0.25f) / totalRounds),
                DeepResearchPhase.Reading => 0.15f + (0.68f * (Math.Max(0, p.Round - 1) + 0.60f) / totalRounds),
                DeepResearchPhase.Analyzing => 0.15f + (0.68f * Math.Max(1, p.Round) / totalRounds),
                DeepResearchPhase.Writing => 0.90f,
                DeepResearchPhase.Completed => 1.0f,
                _ => _progressFraction
            };

            // Append structured row to Activity Log
            var item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
            item.SubItems.Add(p.Phase.ToString());
            item.SubItems.Add(p.Round > 0 ? p.Round.ToString() : "-");
            item.SubItems.Add(p.Message ?? string.Empty);
            item.ToolTipText = p.Message ?? string.Empty;
            item.ForeColor = GetPhaseColor(p.Phase);

            listProgress.Items.Add(item);
            listProgress.EnsureVisible(listProgress.Items.Count - 1);

            lblStatus.Text = $"[{p.Phase}] {p.Message}";
            lblStatus.ForeColor = GetPhaseColor(p.Phase);

            // Live update: Research Plan
            if (p.ResearchPlan != null)
            {
                _livePlan = p.ResearchPlan;
                SetViewHtml(webPlan, BuildPlanHtml(_livePlan, _activeQuery));
            }

            // Live update: Sources / Findings
            if (p.NewFinding != null)
            {
                AddFindingRow(p.NewFinding);
            }

            // Live update: Evolving Report
            if (!string.IsNullOrWhiteSpace(p.EvolvingReport))
            {
                _liveEvolvingReport = p.EvolvingReport;
                _liveEvolvingRound = Math.Max(1, p.Round);
                SetViewHtml(webEvolvingReport, BuildEvolvingHtml(_liveEvolvingReport, _liveEvolvingRound, _liveFindings.Count));
            }

            // Live update: Running placeholder on Final Report tab
            if (_isRunning && _lastResult == null)
            {
                SetViewHtml(webFinalReport, BuildRunningHtml(_activeQuery, p.Phase, p.Message ?? string.Empty, _currentRound, totalRounds, _totalSources, _liveFindings.Count));
            }

            UpdateTabTitles();
            UpdateStatsLabel();
            panProgressTrack.Invalidate();
        }

        private Color GetPhaseColor(DeepResearchPhase phase)
        {
            bool dark = IsDarkTheme;
            return phase switch
            {
                DeepResearchPhase.Error => dark ? Color.FromArgb(240, 108, 108) : Color.FromArgb(186, 36, 36),
                DeepResearchPhase.Warning => dark ? Color.FromArgb(236, 184, 78) : Color.FromArgb(166, 104, 14),
                DeepResearchPhase.Completed => dark ? Color.FromArgb(108, 212, 138) : Color.FromArgb(28, 132, 68),
                DeepResearchPhase.Planning => dark ? Color.FromArgb(124, 206, 232) : Color.FromArgb(24, 114, 152),
                DeepResearchPhase.Searching => dark ? Color.FromArgb(120, 186, 250) : Color.FromArgb(30, 96, 178),
                DeepResearchPhase.Reading => dark ? Color.FromArgb(122, 214, 198) : Color.FromArgb(24, 126, 114),
                DeepResearchPhase.Analyzing => dark ? Color.FromArgb(204, 158, 240) : Color.FromArgb(118, 56, 168),
                DeepResearchPhase.Writing => dark ? Color.FromArgb(242, 202, 112) : Color.FromArgb(156, 104, 16),
                _ => ThemeManager.curthemeTextColor
            };
        }

        private void AddFindingRow(DeepResearchFinding finding)
        {
            _liveFindings.Add(finding);
            int idx = _liveFindings.Count;

            var title = string.IsNullOrWhiteSpace(finding.Title) ? "(Untitled source)" : finding.Title.Trim();
            var host = ExtractHostOrUrl(finding.Url);
            var preview = CollapseWhitespace(finding.Summary);
            if (preview.Length > 180)
                preview = preview[..180] + "...";

            var row = new ListViewItem(idx.ToString());
            row.SubItems.Add(title);
            row.SubItems.Add(host);
            row.SubItems.Add(preview);
            row.Tag = finding;
            row.ToolTipText = $"{title}\n{finding.Url}";

            listSources.Items.Add(row);

            // Auto-select the very first finding so the detail pane isn't blank
            if (listSources.Items.Count == 1)
            {
                row.Selected = true;
                SetViewHtml(webSourceDetail, BuildSourceDetailHtml(finding, 1));
            }
        }

        private void PopulateResults(DeepResearchResult result)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => PopulateResults(result)); return; }

            _lastResult = result;
            _currentRound = result.CompletedRounds;
            _totalSources = result.UrlsVisited.Count;

            if (result.ResearchPlan != null &&
                (!string.IsNullOrWhiteSpace(result.ResearchPlan.Title) || result.ResearchPlan.SubQuestions.Count > 0))
            {
                _livePlan = result.ResearchPlan;
                SetViewHtml(webPlan, BuildPlanHtml(_livePlan, result.Question));
            }

            if (!string.IsNullOrWhiteSpace(result.EvolvingReport))
            {
                _liveEvolvingReport = result.EvolvingReport;
                _liveEvolvingRound = Math.Max(_liveEvolvingRound, result.CompletedRounds);
                SetViewHtml(webEvolvingReport, BuildEvolvingHtml(_liveEvolvingReport, _liveEvolvingRound, result.Findings.Count));
            }

            // Ensure Sources list matches final result (in case any findings were missing or out of sync)
            if (result.Findings.Count != _liveFindings.Count)
            {
                listSources.BeginUpdate();
                listSources.Items.Clear();
                _liveFindings.Clear();
                foreach (var f in result.Findings)
                    AddFindingRow(f);
                listSources.EndUpdate();
            }

            if (result.Success)
            {
                _lastError = null;
                RefreshConfigBanner();
                SetViewHtml(webFinalReport, BuildFinalReportHtml(result));
                tabResults.SelectedTab = tabFinal;

                lblStatus.Text = $"Completed: {result.CompletedRounds} rounds, {result.Findings.Count} findings, {result.UrlsVisited.Count} URLs in {result.Duration:mm\\:ss}.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Completed);
            }
            else
            {
                _lastError = string.IsNullOrWhiteSpace(result.Error) ? "Deep Search did not complete successfully." : result.Error;
                RefreshConfigBanner(_lastError);
                SetViewHtml(webFinalReport, BuildErrorHtml(_lastError, result.Question));
                tabResults.SelectedTab = tabFinal;

                lblStatus.Text = $"Failed: {_lastError}";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
            }

            UpdateTabTitles();
            UpdateStatsLabel();
            UpdateActionButtons();
            panProgressTrack.Invalidate();
        }

        // ── Search execution ──────────────────────────────────────────────────

        private async void RunSearch()
        {
            if (_isRunning)
                return;

            var question = edQuery.Text.Trim();
            if (string.IsNullOrWhiteSpace(question))
            {
                lblStatus.Text = "Please enter a research query first.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Warning);
                edQuery.Focus();
                return;
            }

            if (LLMEngine.Status == SystemStatus.Busy)
            {
                var busyMsg = "The LLM backend is currently busy generating a response. Wait for it to finish before starting Deep Search.";
                lblStatus.Text = busyMsg;
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Warning);
                return;
            }

            // Pre-flight check on UI side for instant, clear feedback
            var configIssue = GetConfigurationIssue();
            if (configIssue != null)
            {
                _lastError = configIssue;
                _lastResult = new DeepResearchResult { Success = false, Error = configIssue, Question = question };
                RefreshConfigBanner(configIssue);
                SetViewHtml(webFinalReport, BuildErrorHtml(configIssue, question));
                tabResults.SelectedTab = tabFinal;
                lblStatus.Text = configIssue;
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
                AppendProgress(new DeepResearchProgress
                {
                    Phase = DeepResearchPhase.Error,
                    Round = 0,
                    Message = configIssue
                });
                UpdateActionButtons();
                return;
            }

            // Reset state for new search
            _activeQuery = question;
            _lastResult = null;
            _lastError = null;
            _livePlan = null;
            _liveEvolvingReport = string.Empty;
            _liveEvolvingRound = 0;
            _liveFindings.Clear();
            _currentRound = 0;
            _maxRounds = LLMEngine.Settings.DeepResearch.MaxRounds;
            _totalSources = 0;
            _addedToChat = false;

            btSaveMemory.Text = "Save to Brain...";
            btAddToChat.Text = "Add to Chat (System)";

            listProgress.Items.Clear();
            listSources.Items.Clear();
            RefreshConfigBanner();
            UpdateTabTitles();
            UpdateStatsLabel();

            SetViewHtml(webFinalReport, BuildRunningHtml(question, DeepResearchPhase.Planning, "Initializing Deep Search...", 0, _maxRounds, 0, 0));
            SetViewHtml(webEvolvingReport, BuildEmptyStateHtml("Evolving Report", "The working draft will update automatically after each search round."));
            SetViewHtml(webPlan, BuildEmptyStateHtml("Research Plan", "Generating research strategy and sub-questions..."));
            SetViewHtml(webSourceDetail, BuildEmptyStateHtml("Source Details", "Extracted sources will appear above as pages are read. Select a source to inspect its summary and evidence."));

            _cts = new CancellationTokenSource();
            SetRunning(true);
            lblStatus.Text = "Starting Deep Search...";
            lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Planning);

            try
            {
                var action = new DeepSearchAction(progress: AppendProgress);
                var result = await action.Execute(question, _cts.Token).ConfigureAwait(false);
                PopulateResults(result);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                {
                    BeginInvoke(() =>
                    {
                        var cancelled = "Search cancelled by user.";
                        lblStatus.Text = cancelled;
                        lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Warning);
                        AppendProgress(new DeepResearchProgress
                        {
                            Phase = DeepResearchPhase.Warning,
                            Round = _currentRound,
                            Message = cancelled
                        });

                        if (!string.IsNullOrWhiteSpace(_liveEvolvingReport))
                        {
                            SetViewHtml(webFinalReport, BuildEmptyStateHtml(
                                "Search Cancelled",
                                "The search was cancelled before writing the final report. Your partial findings remain available in the Evolving Report, Sources, and Research Plan tabs."));
                        }
                        else
                        {
                            SetViewHtml(webFinalReport, BuildEmptyStateHtml("Search Cancelled", "The search was cancelled before findings were synthesized."));
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    BeginInvoke(() =>
                    {
                        _lastError = ex.Message;
                        _lastResult = new DeepResearchResult { Success = false, Error = ex.Message, Question = question };
                        RefreshConfigBanner(ex.Message);
                        SetViewHtml(webFinalReport, BuildErrorHtml(ex.Message, question));
                        lblStatus.Text = $"Error: {ex.Message}";
                        lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
                        AppendProgress(new DeepResearchProgress
                        {
                            Phase = DeepResearchPhase.Error,
                            Round = _currentRound,
                            Message = ex.Message
                        });
                    });
                }
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                if (!IsDisposed)
                    BeginInvoke(() => SetRunning(false));
            }
        }

        // ── Result Actions: Save to Brain / Add to Chat / Copy / Export ───────

        private async void btSaveMemory_Click(object? sender, EventArgs e)
        {
            if (_lastResult == null || !_lastResult.Success || string.IsNullOrWhiteSpace(_lastResult.FinalReport))
                return;

            if (LLMEngine.Bot?.Brain == null)
            {
                MessageBox.Show(this, "No active character brain is loaded.", "Save to Brain",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var planTitle = _lastResult.ResearchPlan?.Title?.Trim();
            var title = !string.IsNullOrWhiteSpace(planTitle)
                ? "Deep Research: " + planTitle
                : "Deep Research: " + _lastResult.Question.RemoveNewLines().Trim();

            var keywords = _lastResult.ResearchPlan?.KeyTopics?
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Select(k => k.Trim())
                .Take(5)
                .ToList() ?? [];

            var draft = new MemoryUnit
            {
                Category = MemoryType.WebSearch,
                Insertion = MemoryInsertion.Natural,
                Name = title,
                Content = _lastResult.FinalReport.CleanupAndTrim(),
                Reason = "Deep Search query: " + _lastResult.Question.RemoveNewLines().Trim(),
                Added = DateTime.Now,
                EndTime = DateTime.Now.AddDays(30),
                Priority = 2,
                Duration = 2,
                TriggerChance = 1.0f,
                Enabled = true,
                Sticky = false,
                CaseSensitive = false,
                WordLink = KeyWordLink.Or,
                KeyWordsMain = keywords
            };

            using var editor = new MemoryEditorForm(draft);
            editor.Text = "Save Deep Search to Brain";
            ThemeManager.ApplyToForm(editor);

            if (editor.ShowDialog(this) != DialogResult.OK || editor.EditedMemory == null)
                return;

            var mem = editor.EditedMemory;
            btSaveMemory.Enabled = false;
            try
            {
                if (LLMEngine.Settings.RAGEnabled && mem.EmbedSummary.Length == 0)
                {
                    lblStatus.Text = "Generating embedding and saving memory to Brain...";
                    lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Analyzing);
                    await mem.BuildEmbedding();
                }

                LLMEngine.Bot.Brain.Memorize(mem, skipDuplicateCheck: true);
                LLMEngine.Bot.Brain.ReloadMemories();
                LLMEngine.InvalidatePromptCache();

                btSaveMemory.Text = "Saved to Brain";
                lblStatus.Text = $"Saved \"{mem.Name}\" to {LLMEngine.Bot.Name}'s Brain.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Completed);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to save memory to Brain: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = $"Failed to save memory: {ex.Message}";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
            }
            finally
            {
                UpdateActionButtons();
            }
        }

        private async void btAddToChat_Click(object? sender, EventArgs e)
        {
            if (_lastResult == null || !_lastResult.Success || string.IsNullOrWhiteSpace(_lastResult.FinalReport))
                return;

            if (Program.BigForm == null || LLMEngine.Bot == null || LLMEngine.History == null)
            {
                MessageBox.Show(this, "No active chat session is available.", "Add to Chat",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (LLMEngine.Status == SystemStatus.Busy)
            {
                MessageBox.Show(this, "The model is currently generating a response. Please wait for it to finish before adding to the chat log.",
                    "Model Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_addedToChat)
            {
                var confirm = MessageBox.Show(
                    this,
                    "This Deep Search report has already been added to the chat log. Add another copy?",
                    "Add to Chat",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                    return;
            }

            btAddToChat.Enabled = false;
            try
            {
                var title = !string.IsNullOrWhiteSpace(_lastResult.ResearchPlan?.Title)
                    ? _lastResult.ResearchPlan.Title.Trim()
                    : _lastResult.Question.RemoveNewLines().Trim();

                var content = $"### Deep Search: {title}\n\n{_lastResult.FinalReport.CleanupAndTrim()}";
                var sysMsg = new SingleMessage(AuthorRole.System, content);

                LLMEngine.History.LogMessage(sysMsg);
                await Program.BigForm.webUI.SendMessageToUI(sysMsg);
                LLMEngine.InvalidatePromptCache();

                _addedToChat = true;
                btAddToChat.Text = "Added to Chat";
                lblStatus.Text = "Added Deep Search report to the chat log as a system message.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Completed);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to add report to chat log: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = $"Failed to add to chat: {ex.Message}";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
            }
            finally
            {
                UpdateActionButtons();
            }
        }

        private void btCopyReport_Click(object? sender, EventArgs e)
        {
            if (_lastResult == null || string.IsNullOrWhiteSpace(_lastResult.FinalReport))
                return;

            try
            {
                Clipboard.SetText(_lastResult.FinalReport);
                lblStatus.Text = "Final report markdown copied to clipboard.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Completed);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Could not copy to clipboard: {ex.Message}";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Error);
            }
        }

        private void btExportReport_Click(object? sender, EventArgs e)
        {
            if (_lastResult == null || string.IsNullOrWhiteSpace(_lastResult.FinalReport))
                return;

            var rawName = !string.IsNullOrWhiteSpace(_lastResult.ResearchPlan?.Title)
                ? _lastResult.ResearchPlan.Title
                : _lastResult.Question;
            var safeName = SanitizeFileName(rawName);

            using var sfd = new SaveFileDialog
            {
                Title = "Export Deep Search Report",
                Filter = "Markdown Files (*.md)|*.md|Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = $"{safeName}.md",
                DefaultExt = "md"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var sb = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(_lastResult.ResearchPlan?.Title))
                    sb.AppendLine($"# {_lastResult.ResearchPlan.Title.Trim()}").AppendLine();
                sb.AppendLine($"> **Query:** {_lastResult.Question.Trim()}");
                sb.AppendLine($"> **Date:** {DateTime.Now:yyyy-MM-dd HH:mm}  |  **Rounds:** {_lastResult.CompletedRounds}  |  **Findings:** {_lastResult.Findings.Count}  |  **Sources:** {_lastResult.UrlsVisited.Count}");
                sb.AppendLine();
                sb.AppendLine(_lastResult.FinalReport.CleanupAndTrim());

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                lblStatus.Text = $"Exported report to {Path.GetFileName(sfd.FileName)}.";
                lblStatus.ForeColor = GetPhaseColor(DeepResearchPhase.Completed);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to export report: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btOpenSettings_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm();
            settingsForm.StartPosition = FormStartPosition.CenterParent;
            settingsForm.ShowDialog(this);

            RefreshConfigBanner();
            if (_lastResult == null && !_isRunning)
                RenderIdleStates();
        }

        // ── WebView2 management ───────────────────────────────────────────────

        private void SetViewHtml(WebView2 view, string html)
        {
            if (IsDisposed || !_webStates.TryGetValue(view, out var state))
                return;

            state.LatestHtml = html;
            state.IsDirty = true;

            if (view.Visible || state.IsInitialized)
                _ = FlushViewAsync(view);
        }

        private async Task FlushViewAsync(WebView2 view)
        {
            if (IsDisposed || !_webStates.TryGetValue(view, out var state))
                return;

            try
            {
                if (!state.IsInitialized)
                {
                    state.InitTask ??= InitializeSingleWebViewAsync(view, state);
                    await state.InitTask;
                }

                if (IsDisposed || view.CoreWebView2 == null || !state.IsDirty)
                    return;

                state.IsDirty = false;
                view.NavigateToString(state.LatestHtml);
            }
            catch
            {
                // WebView2 runtime unavailable or form disposed; fail safely
            }
        }

        private async Task InitializeSingleWebViewAsync(WebView2 view, WebViewState state)
        {
            try
            {
                view.DefaultBackgroundColor = IsDarkTheme
                    ? Color.FromArgb(15, 17, 23)
                    : Color.FromArgb(250, 251, 253);
            }
            catch { }

            await view.EnsureCoreWebView2Async();
            if (IsDisposed || view.CoreWebView2 == null)
                return;

            view.CoreWebView2.Settings.AreDevToolsEnabled = false;
            view.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            view.CoreWebView2.NavigationStarting += WebView_NavigationStarting;
            view.CoreWebView2.NewWindowRequested += WebView_NewWindowRequested;
            state.IsInitialized = true;
        }

        private static void WebView_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            if (e.Uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                e.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
                OpenExternalUrl(e.Uri);
            }
        }

        private static void WebView_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            if (e.Uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                e.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                OpenExternalUrl(e.Uri);
            }
        }

        private static void OpenExternalUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch { }
        }

        private void tabResults_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var selected = tabResults.SelectedTab;
            if (selected == tabFinal) _ = FlushViewAsync(webFinalReport);
            else if (selected == tabEvolving) _ = FlushViewAsync(webEvolvingReport);
            else if (selected == tabSources) _ = FlushViewAsync(webSourceDetail);
            else if (selected == tabPlan) _ = FlushViewAsync(webPlan);
        }

        // ── HTML builders ─────────────────────────────────────────────────────

        private void RenderIdleStates()
        {
            SetViewHtml(webFinalReport, BuildIdleWelcomeHtml());
            SetViewHtml(webEvolvingReport, BuildEmptyStateHtml("Evolving Report", "Intermediate synthesized drafts appear here after each search round."));
            SetViewHtml(webPlan, BuildEmptyStateHtml("Research Plan", "The structured research strategy, sub-questions, key topics, and success criteria will appear here once planning completes."));
            SetViewHtml(webSourceDetail, BuildEmptyStateHtml("Source Details", "Select a source above to view its extracted summary, link, and raw evidence."));
        }

        private void ReRenderAllViews()
        {
            if (_isRunning)
            {
                var maxR = Math.Max(1, _maxRounds > 0 ? _maxRounds : LLMEngine.Settings.DeepResearch.MaxRounds);
                SetViewHtml(webFinalReport, BuildRunningHtml(_activeQuery, _currentPhase, lblStatus.Text, _currentRound, maxR, _totalSources, _liveFindings.Count));
            }
            else if (_lastResult != null)
            {
                SetViewHtml(webFinalReport, _lastResult.Success
                    ? BuildFinalReportHtml(_lastResult)
                    : BuildErrorHtml(_lastResult.Error, _lastResult.Question));
            }
            else
            {
                SetViewHtml(webFinalReport, BuildIdleWelcomeHtml());
            }

            SetViewHtml(webEvolvingReport, !string.IsNullOrWhiteSpace(_liveEvolvingReport)
                ? BuildEvolvingHtml(_liveEvolvingReport, _liveEvolvingRound, _liveFindings.Count)
                : BuildEmptyStateHtml("Evolving Report", "Intermediate synthesized drafts appear here after each search round."));

            SetViewHtml(webPlan, _livePlan != null
                ? BuildPlanHtml(_livePlan, _activeQuery)
                : BuildEmptyStateHtml("Research Plan", "The structured research strategy, sub-questions, key topics, and success criteria will appear here once planning completes."));

            if (listSources.SelectedItems.Count > 0 && listSources.SelectedItems[0].Tag is DeepResearchFinding selected)
                SetViewHtml(webSourceDetail, BuildSourceDetailHtml(selected, listSources.SelectedItems[0].Index + 1));
            else
                SetViewHtml(webSourceDetail, BuildEmptyStateHtml("Source Details", "Select a source above to view its extracted summary, link, and raw evidence."));
        }

        private static string WrapHtmlDocument(string bodyHtml)
        {
            bool dark = IsDarkTheme;

            var cssVars = dark
                ? """
                    --bg: #0f1117;
                    --surface: #161b24;
                    --surface-2: #1c2330;
                    --fg: #e6ebf2;
                    --fg-strong: #f8fafc;
                    --muted: #94a3b8;
                    --border: #263042;
                    --accent: #5ba4f5;
                    --accent-soft: rgba(91, 164, 245, 0.14);
                    --success: #52c980;
                    --success-soft: rgba(82, 201, 128, 0.14);
                    --danger: #f06c6c;
                    --danger-soft: rgba(240, 108, 108, 0.12);
                    --warn: #e8b04a;
                    --warn-soft: rgba(232, 176, 74, 0.14);
                    --code-bg: #0b0e14;
                    --link: #7ab8ff;
                    --link-hover: #a8d0ff;
                    --table-alt: rgba(255, 255, 255, 0.025);
                  """
                : """
                    --bg: #fafbfd;
                    --surface: #ffffff;
                    --surface-2: #f1f5f9;
                    --fg: #1e293b;
                    --fg-strong: #0f172a;
                    --muted: #64748b;
                    --border: #dce3ec;
                    --accent: #2563eb;
                    --accent-soft: rgba(37, 99, 235, 0.10);
                    --success: #16a34a;
                    --success-soft: rgba(22, 163, 74, 0.10);
                    --danger: #dc2626;
                    --danger-soft: rgba(220, 38, 38, 0.09);
                    --warn: #d97706;
                    --warn-soft: rgba(217, 119, 6, 0.10);
                    --code-bg: #f1f5f9;
                    --link: #1d4ed8;
                    --link-hover: #2563eb;
                    --table-alt: rgba(15, 23, 42, 0.025);
                  """;

            return $$"""
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8" />
<meta name="color-scheme" content="{{(dark ? "dark" : "light")}}" />
<style>
    :root {
        {{cssVars}}
    }
    * { box-sizing: border-box; }
    html, body { height: 100%; margin: 0; }
    body {
        font-family: "Segoe UI", -apple-system, BlinkMacSystemFont, sans-serif;
        font-size: 14.5px;
        line-height: 1.7;
        color: var(--fg);
        background: var(--bg);
        padding: 22px 26px 36px 26px;
    }
    .container {
        max-width: 880px;
        margin: 0 auto;
    }
    .hero {
        background: var(--surface);
        border: 1px solid var(--border);
        border-radius: 10px;
        padding: 18px 22px;
        margin-bottom: 22px;
    }
    .hero-eyebrow {
        font-size: 11px;
        font-weight: 700;
        text-transform: uppercase;
        letter-spacing: 0.08em;
        color: var(--accent);
        margin-bottom: 6px;
    }
    .hero-title {
        font-size: 21px;
        font-weight: 700;
        color: var(--fg-strong);
        margin: 0 0 6px 0;
        line-height: 1.3;
    }
    .hero-query {
        font-size: 13.5px;
        color: var(--muted);
        margin: 0 0 14px 0;
    }
    .badges {
        display: flex;
        flex-wrap: wrap;
        gap: 8px;
    }
    .badge {
        display: inline-block;
        font-size: 12px;
        font-weight: 600;
        padding: 3px 10px;
        border-radius: 999px;
        background: var(--surface-2);
        border: 1px solid var(--border);
        color: var(--fg);
    }
    .badge-accent {
        background: var(--accent-soft);
        border-color: transparent;
        color: var(--accent);
    }
    .badge-success {
        background: var(--success-soft);
        border-color: transparent;
        color: var(--success);
    }
    .badge-warn {
        background: var(--warn-soft);
        border-color: transparent;
        color: var(--warn);
    }
    .draft-bar {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 12px;
        background: var(--surface);
        border: 1px solid var(--border);
        border-left: 3px solid var(--accent);
        border-radius: 8px;
        padding: 10px 14px;
        margin-bottom: 18px;
        font-size: 13px;
        color: var(--muted);
    }
    .draft-bar strong { color: var(--fg-strong); }
    .card {
        background: var(--surface);
        border: 1px solid var(--border);
        border-radius: 10px;
        padding: 18px 20px;
        margin-bottom: 16px;
    }
    .card-error {
        background: var(--danger-soft);
        border: 1px solid var(--danger);
        border-left: 4px solid var(--danger);
        border-radius: 10px;
        padding: 20px 22px;
    }
    .card-error h2 {
        color: var(--danger);
        margin: 0 0 10px 0;
        padding: 0;
        border: none;
        font-size: 18px;
    }
    .card-callout {
        background: var(--accent-soft);
        border: 1px solid var(--border);
        border-left: 3px solid var(--accent);
        border-radius: 8px;
        padding: 12px 16px;
    }
    .empty-state {
        max-width: 620px;
        margin: 36px auto;
        background: var(--surface);
        border: 1px solid var(--border);
        border-radius: 12px;
        padding: 26px 28px;
    }
    .empty-state h2 {
        margin: 0 0 8px 0;
        padding: 0;
        border: none;
        font-size: 18px;
        color: var(--fg-strong);
    }
    .empty-state p {
        margin: 6px 0;
        color: var(--muted);
    }
    .steps {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
        gap: 8px;
        margin: 16px 0 14px 0;
    }
    .step {
        background: var(--surface-2);
        border: 1px solid var(--border);
        border-radius: 8px;
        padding: 10px 12px;
        font-size: 12.5px;
    }
    .step-num {
        font-size: 11px;
        font-weight: 700;
        color: var(--accent);
        text-transform: uppercase;
        letter-spacing: 0.05em;
    }
    .step-name {
        font-weight: 600;
        color: var(--fg-strong);
        margin-top: 2px;
    }
    .plan-list {
        list-style: none;
        padding: 0;
        margin: 10px 0 0 0;
        display: flex;
        flex-direction: column;
        gap: 8px;
    }
    .plan-list li {
        background: var(--surface-2);
        border: 1px solid var(--border);
        border-left: 3px solid var(--accent);
        border-radius: 6px;
        padding: 9px 12px;
    }
    .plan-num {
        font-weight: 700;
        color: var(--accent);
        margin-right: 8px;
    }
    .section-label {
        font-size: 11.5px;
        font-weight: 700;
        text-transform: uppercase;
        letter-spacing: 0.07em;
        color: var(--muted);
        margin: 0 0 8px 0;
    }
    h1, h2, h3, h4, h5, h6 {
        color: var(--fg-strong);
        line-height: 1.35;
        margin-top: 24px;
        margin-bottom: 10px;
    }
    h1 { font-size: 22px; }
    h2 {
        font-size: 18px;
        padding-bottom: 6px;
        border-bottom: 1px solid var(--border);
    }
    h3 { font-size: 15.5px; }
    p { margin: 9px 0; }
    ul, ol { padding-left: 24px; margin: 8px 0; }
    li { margin: 4px 0; }
    hr { border: 0; border-top: 1px solid var(--border); margin: 18px 0; }
    a { color: var(--link); text-decoration: none; word-break: break-word; }
    a:hover { color: var(--link-hover); text-decoration: underline; }
    blockquote {
        border-left: 3px solid var(--accent);
        background: var(--surface);
        margin: 12px 0;
        padding: 10px 14px;
        border-radius: 0 6px 6px 0;
        color: var(--muted);
    }
    code {
        background: var(--code-bg);
        border: 1px solid var(--border);
        padding: 1px 5px;
        border-radius: 4px;
        font-family: Consolas, "Cascadia Code", monospace;
        font-size: 13px;
    }
    pre {
        background: var(--code-bg);
        border: 1px solid var(--border);
        padding: 12px 14px;
        border-radius: 8px;
        overflow-x: auto;
    }
    pre code { border: none; background: none; padding: 0; }
    table {
        width: 100%;
        border-collapse: collapse;
        margin: 14px 0;
        font-size: 13.5px;
    }
    th, td {
        border: 1px solid var(--border);
        padding: 8px 10px;
        text-align: left;
    }
    th {
        background: var(--surface-2);
        color: var(--fg-strong);
        font-weight: 600;
    }
    tr:nth-child(even) td { background: var(--table-alt); }
    strong { color: var(--fg-strong); }
    details {
        background: var(--surface-2);
        border: 1px solid var(--border);
        border-radius: 8px;
        padding: 10px 14px;
        margin-top: 14px;
    }
    summary {
        cursor: pointer;
        font-weight: 600;
        color: var(--fg-strong);
        user-select: none;
    }
    .evidence-box {
        margin-top: 10px;
        font-family: Consolas, monospace;
        font-size: 12.5px;
        line-height: 1.55;
        white-space: pre-wrap;
        word-break: break-word;
        color: var(--muted);
        max-height: 260px;
        overflow-y: auto;
    }
    .muted { color: var(--muted); }
</style>
</head>
<body>
<div class="container">
{{bodyHtml}}
</div>
</body>
</html>
""";
        }

        private static string BuildIdleWelcomeHtml()
        {
            var opts = LLMEngine.Settings.DeepResearch;
            var provider = LLMEngine.Settings.WebSearchAPI.ToString();
            bool braveReady = LLMEngine.Settings.WebSearchAPI == BackendSearchAPI.Brave &&
                              !string.IsNullOrWhiteSpace(LLMEngine.Settings.WebSearchBraveAPIKey);
            var providerBadgeClass = braveReady ? "badge-success" : "badge-warn";
            var providerLabel = braveReady ? "Brave API Ready" : $"Search API: {provider} (Brave required)";

            var body = $"""
<div class="empty-state">
    <div class="hero-eyebrow">Iterative Web Research</div>
    <h2>Deep Search</h2>
    <p>Enter a question above to run a multi-round web research workflow. You can follow the Research Plan, Sources, and Evolving Report tabs live as each step completes.</p>
    <div class="steps">
        <div class="step"><div class="step-num">Step 1</div><div class="step-name">Plan</div></div>
        <div class="step"><div class="step-num">Step 2</div><div class="step-name">Search</div></div>
        <div class="step"><div class="step-num">Step 3</div><div class="step-name">Extract</div></div>
        <div class="step"><div class="step-num">Step 4</div><div class="step-name">Synthesize</div></div>
        <div class="step"><div class="step-num">Step 5</div><div class="step-name">Final Report</div></div>
    </div>
    <div class="badges">
        <span class="badge {providerBadgeClass}">{Esc(providerLabel)}</span>
        <span class="badge">Rounds: {opts.MinRounds}-{opts.MaxRounds}</span>
        <span class="badge">Queries/round: {opts.MaxQueriesPerRound}</span>
        <span class="badge">Max runtime: {(int)opts.MaxDuration.TotalMinutes}m</span>
    </div>
</div>
""";
            return WrapHtmlDocument(body);
        }

        private static string BuildRunningHtml(string question, DeepResearchPhase phase, string message, int round, int maxRounds, int sources, int findings)
        {
            var body = $"""
<div class="empty-state">
    <div class="hero-eyebrow">Research In Progress</div>
    <h2>{Esc(question)}</h2>
    <p><strong>Current step ({Esc(phase.ToString())}):</strong> {Esc(message)}</p>
    <p>Switch to the <strong>Research Plan</strong>, <strong>Sources</strong>, or <strong>Evolving Report</strong> tabs at any time to inspect live progress while the final report is being compiled.</p>
    <div class="badges" style="margin-top: 14px;">
        <span class="badge badge-accent">Round {round}/{maxRounds}</span>
        <span class="badge">Sources visited: {sources}</span>
        <span class="badge">Findings extracted: {findings}</span>
    </div>
</div>
""";
            return WrapHtmlDocument(body);
        }

        private static string BuildFinalReportHtml(DeepResearchResult result)
        {
            var title = !string.IsNullOrWhiteSpace(result.ResearchPlan?.Title)
                ? result.ResearchPlan.Title.Trim()
                : result.Question.Trim();

            var markdownHtml = Markdown.ToHtml(result.FinalReport ?? string.Empty, MarkdownPipeline);

            var body = $"""
<div class="hero">
    <div class="hero-eyebrow">Deep Search Report</div>
    <div class="hero-title">{Esc(title)}</div>
    <div class="hero-query">Query: {Esc(result.Question)}</div>
    <div class="badges">
        <span class="badge badge-success">Completed</span>
        <span class="badge">{result.CompletedRounds} {(result.CompletedRounds == 1 ? "Round" : "Rounds")}</span>
        <span class="badge">{result.Findings.Count} {(result.Findings.Count == 1 ? "Finding" : "Findings")}</span>
        <span class="badge">{result.UrlsVisited.Count} {(result.UrlsVisited.Count == 1 ? "Source" : "Sources")}</span>
        <span class="badge">Duration: {result.Duration:mm\:ss}</span>
    </div>
</div>
{markdownHtml}
""";
            return WrapHtmlDocument(body);
        }

        private static string BuildEvolvingHtml(string markdown, int round, int findingsCount)
        {
            var html = Markdown.ToHtml(markdown, MarkdownPipeline);
            var body = $"""
<div class="draft-bar">
    <span><strong>Working Draft</strong> — automatically updated as findings are synthesized</span>
    <span class="badge badge-accent">Round {round} &middot; {findingsCount} {(findingsCount == 1 ? "finding" : "findings")}</span>
</div>
{html}
""";
            return WrapHtmlDocument(body);
        }

        private static string BuildPlanHtml(DeepSearchPlan plan, string question)
        {
            var title = !string.IsNullOrWhiteSpace(plan.Title) ? plan.Title.Trim() : "Research Plan";
            var sb = new StringBuilder();

            sb.AppendLine("<div class=\"hero\">");
            sb.AppendLine("  <div class=\"hero-eyebrow\">Research Strategy</div>");
            sb.AppendLine($"  <div class=\"hero-title\">{Esc(title)}</div>");
            if (!string.IsNullOrWhiteSpace(question))
                sb.AppendLine($"  <div class=\"hero-query\">Question: {Esc(question)}</div>");
            if (!string.IsNullOrWhiteSpace(plan.Summary))
                sb.AppendLine($"  <p style=\"margin: 8px 0 0 0;\">{Esc(plan.Summary)}</p>");
            sb.AppendLine("</div>");

            if (plan.SubQuestions.Count > 0)
            {
                sb.AppendLine("<div class=\"card\">");
                sb.AppendLine("  <div class=\"section-label\">Sub-Questions to Investigate</div>");
                sb.AppendLine("  <ul class=\"plan-list\">");
                for (int i = 0; i < plan.SubQuestions.Count; i++)
                    sb.AppendLine($"    <li><span class=\"plan-num\">{i + 1}.</span>{Esc(plan.SubQuestions[i])}</li>");
                sb.AppendLine("  </ul>");
                sb.AppendLine("</div>");
            }

            if (plan.KeyTopics.Count > 0)
            {
                sb.AppendLine("<div class=\"card\">");
                sb.AppendLine("  <div class=\"section-label\">Key Topics &amp; Angles</div>");
                sb.AppendLine("  <div class=\"badges\">");
                foreach (var topic in plan.KeyTopics)
                    sb.AppendLine($"    <span class=\"badge badge-accent\">{Esc(topic)}</span>");
                sb.AppendLine("  </div>");
                sb.AppendLine("</div>");
            }

            if (!string.IsNullOrWhiteSpace(plan.SuccessCriteria))
            {
                sb.AppendLine("<div class=\"card-callout\">");
                sb.AppendLine("  <div class=\"section-label\">Success Criteria</div>");
                sb.AppendLine($"  <p style=\"margin: 0;\">{Esc(plan.SuccessCriteria)}</p>");
                sb.AppendLine("</div>");
            }

            return WrapHtmlDocument(sb.ToString());
        }

        private static string BuildSourceDetailHtml(DeepResearchFinding finding, int index)
        {
            var title = string.IsNullOrWhiteSpace(finding.Title) ? "(Untitled source)" : finding.Title.Trim();
            var summaryHtml = string.IsNullOrWhiteSpace(finding.Summary)
                ? "<p class=\"muted\">No extracted summary available.</p>"
                : Markdown.ToHtml(finding.Summary, MarkdownPipeline);

            var sb = new StringBuilder();
            sb.AppendLine("<div class=\"card\" style=\"margin-bottom: 12px;\">");
            sb.AppendLine($"  <div class=\"hero-eyebrow\">Source #{index}</div>");
            sb.AppendLine($"  <div class=\"hero-title\" style=\"font-size: 16.5px;\">{Esc(title)}</div>");
            if (!string.IsNullOrWhiteSpace(finding.Url))
                sb.AppendLine($"  <div style=\"margin-top: 4px; font-size: 13px;\"><a href=\"{Esc(finding.Url)}\">{Esc(finding.Url)}</a></div>");
            sb.AppendLine("</div>");

            sb.AppendLine("<div class=\"card\">");
            sb.AppendLine("  <div class=\"section-label\">Extracted Summary</div>");
            sb.AppendLine(summaryHtml);

            if (!string.IsNullOrWhiteSpace(finding.Evidence))
            {
                sb.AppendLine("  <details>");
                sb.AppendLine("    <summary>Raw Source Excerpt</summary>");
                sb.AppendLine($"    <div class=\"evidence-box\">{Esc(finding.Evidence)}</div>");
                sb.AppendLine("  </details>");
            }

            sb.AppendLine("</div>");
            return WrapHtmlDocument(sb.ToString());
        }

        private static string BuildErrorHtml(string error, string question)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<div class=\"card-error\">");
            sb.AppendLine("  <h2>Deep Search Could Not Complete</h2>");
            if (!string.IsNullOrWhiteSpace(question))
                sb.AppendLine($"  <p class=\"muted\" style=\"margin-top: 0;\">Query: {Esc(question)}</p>");
            sb.AppendLine($"  <p><strong>{Esc(error)}</strong></p>");
            sb.AppendLine("  <hr />");
            sb.AppendLine("  <p style=\"margin-bottom: 4px;\"><strong>How to resolve:</strong></p>");
            sb.AppendLine("  <ul>");
            sb.AppendLine("    <li>Click <strong>Open Settings...</strong> in the banner above and open the <strong>Web Search</strong> settings.</li>");
            sb.AppendLine("    <li>Select <strong>Brave</strong> as the Web Search API (DuckDuckGo is not supported for Deep Search).</li>");
            sb.AppendLine("    <li>Enter a valid, active <strong>Brave Search API key</strong> and save your settings.</li>");
            sb.AppendLine("  </ul>");
            sb.AppendLine("</div>");
            return WrapHtmlDocument(sb.ToString());
        }

        private static string BuildEmptyStateHtml(string title, string description)
        {
            var body = $"""
<div class="empty-state">
    <h2>{Esc(title)}</h2>
    <p>{Esc(description)}</p>
</div>
""";
            return WrapHtmlDocument(body);
        }

        private static string Esc(string? text) => WebUtility.HtmlEncode(text ?? string.Empty);

        // ── Helpers ───────────────────────────────────────────────────────────

        private static string ExtractHostOrUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return string.Empty;
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && !string.IsNullOrWhiteSpace(uri.Host))
                return uri.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? uri.Host[4..] : uri.Host;
            return url;
        }

        private static string CollapseWhitespace(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            return string.Join(" ", text.Split(['\r', '\n', '\t', ' '], StringSplitOptions.RemoveEmptyEntries));
        }

        private static string SanitizeFileName(string? name)
        {
            var cleaned = string.IsNullOrWhiteSpace(name) ? "deep-search-report" : name.Trim();
            foreach (var c in Path.GetInvalidFileNameChars())
                cleaned = cleaned.Replace(c, '_');
            cleaned = cleaned.Trim(' ', '.');
            if (cleaned.Length > 72)
                cleaned = cleaned[..72].TrimEnd();
            return string.IsNullOrWhiteSpace(cleaned) ? "deep-search-report" : cleaned;
        }

        private void ResizeProgressColumns()
        {
            if (listProgress.IsDisposed || listProgress.ClientSize.Width <= 0)
                return;
            int fixedWidth = colTime.Width + colPhase.Width + colRound.Width + 6;
            colMessage.Width = Math.Max(140, listProgress.ClientSize.Width - fixedWidth);
        }

        private void ResizeSourceColumns()
        {
            if (listSources.IsDisposed || listSources.ClientSize.Width <= 0)
                return;
            int fixedWidth = colSourceIndex.Width + colSourceTitle.Width + colSourceUrl.Width + 6;
            colSourceSummary.Width = Math.Max(160, listSources.ClientSize.Width - fixedWidth);
        }

        // ── Event handlers ────────────────────────────────────────────────────

        private void btSearch_Click(object? sender, EventArgs e) => RunSearch();

        private void btCancel_Click(object? sender, EventArgs e) => _cts?.Cancel();

        private void btClose_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            Close();
        }

        private void edQuery_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !_isRunning)
            {
                e.SuppressKeyPress = true;
                RunSearch();
            }
        }

        private void DeepSearchForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_isRunning)
                    _cts?.Cancel();
                else
                    Close();
            }
        }

        private void listProgress_SizeChanged(object? sender, EventArgs e) => ResizeProgressColumns();

        private void listSources_SizeChanged(object? sender, EventArgs e) => ResizeSourceColumns();

        private void listSources_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listSources.SelectedItems.Count == 0)
                return;

            var item = listSources.SelectedItems[0];
            if (item.Tag is DeepResearchFinding finding)
                SetViewHtml(webSourceDetail, BuildSourceDetailHtml(finding, item.Index + 1));
        }

        private void listSources_DoubleClick(object? sender, EventArgs e)
        {
            if (listSources.SelectedItems.Count == 0)
                return;

            if (listSources.SelectedItems[0].Tag is DeepResearchFinding finding &&
                !string.IsNullOrWhiteSpace(finding.Url))
            {
                OpenExternalUrl(finding.Url);
            }
        }
    }
}
