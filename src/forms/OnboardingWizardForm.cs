using LetheAISharp.Files;
using LetheAISharp.LLM;
using LetheChat.Controls;
using LetheChat.Files;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LetheChat.Forms
{
    /// <summary>
    /// Guided first-run onboarding and setup wizard for Lethe Chat.
    /// Can also be re-launched anytime from Settings.
    /// </summary>
    public sealed class OnboardingWizardForm : Form
    {
        private enum WizardStep
        {
            Welcome = 0,
            LlamaSetup = 1,
            ExternalBackend = 2,
            Models = 3,
            ProfileAndTour = 4,
            Finish = 5
        }

        private readonly bool _isFirstRun;
        private readonly GpuDetectionResult _gpuInfo;
        private readonly List<WizardStep> _activeFlow = [];
        private readonly HashSet<WizardStep> _visitedSteps = [];
        private int _currentFlowIndex;

        // Working copy of choices until Finish saves everything
        private bool _useManagedLlama;
        private string _llamaServerPath = string.Empty;
        private bool _isIkLlama;
        private readonly List<string> _modelDirectories = [];
        private int _scannedModelCount;
        private string _selectedSkin = "Dark";

        // Async download state
        private LlamaReleaseInfo? _releaseInfo;
        private bool _releaseFetchStarted;
        private bool _isDownloading;
        private CancellationTokenSource? _downloadCts;
        private int _downloadPercent;

        // Branding avatar image (disposed on close)
        private Image? _brandImage;

        // Shell controls
        private SidebarPanel _sidebar = null!;
        private Panel _footer = null!;
        private Panel _contentHost = null!;
        private Label _lblStepTitle = null!;
        private Label _lblStepSubtitle = null!;
        private Panel _pageContainer = null!;
        private Button _btSkip = null!;
        private Button _btBack = null!;
        private Button _btNext = null!;
        private Button _btFinishLaunch = null!;

        // Step 1: Welcome & Mode
        private Panel _pageWelcome = null!;
        private ModeCardPanel _cardManaged = null!;
        private ModeCardPanel _cardExternal = null!;
        private Label _lblWelcomeIntro = null!;
        private Label _lblWelcomeFoot = null!;

        // Step 2A: Managed llama.cpp
        private Panel _pageLlamaSetup = null!;
        private Panel _llamaStatusBanner = null!;
        private Label _lblLlamaStatus = null!;
        private Panel _cardAutoDownload = null!;
        private Label _lblGpuHint = null!;
        private Label _lblReleaseInfo = null!;
        private Button _btRefreshRelease = null!;
        private LinkLabel _lnkReleases = null!;
        private ComboBox _cbBuilds = null!;
        private Label _lblBuildDesc = null!;
        private TextBox _edInstallDir = null!;
        private Button _btBrowseInstallDir = null!;
        private Button _btDownloadLlama = null!;
        private Button _btCancelDownload = null!;
        private Panel _progressTrack = null!;
        private Label _lblDownloadStatus = null!;
        private Panel _cardManualLlama = null!;
        private TextBox _edManualLlamaPath = null!;
        private Button _btBrowseLlamaExe = null!;
        private ModernCheckBox _ckIkLlama = null!;

        // Step 2B: External Backend
        private Panel _pageExternalBackend = null!;
        private Panel _cardExternalConfig = null!;
        private ComboBox _cbExtApi = null!;
        private Label _lblExtApiDesc = null!;
        private Label _lblExtUrlCaption = null!;
        private TextBox _edExtUrl = null!;
        private Button _btExtBrowseGguf = null!;
        private Label _lblExtKeyCaption = null!;
        private TextBox _edExtKey = null!;
        private Label _lblExtModelIdCaption = null!;
        private TextBox _edExtModelId = null!;
        private Button _btTestExternal = null!;
        private Label _lblExtTestResult = null!;

        // Step 3: GGUF Models
        private Panel _pageModels = null!;
        private Panel _cardModelTips = null!;
        private LinkLabel _lnkHuggingFace = null!;
        private Panel _cardModelFolders = null!;
        private ListBox _lstModelFolders = null!;
        private Button _btAddFolder = null!;
        private Button _btCreateDefaultFolder = null!;
        private Button _btRemoveFolder = null!;
        private Label _lblModelScanStatus = null!;
        private Label _lblRagWarning = null!;

        // Step 4: Profile & Quick Tour
        private Panel _pageProfileTour = null!;
        private Panel _cardProfile = null!;
        private TextBox _edUserName = null!;
        private TextBox _edUserBio = null!;
        private ComboBox _cbTheme = null!;
        private Label _lblTourHeading = null!;
        private readonly List<Panel> _tourCards = [];

        public const string DocsUrl = "https://github.com/SerialKicked/Lethe-Chat/tree/master/docs";

        // Step 5: Finish
        private Panel _pageFinish = null!;
        private Panel _cardSummary = null!;
        private Panel _cardNextStep = null!;
        private Label _lblNextStepBody = null!;
        private Button _btFinishOpenSettings = null!;
        private Button _btOpenDocs = null!;
        private LinkLabel _lnkSidebarDocs = null!;
        private readonly List<(string Label, string Detail, bool IsReady)> _summaryItems = [];

        /// <summary>
        /// True when the user clicked "Finish &amp; Open Model Launcher".
        /// </summary>
        public bool OpenModelLauncherOnClose { get; private set; }

        /// <summary>
        /// True when the user clicked "Finish &amp; Open Full Settings".
        /// </summary>
        public bool OpenSettingsOnClose { get; private set; }

        public OnboardingWizardForm(bool isFirstRun)
        {
            _isFirstRun = isFirstRun;
            _gpuInfo = LlamaCppDownloader.DetectGpus();

            LoadInitialStateFromSettings();
            LoadBrandImage();

            Text = isFirstRun ? "Welcome to Lethe Chat - Setup" : "Lethe Chat - Setup Wizard";
            ClientSize = new Size(880, 610);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = isFirstRun;
            KeyPreview = true;

            BuildShell();
            BuildAllPages();
            RebuildFlow();
            ApplyWizardTheme();
            ShowStepAtIndex(0);

            FormClosing += OnboardingWizardForm_FormClosing;
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape && !_isDownloading)
                {
                    if (_isFirstRun)
                        ConfirmSkipAndClose();
                    else
                    {
                        DialogResult = DialogResult.Cancel;
                        Close();
                    }
                }
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _brandImage?.Dispose();
                _downloadCts?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void LoadInitialStateFromSettings()
        {
            _useManagedLlama = Program.Settings.ManagedLlama;
            _llamaServerPath = Program.Settings.PathToLlamaCppServer ?? string.Empty;
            _isIkLlama = Program.Settings.IsIkLlama;
            _selectedSkin = string.IsNullOrWhiteSpace(Program.Settings.Skin) ? "Dark" : Program.Settings.Skin;

            _modelDirectories.Clear();
            foreach (var dir in Program.Settings.ModelDirectories)
            {
                if (!string.IsNullOrWhiteSpace(dir) && !_modelDirectories.Contains(dir, StringComparer.OrdinalIgnoreCase))
                    _modelDirectories.Add(dir);
            }
        }

        private void LoadBrandImage()
        {
            try
            {
                var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "img", "Assistant.png");
                if (File.Exists(imgPath))
                {
                    using var raw = Image.FromFile(imgPath);
                    _brandImage = new Bitmap(raw, new Size(44, 44));
                }
            }
            catch
            {
                _brandImage = null;
            }
        }

        private void RebuildFlow()
        {
            _activeFlow.Clear();
            _activeFlow.Add(WizardStep.Welcome);
            if (_useManagedLlama)
            {
                _activeFlow.Add(WizardStep.LlamaSetup);
                _activeFlow.Add(WizardStep.Models);
            }
            else
            {
                _activeFlow.Add(WizardStep.ExternalBackend);
            }
            _activeFlow.Add(WizardStep.ProfileAndTour);
            _activeFlow.Add(WizardStep.Finish);
            _sidebar?.Invalidate();
        }

        #region Shell & Theme

        private void BuildShell()
        {
            _sidebar = new SidebarPanel(this)
            {
                Dock = DockStyle.Left,
                Width = 224,
                Tag = "no-theme"
            };

            _lnkSidebarDocs = new LinkLabel
            {
                Text = "Online Documentation",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.5F),
                Location = new Point(18, 444),
                Tag = "no-theme"
            };
            _lnkSidebarDocs.LinkClicked += (_, _) => OpenUrl(DocsUrl);
            _sidebar.Controls.Add(_lnkSidebarDocs);
            _sidebar.Resize += (_, _) => _lnkSidebarDocs.Location = new Point(18, _sidebar.Height - 98);

            _footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Tag = "no-theme"
            };
            _footer.Paint += Footer_Paint;

            _btSkip = new Button
            {
                Text = _isFirstRun ? "Skip Setup" : "Cancel",
                Location = new Point(24, 15),
                Size = new Size(106, 30),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                Tag = "no-theme"
            };
            _btSkip.Click += (_, _) =>
            {
                if (_isDownloading) return;
                if (_isFirstRun)
                    ConfirmSkipAndClose();
                else
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };

            _btBack = new Button
            {
                Text = "Back",
                Size = new Size(92, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
                Tag = "no-theme"
            };
            _btBack.Click += (_, _) =>
            {
                if (!_isDownloading && _currentFlowIndex > 0)
                    ShowStepAtIndex(_currentFlowIndex - 1);
            };

            _btNext = new Button
            {
                Text = "Next",
                Size = new Size(116, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.25F),
                Tag = "no-theme"
            };
            _btNext.Click += (_, _) =>
            {
                if (_isDownloading) return;
                if (_currentFlowIndex < _activeFlow.Count - 1)
                    ShowStepAtIndex(_currentFlowIndex + 1);
                else
                    CompleteWizard(openModelLauncher: false);
            };

            _btFinishLaunch = new Button
            {
                Text = "Finish && Open Model Launcher",
                Size = new Size(212, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.25F),
                Visible = false,
                Tag = "no-theme"
            };
            _btFinishLaunch.Click += (_, _) =>
            {
                if (!_isDownloading)
                    CompleteWizard(openModelLauncher: true);
            };

            _footer.Controls.AddRange([_btSkip, _btBack, _btNext, _btFinishLaunch]);
            _footer.Resize += (_, _) => PositionFooterButtons();

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28, 20, 28, 12),
                Tag = "no-theme"
            };

            _lblStepTitle = new Label
            {
                Location = new Point(28, 18),
                Size = new Size(600, 32),
                Font = new Font("Segoe UI Semibold", 16F),
                Tag = "no-theme"
            };

            _lblStepSubtitle = new Label
            {
                Location = new Point(28, 52),
                Size = new Size(600, 22),
                Font = new Font("Segoe UI", 9.5F),
                Tag = "no-theme"
            };

            _pageContainer = new Panel
            {
                Location = new Point(28, 84),
                Size = new Size(600, 456),
                Tag = "no-theme"
            };

            _contentHost.Controls.AddRange([_lblStepTitle, _lblStepSubtitle, _pageContainer]);

            // Dock order: Fill first, then Bottom, then Left
            Controls.Add(_contentHost);
            Controls.Add(_footer);
            Controls.Add(_sidebar);

            PositionFooterButtons();
        }

        private void PositionFooterButtons()
        {
            int rightEdge = _footer.ClientSize.Width - 24;
            int y = 14;

            if (_btFinishLaunch.Visible)
            {
                _btFinishLaunch.Location = new Point(rightEdge - _btFinishLaunch.Width, y);
                _btNext.Location = new Point(_btFinishLaunch.Left - _btNext.Width - 10, y);
                _btBack.Location = new Point(_btNext.Left - _btBack.Width - 10, y);
            }
            else
            {
                _btNext.Location = new Point(rightEdge - _btNext.Width, y);
                _btBack.Location = new Point(_btNext.Left - _btBack.Width - 10, y);
            }
        }

        private void Footer_Paint(object? sender, PaintEventArgs e)
        {
            var palette = GetPalette();
            using var pen = new Pen(palette.Border);
            e.Graphics.DrawLine(pen, 0, 0, _footer.Width, 0);
        }

        private WizardPalette GetPalette()
        {
            bool isDark = ThemeManager.CurrentTheme.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);
            if (isDark)
            {
                return new WizardPalette(
                    IsDark: true,
                    SidebarBg: Color.FromArgb(0x14, 0x15, 0x18),
                    CanvasBg: Color.FromArgb(0x1C, 0x1E, 0x22),
                    CardBg: Color.FromArgb(0x25, 0x27, 0x2D),
                    CardSelectedBg: Color.FromArgb(0x23, 0x30, 0x42),
                    CardHoverBg: Color.FromArgb(0x2B, 0x2E, 0x36),
                    Border: Color.FromArgb(0x39, 0x3D, 0x47),
                    Accent: Color.FromArgb(0x4D, 0xA3, 0xFF),
                    Success: Color.FromArgb(0x3B, 0xB2, 0x6B),
                    SuccessBg: Color.FromArgb(0x1C, 0x33, 0x26),
                    Warning: Color.FromArgb(0xE6, 0xB4, 0x4C),
                    WarningBg: Color.FromArgb(0x36, 0x2D, 0x1B),
                    TextPrimary: Color.FromArgb(0xEC, 0xEE, 0xF2),
                    TextMuted: Color.FromArgb(0x9E, 0xA5, 0xB2),
                    InputBg: Color.FromArgb(0x1D, 0x1F, 0x24)
                );
            }

            return new WizardPalette(
                IsDark: false,
                SidebarBg: Color.FromArgb(0xEB, 0xEE, 0xF3),
                CanvasBg: Color.FromArgb(0xF6, 0xF7, 0xF9),
                CardBg: Color.White,
                CardSelectedBg: Color.FromArgb(0xEA, 0xF3, 0xFF),
                CardHoverBg: Color.FromArgb(0xF1, 0xF4, 0xF8),
                Border: Color.FromArgb(0xD3, 0xD8, 0xE0),
                Accent: Color.FromArgb(0x23, 0x74, 0xE1),
                Success: Color.FromArgb(0x28, 0x8F, 0x52),
                SuccessBg: Color.FromArgb(0xE6, 0xF6, 0xEC),
                Warning: Color.FromArgb(0xB8, 0x7D, 0x14),
                WarningBg: Color.FromArgb(0xFD, 0xF4, 0xE1),
                TextPrimary: Color.FromArgb(0x1E, 0x22, 0x2A),
                TextMuted: Color.FromArgb(0x5E, 0x66, 0x73),
                InputBg: Color.White
            );
        }

        private sealed record WizardPalette(
            bool IsDark,
            Color SidebarBg,
            Color CanvasBg,
            Color CardBg,
            Color CardSelectedBg,
            Color CardHoverBg,
            Color Border,
            Color Accent,
            Color Success,
            Color SuccessBg,
            Color Warning,
            Color WarningBg,
            Color TextPrimary,
            Color TextMuted,
            Color InputBg
        );

        private void ApplyWizardTheme()
        {
            ThemeManager.ApplyToForm(this);
            var p = GetPalette();

            BackColor = p.CanvasBg;
            _sidebar.BackColor = p.SidebarBg;
            _footer.BackColor = p.CanvasBg;
            _contentHost.BackColor = p.CanvasBg;
            _pageContainer.BackColor = p.CanvasBg;

            _lblStepTitle.BackColor = Color.Transparent;
            _lblStepTitle.ForeColor = p.TextPrimary;
            _lblStepSubtitle.BackColor = Color.Transparent;
            _lblStepSubtitle.ForeColor = p.TextMuted;

            StyleSecondaryButton(_btSkip, p);
            StyleSecondaryButton(_btBack, p);
            StylePrimaryButton(_btNext, p.Accent);
            StylePrimaryButton(_btFinishLaunch, p.Success);

            foreach (var page in new[] { _pageWelcome, _pageLlamaSetup, _pageExternalBackend, _pageModels, _pageProfileTour, _pageFinish })
            {
                if (page != null)
                    page.BackColor = p.CanvasBg;
            }

            if (_lblWelcomeIntro != null)
            {
                _lblWelcomeIntro.BackColor = Color.Transparent;
                _lblWelcomeIntro.ForeColor = p.TextPrimary;
                _lblWelcomeFoot.BackColor = Color.Transparent;
                _lblWelcomeFoot.ForeColor = p.TextMuted;
            }
            if (_lblTourHeading != null)
            {
                _lblTourHeading.BackColor = Color.Transparent;
                _lblTourHeading.ForeColor = p.TextPrimary;
            }
            if (_lblRagWarning != null)
            {
                _lblRagWarning.BackColor = Color.Transparent;
            }

            // Style elevated cards and child controls
            StyleCard(_cardAutoDownload, p);
            StyleCard(_cardManualLlama, p);
            StyleCard(_cardExternalConfig, p);
            StyleCard(_cardModelTips, p);
            StyleCard(_cardModelFolders, p);
            StyleCard(_cardProfile, p);
            StyleCard(_cardSummary, p);
            StyleCard(_cardNextStep, p);
            foreach (var tc in _tourCards)
                StyleCard(tc, p);

            if (_lblGpuHint != null) _lblGpuHint.ForeColor = p.Accent;
            if (_lblReleaseInfo != null) _lblReleaseInfo.ForeColor = p.TextPrimary;
            if (_lblBuildDesc != null) _lblBuildDesc.ForeColor = p.TextMuted;
            if (_lblDownloadStatus != null) _lblDownloadStatus.ForeColor = p.TextMuted;
            if (_lblExtApiDesc != null) _lblExtApiDesc.ForeColor = p.TextMuted;
            if (_lblNextStepBody != null) _lblNextStepBody.ForeColor = p.TextPrimary;

            StyleLink(_lnkReleases, p);
            StyleLink(_lnkHuggingFace, p);
            StyleLink(_lnkSidebarDocs, p);

            if (_btDownloadLlama != null) StyleDownloadButton();
            if (_btCancelDownload != null) StyleSecondaryButton(_btCancelDownload, p);
            if (_btRefreshRelease != null) StyleSecondaryButton(_btRefreshRelease, p);
            if (_btBrowseInstallDir != null) StyleSecondaryButton(_btBrowseInstallDir, p);
            if (_btBrowseLlamaExe != null) StyleSecondaryButton(_btBrowseLlamaExe, p);
            if (_btTestExternal != null) StylePrimaryButton(_btTestExternal, p.Accent);
            if (_btExtBrowseGguf != null) StyleSecondaryButton(_btExtBrowseGguf, p);
            if (_btAddFolder != null) StylePrimaryButton(_btAddFolder, p.Success);
            if (_btCreateDefaultFolder != null) StyleSecondaryButton(_btCreateDefaultFolder, p);
            if (_btRemoveFolder != null) StyleSecondaryButton(_btRemoveFolder, p);
            if (_btFinishOpenSettings != null) StylePrimaryButton(_btFinishOpenSettings, p.Accent);
            if (_btOpenDocs != null) StyleSecondaryButton(_btOpenDocs, p);

            if (_edInstallDir != null) StyleInput(_edInstallDir, p);
            if (_edManualLlamaPath != null) StyleInput(_edManualLlamaPath, p);
            if (_edExtUrl != null) StyleInput(_edExtUrl, p);
            if (_edExtKey != null) StyleInput(_edExtKey, p);
            if (_edExtModelId != null) StyleInput(_edExtModelId, p);
            if (_edUserName != null) StyleInput(_edUserName, p);
            if (_edUserBio != null) StyleInput(_edUserBio, p);
            if (_lstModelFolders != null)
            {
                _lstModelFolders.BackColor = p.InputBg;
                _lstModelFolders.ForeColor = p.TextPrimary;
            }

            UpdateLlamaStatusBanner();
            UpdateModelScanStatus();
            UpdateRagWarningBanner();
            _sidebar.Invalidate();
            _cardManaged?.Invalidate();
            _cardExternal?.Invalidate();
            _cardSummary?.Invalidate();
            _progressTrack?.Invalidate();
            _footer.Invalidate();
        }

        private static void StyleCard(Panel? card, WizardPalette p)
        {
            if (card == null) return;
            card.BackColor = p.CardBg;
            foreach (Control child in card.Controls)
            {
                if (child is Label lbl && lbl.Tag is string tag)
                {
                    lbl.BackColor = Color.Transparent;
                    if (tag.Contains("muted", StringComparison.OrdinalIgnoreCase))
                        lbl.ForeColor = p.TextMuted;
                    else if (tag.Contains("accent", StringComparison.OrdinalIgnoreCase))
                        lbl.ForeColor = p.Accent;
                    else if (tag.Contains("heading", StringComparison.OrdinalIgnoreCase) || tag.Contains("primary", StringComparison.OrdinalIgnoreCase))
                        lbl.ForeColor = p.TextPrimary;
                }
            }
            card.Invalidate();
        }

        private static void StyleInput(TextBox tb, WizardPalette p)
        {
            tb.BackColor = p.InputBg;
            tb.ForeColor = p.TextPrimary;
            tb.Font = ThemeManager.curthemeBaseFont;
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void StyleLink(LinkLabel? lnk, WizardPalette p)
        {
            if (lnk == null) return;
            lnk.BackColor = Color.Transparent;
            lnk.LinkColor = p.Accent;
            lnk.ActiveLinkColor = p.Accent;
            lnk.VisitedLinkColor = p.Accent;
        }

        private static void StylePrimaryButton(Button btn, Color bg)
        {
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = ControlPaint.Dark(bg, 0.15f);
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
        }

        private static void StyleSecondaryButton(Button btn, WizardPalette p)
        {
            btn.BackColor = p.CardBg;
            btn.ForeColor = p.TextPrimary;
            btn.FlatAppearance.BorderColor = p.Border;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
        }

        private Panel CreateCardPanel(Rectangle bounds)
        {
            var card = new Panel
            {
                Bounds = bounds,
                Tag = "no-theme"
            };
            card.Paint += (s, e) =>
            {
                if (s is not Panel pnl) return;
                var p = GetPalette();
                using var pen = new Pen(p.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            };
            return card;
        }

        #endregion

        #region Page Construction

        private void BuildAllPages()
        {
            BuildWelcomePage();
            BuildLlamaSetupPage();
            BuildExternalBackendPage();
            BuildModelsPage();
            BuildProfileAndTourPage();
            BuildFinishPage();

            foreach (var page in new[] { _pageWelcome, _pageLlamaSetup, _pageExternalBackend, _pageModels, _pageProfileTour, _pageFinish })
            {
                page.Dock = DockStyle.Fill;
                page.Visible = false;
                _pageContainer.Controls.Add(page);
            }
        }

        private void BuildWelcomePage()
        {
            _pageWelcome = new Panel { Tag = "no-theme" };

            _lblWelcomeIntro = new Label
            {
                Text = "Lethe Chat runs 100% locally on your machine. Your characters, long-term memories, and settings stay right inside this folder — no accounts, no cloud, no telemetry.\r\n\r\nChoose how you want to run your local language models:",
                Location = new Point(0, 0),
                Size = new Size(600, 68),
                Font = new Font("Segoe UI", 9.5F),
                Tag = "no-theme-primary"
            };

            _cardManaged = new ModeCardPanel(
                this,
                title: "Managed llama.cpp",
                badge: "RECOMMENDED",
                badgeIsSuccess: true,
                description: "Lethe Chat downloads and manages llama-server.exe for you. Switch GGUF models in one click with automatic vision (mmproj), custom chat templates, native tool calling, exact token counts, and clean VRAM shutdown.",
                selected: _useManagedLlama)
            {
                Location = new Point(0, 82),
                Size = new Size(600, 146)
            };
            _cardManaged.Click += (_, _) => SelectBackendMode(managed: true);

            _cardExternal = new ModeCardPanel(
                this,
                title: "External Backend",
                badge: "ADVANCED",
                badgeIsSuccess: false,
                description: "Connect to a backend you already run on this PC or your local network: KoboldCpp (supports TTS), LM Studio, Text Generation WebUI, an externally launched llama-server, or the built-in LLamaSharp runner.",
                selected: !_useManagedLlama)
            {
                Location = new Point(0, 244),
                Size = new Size(600, 146)
            };
            _cardExternal.Click += (_, _) => SelectBackendMode(managed: false);

            _lblWelcomeFoot = new Label
            {
                Text = "Tip: You can switch backends or re-run this setup wizard anytime from Settings.",
                Location = new Point(0, 408),
                Size = new Size(600, 24),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _pageWelcome.Controls.AddRange([_lblWelcomeIntro, _cardManaged, _cardExternal, _lblWelcomeFoot]);
        }

        private void SelectBackendMode(bool managed)
        {
            if (_useManagedLlama == managed)
                return;
            _useManagedLlama = managed;
            _cardManaged.Selected = managed;
            _cardExternal.Selected = !managed;
            RebuildFlow();
        }

        private void BuildLlamaSetupPage()
        {
            _pageLlamaSetup = new Panel { Tag = "no-theme" };

            // Top status banner
            _llamaStatusBanner = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(600, 36),
                Tag = "no-theme"
            };
            _llamaStatusBanner.Paint += (s, e) =>
            {
                var p = GetPalette();
                bool ready = IsLlamaPathValid();
                var border = ready ? p.Success : p.Warning;
                using var pen = new Pen(border);
                e.Graphics.DrawRectangle(pen, 0, 0, _llamaStatusBanner.Width - 1, _llamaStatusBanner.Height - 1);
            };
            _lblLlamaStatus = new Label
            {
                Location = new Point(12, 8),
                Size = new Size(576, 20),
                Font = new Font("Segoe UI Semibold", 9F),
                Tag = "no-theme"
            };
            _llamaStatusBanner.Controls.Add(_lblLlamaStatus);

            // Card 1: Automatic Download
            _cardAutoDownload = CreateCardPanel(new Rectangle(0, 48, 600, 282));

            var lblAutoHeading = new Label
            {
                Text = "Option 1: Download official Windows llama.cpp automatically",
                Location = new Point(16, 12),
                Size = new Size(460, 22),
                Font = new Font("Segoe UI Semibold", 10F),
                Tag = "no-theme-heading"
            };

            _btRefreshRelease = new Button
            {
                Text = "Refresh",
                Location = new Point(506, 10),
                Size = new Size(78, 25),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };
            _btRefreshRelease.Click += async (_, _) => await FetchReleaseInfoAsync(force: true);

            _lblGpuHint = new Label
            {
                Text = $"Detected GPU: {_gpuInfo.PrimaryGpuName}",
                Location = new Point(16, 36),
                Size = new Size(568, 20),
                Font = new Font("Segoe UI Semibold", 8.75F),
                Tag = "no-theme-accent"
            };

            _lblReleaseInfo = new Label
            {
                Text = "Checking latest GitHub release...",
                Location = new Point(16, 58),
                Size = new Size(370, 20),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-primary"
            };

            _lnkReleases = new LinkLabel
            {
                Text = "Open GitHub Releases",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };
            _lnkReleases.Location = new Point(_cardAutoDownload.Width - _lnkReleases.PreferredWidth - 16, 58);
            _lnkReleases.LinkClicked += (_, _) => OpenUrl(_releaseInfo?.ReleasePageUrl ?? LlamaCppDownloader.ReleasesPageUrl);

            _cbBuilds = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 82),
                Size = new Size(568, 26)
            };
            _cbBuilds.SelectedIndexChanged += (_, _) => UpdateSelectedBuildDescription();

            _lblBuildDesc = new Label
            {
                Text = string.Empty,
                Location = new Point(16, 111),
                Size = new Size(568, 34),
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme-muted"
            };

            var lblInstallCaption = new Label
            {
                Text = "Install folder:",
                Location = new Point(16, 151),
                Size = new Size(88, 20),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _edInstallDir = new TextBox
            {
                Text = LlamaCppDownloader.DefaultInstallDirectory,
                Location = new Point(106, 148),
                Size = new Size(392, 23),
                Tag = "no-theme"
            };

            _btBrowseInstallDir = new Button
            {
                Text = "Browse...",
                Location = new Point(504, 147),
                Size = new Size(80, 25),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };
            _btBrowseInstallDir.Click += (_, _) =>
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select folder to install llama.cpp",
                    UseDescriptionForTitle = true,
                    InitialDirectory = Directory.Exists(_edInstallDir.Text) ? _edInstallDir.Text : AppDomain.CurrentDomain.BaseDirectory
                };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _edInstallDir.Text = dlg.SelectedPath;
            };

            _btDownloadLlama = new Button
            {
                Text = "Download && Install",
                Location = new Point(16, 184),
                Size = new Size(156, 30),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
                Enabled = false,
                Tag = "no-theme"
            };
            _btDownloadLlama.Click += BtDownloadLlama_Click;

            _btCancelDownload = new Button
            {
                Text = "Cancel",
                Location = new Point(180, 184),
                Size = new Size(82, 30),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.75F),
                Visible = false,
                Tag = "no-theme"
            };
            _btCancelDownload.Click += (_, _) => _downloadCts?.Cancel();

            _progressTrack = new Panel
            {
                Location = new Point(16, 224),
                Size = new Size(568, 12),
                Tag = "no-theme"
            };
            _progressTrack.Paint += ProgressTrack_Paint;

            _lblDownloadStatus = new Label
            {
                Text = "Pick a build above and click Download & Install.",
                Location = new Point(16, 242),
                Size = new Size(568, 28),
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme-muted"
            };

            _cardAutoDownload.Controls.AddRange([
                lblAutoHeading, _btRefreshRelease, _lblGpuHint, _lblReleaseInfo, _lnkReleases,
                _cbBuilds, _lblBuildDesc, lblInstallCaption, _edInstallDir, _btBrowseInstallDir,
                _btDownloadLlama, _btCancelDownload, _progressTrack, _lblDownloadStatus
            ]);

            // Card 2: Existing installation
            _cardManualLlama = CreateCardPanel(new Rectangle(0, 342, 600, 108));

            var lblManualHeading = new Label
            {
                Text = "Option 2: Already have llama-server.exe on your PC?",
                Location = new Point(16, 12),
                Size = new Size(568, 20),
                Font = new Font("Segoe UI Semibold", 9.5F),
                Tag = "no-theme-heading"
            };

            _edManualLlamaPath = new TextBox
            {
                Text = _llamaServerPath,
                PlaceholderText = @"C:\path\to\llama-server.exe",
                Location = new Point(16, 38),
                Size = new Size(482, 23),
                Tag = "no-theme"
            };
            _edManualLlamaPath.TextChanged += (_, _) =>
            {
                _llamaServerPath = _edManualLlamaPath.Text.Trim();
                UpdateLlamaStatusBanner();
            };

            _btBrowseLlamaExe = new Button
            {
                Text = "Browse...",
                Location = new Point(504, 37),
                Size = new Size(80, 25),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };
            _btBrowseLlamaExe.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Title = "Select llama-server.exe",
                    Filter = "llama-server.exe|llama-server.exe|Executable Files (*.exe)|*.exe|All Files (*.*)|*.*",
                    CheckFileExists = true
                };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                    _edManualLlamaPath.Text = LlamaCppDownloader.ToPortablePathIfLocal(ofd.FileName);
            };

            _ckIkLlama = new ModernCheckBox
            {
                Text = "Using ik_llama.cpp instead of standard llama.cpp",
                Location = new Point(16, 70),
                Size = new Size(440, 26),
                Checked = _isIkLlama
            };
            _ckIkLlama.CheckedChanged += (_, _) => _isIkLlama = _ckIkLlama.Checked;

            _cardManualLlama.Controls.AddRange([lblManualHeading, _edManualLlamaPath, _btBrowseLlamaExe, _ckIkLlama]);

            _pageLlamaSetup.Controls.AddRange([_llamaStatusBanner, _cardAutoDownload, _cardManualLlama]);
        }

        private void BuildExternalBackendPage()
        {
            _pageExternalBackend = new Panel { Tag = "no-theme" };
            _cardExternalConfig = CreateCardPanel(new Rectangle(0, 0, 600, 386));

            var lblHeading = new Label
            {
                Text = "Configure your external backend server",
                Location = new Point(18, 16),
                Size = new Size(564, 22),
                Font = new Font("Segoe UI Semibold", 10.5F),
                Tag = "no-theme-heading"
            };

            var lblApi = new Label
            {
                Text = "Backend API:",
                Location = new Point(18, 52),
                Size = new Size(140, 20),
                Tag = "no-theme-primary"
            };

            _cbExtApi = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(18, 74),
                Size = new Size(280, 26)
            };
            _cbExtApi.Items.AddRange(["KoboldCpp API", "OpenAI-Compatible API", "External llama.cpp Server", "Internal (LLamaSharp GGUF)"]);
            _cbExtApi.SelectedIndex = Program.Settings.BackendAPI switch
            {
                BackendAPI.KoboldAPI => 0,
                BackendAPI.OpenAI => 1,
                BackendAPI.LlamaCpp => 2,
                BackendAPI.LlamaSharp => 3,
                _ => 2
            };
            _cbExtApi.SelectedIndexChanged += (_, _) => UpdateExternalBackendFields();

            _lblExtApiDesc = new Label
            {
                Location = new Point(18, 105),
                Size = new Size(564, 34),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _lblExtUrlCaption = new Label
            {
                Text = "Server URL:",
                Location = new Point(18, 148),
                Size = new Size(300, 20),
                Tag = "no-theme-primary"
            };

            _edExtUrl = new TextBox
            {
                Text = Program.Settings.BackendUrl,
                Location = new Point(18, 170),
                Size = new Size(476, 24),
                Tag = "no-theme"
            };

            _btExtBrowseGguf = new Button
            {
                Text = "Browse...",
                Location = new Point(502, 169),
                Size = new Size(80, 25),
                FlatStyle = FlatStyle.Flat,
                Visible = false,
                Tag = "no-theme"
            };
            _btExtBrowseGguf.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Title = "Select GGUF Model File",
                    Filter = "GGUF Model Files (*.gguf)|*.gguf|All Files (*.*)|*.*",
                    CheckFileExists = true
                };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                    _edExtUrl.Text = ofd.FileName;
            };

            _lblExtKeyCaption = new Label
            {
                Text = "API Key (leave as 123 if none required):",
                Location = new Point(18, 208),
                Size = new Size(270, 20),
                Tag = "no-theme-primary"
            };

            _edExtKey = new TextBox
            {
                Text = Program.Settings.OpenAIKey,
                Location = new Point(18, 230),
                Size = new Size(272, 24),
                Tag = "no-theme"
            };

            _lblExtModelIdCaption = new Label
            {
                Text = "Model ID:",
                Location = new Point(310, 208),
                Size = new Size(270, 20),
                Tag = "no-theme-primary"
            };

            _edExtModelId = new TextBox
            {
                Text = Program.Settings.OpenAIModelID,
                Location = new Point(310, 230),
                Size = new Size(272, 24),
                Tag = "no-theme"
            };

            _btTestExternal = new Button
            {
                Text = "Test Connection",
                Location = new Point(18, 280),
                Size = new Size(146, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
                Tag = "no-theme"
            };
            _btTestExternal.Click += BtTestExternal_Click;

            _lblExtTestResult = new Label
            {
                Text = "You can test now or connect later from the Backend button on the main window.",
                Location = new Point(18, 322),
                Size = new Size(564, 42),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _cardExternalConfig.Controls.AddRange([
                lblHeading, lblApi, _cbExtApi, _lblExtApiDesc,
                _lblExtUrlCaption, _edExtUrl, _btExtBrowseGguf,
                _lblExtKeyCaption, _edExtKey, _lblExtModelIdCaption, _edExtModelId,
                _btTestExternal, _lblExtTestResult
            ]);

            _pageExternalBackend.Controls.Add(_cardExternalConfig);
            UpdateExternalBackendFields();
        }

        private void BuildModelsPage()
        {
            _pageModels = new Panel { Tag = "no-theme" };

            // Tip card
            _cardModelTips = CreateCardPanel(new Rectangle(0, 0, 600, 142));

            var lblTipTitle = new Label
            {
                Text = "About GGUF models",
                Location = new Point(16, 12),
                Size = new Size(340, 22),
                Font = new Font("Segoe UI Semibold", 10F),
                Tag = "no-theme-heading"
            };

            _lnkHuggingFace = new LinkLabel
            {
                Text = "Browse recommended models on Hugging Face",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.75F),
                Tag = "no-theme"
            };
            _lnkHuggingFace.Location = new Point(_cardModelTips.Width - _lnkHuggingFace.PreferredWidth - 16, 14);
            _lnkHuggingFace.LinkClicked += (_, _) => OpenUrl("https://huggingface.co/SerialKicked/collections");

            var lblTipBody = new Label
            {
                Text =
                    "- Point Lethe Chat at one or more folders containing .gguf model files (subfolders are scanned too).\r\n" +
                    "- For reliable long-term memory and summaries, aim for 8B+ parameter models with 16K+ context (10K minimum).\r\n" +
                    "- Drop an mmproj*.gguf file next to a model for automatic Vision, or a .jinja file to override its chat template.",
                Location = new Point(16, 40),
                Size = new Size(568, 88),
                Font = new Font("Segoe UI", 9F),
                Tag = "no-theme-muted"
            };

            _cardModelTips.Controls.AddRange([lblTipTitle, _lnkHuggingFace, lblTipBody]);

            // Folders card
            _cardModelFolders = CreateCardPanel(new Rectangle(0, 154, 600, 258));

            var lblFoldersTitle = new Label
            {
                Text = "Model search folders",
                Location = new Point(16, 12),
                Size = new Size(300, 22),
                Font = new Font("Segoe UI Semibold", 10F),
                Tag = "no-theme-heading"
            };

            _btAddFolder = new Button
            {
                Text = "+ Add Folder...",
                Location = new Point(16, 42),
                Size = new Size(134, 28),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 8.75F),
                Tag = "no-theme"
            };
            _btAddFolder.Click += (_, _) =>
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select a folder to search for GGUF models",
                    UseDescriptionForTitle = true,
                    ShowNewFolderButton = true
                };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    AddModelDirectory(dlg.SelectedPath);
            };

            _btCreateDefaultFolder = new Button
            {
                Text = "Create \"models\\\" Folder",
                Location = new Point(158, 42),
                Size = new Size(172, 28),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme"
            };
            _btCreateDefaultFolder.Click += (_, _) =>
            {
                var defaultModelsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "models");
                try
                {
                    Directory.CreateDirectory(defaultModelsDir);
                    AddModelDirectory(defaultModelsDir);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Could not create models folder:\n{ex.Message}", "Folder Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            _btRemoveFolder = new Button
            {
                Text = "Remove Selected",
                Location = new Point(464, 42),
                Size = new Size(120, 28),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme"
            };
            _btRemoveFolder.Click += (_, _) =>
            {
                if (_lstModelFolders.SelectedIndex >= 0 && _lstModelFolders.SelectedIndex < _modelDirectories.Count)
                {
                    _modelDirectories.RemoveAt(_lstModelFolders.SelectedIndex);
                    RefreshModelFoldersList();
                }
            };

            _lstModelFolders = new ListBox
            {
                Location = new Point(16, 80),
                Size = new Size(568, 128),
                BorderStyle = BorderStyle.FixedSingle,
                IntegralHeight = false,
                ItemHeight = 20,
                Font = new Font("Segoe UI", 9F),
                Tag = "no-theme"
            };

            _lblModelScanStatus = new Label
            {
                Location = new Point(16, 216),
                Size = new Size(568, 32),
                Font = new Font("Segoe UI Semibold", 8.75F),
                Tag = "no-theme"
            };

            _cardModelFolders.Controls.AddRange([
                lblFoldersTitle, _btAddFolder, _btCreateDefaultFolder, _btRemoveFolder,
                _lstModelFolders, _lblModelScanStatus
            ]);

            // Subtle non-blocking warning only if bundled RAG embedding model is missing
            _lblRagWarning = new Label
            {
                Location = new Point(0, 420),
                Size = new Size(600, 30),
                Font = new Font("Segoe UI", 8.5F),
                Visible = false,
                Tag = "no-theme"
            };

            _pageModels.Controls.AddRange([_cardModelTips, _cardModelFolders, _lblRagWarning]);
            RefreshModelFoldersList();
        }

        private void BuildProfileAndTourPage()
        {
            _pageProfileTour = new Panel { Tag = "no-theme" };

            // User profile + Theme card
            _cardProfile = CreateCardPanel(new Rectangle(0, 0, 600, 178));

            var lblProfileTitle = new Label
            {
                Text = "Your profile & appearance (optional)",
                Location = new Point(16, 12),
                Size = new Size(400, 22),
                Font = new Font("Segoe UI Semibold", 10F),
                Tag = "no-theme-heading"
            };

            var lblName = new Label
            {
                Text = "Display name (how characters address you):",
                Location = new Point(16, 40),
                Size = new Size(340, 18),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            var userChar = GetActiveUserCharacter();
            _edUserName = new TextBox
            {
                Text = userChar?.Name ?? "User",
                Location = new Point(16, 60),
                Size = new Size(350, 24),
                Tag = "no-theme"
            };

            var lblTheme = new Label
            {
                Text = "App theme:",
                Location = new Point(390, 40),
                Size = new Size(190, 18),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _cbTheme = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(390, 60),
                Size = new Size(194, 24)
            };
            _cbTheme.Items.AddRange(["Dark", "Light"]);
            _cbTheme.SelectedIndex = _selectedSkin.Equals("Light", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            _cbTheme.SelectedIndexChanged += (_, _) =>
            {
                var chosen = _cbTheme.SelectedItem?.ToString() ?? "Dark";
                if (chosen.Equals(_selectedSkin, StringComparison.OrdinalIgnoreCase))
                    return;
                _selectedSkin = chosen;
                if (_selectedSkin.Equals("Light", StringComparison.OrdinalIgnoreCase))
                    ThemeManager.ApplyLight();
                else
                    ThemeManager.ApplyDark();
                ApplyWizardTheme();
                if (Program.BigForm != null)
                {
                    ThemeManager.ReapplyTheme(Program.BigForm);
                }
            };

            var lblBio = new Label
            {
                Text = "Short bio (optional):",
                Location = new Point(16, 92),
                Size = new Size(300, 18),
                Font = new Font("Segoe UI", 8.75F),
                Tag = "no-theme-muted"
            };

            _edUserBio = new TextBox
            {
                Text = userChar?.Bio ?? string.Empty,
                PlaceholderText = "A short note about yourself so characters have context from the first message...",
                Multiline = true,
                Location = new Point(16, 112),
                Size = new Size(568, 52),
                Tag = "no-theme"
            };

            _cardProfile.Controls.AddRange([lblProfileTitle, lblName, _edUserName, lblTheme, _cbTheme, lblBio, _edUserBio]);

            // Quick Tour header
            _lblTourHeading = new Label
            {
                Text = "Three essentials to get the most out of Lethe Chat",
                Location = new Point(0, 194),
                Size = new Size(600, 24),
                Font = new Font("Segoe UI Semibold", 10.5F),
                Tag = "no-theme-primary"
            };

            _tourCards.Clear();
            var cardsData = new (string Number, string Title, string Body)[]
            {
                (
                    "01",
                    "Launch a Model",
                    "Click the Llama.cpp button on the main window to pick any GGUF, tune context size or GPU layers, and start the server in one click."
                ),
                (
                    "02",
                    "Use \"New Session\"",
                    "Click New Session at natural breaks or before context fills up. This archives the chat, summarizes it, and builds long-term memory."
                ),
                (
                    "03",
                    "Make It Yours",
                    "Edit or create characters, attach lorebooks, enable tools and skills per character, or re-run this setup wizard anytime in Settings."
                )
            };

            int cardW = 190;
            int gap = 15;
            for (int i = 0; i < cardsData.Length; i++)
            {
                var (num, title, body) = cardsData[i];
                var card = CreateCardPanel(new Rectangle(i * (cardW + gap), 226, cardW, 212));

                var lblNum = new Label
                {
                    Text = num,
                    Location = new Point(14, 14),
                    Size = new Size(44, 24),
                    Font = new Font("Segoe UI Semibold", 13F),
                    Tag = "no-theme-accent"
                };

                var lblTitle = new Label
                {
                    Text = title,
                    Location = new Point(14, 44),
                    Size = new Size(cardW - 28, 22),
                    Font = new Font("Segoe UI Semibold", 9.75F),
                    Tag = "no-theme-heading"
                };

                var lblBody = new Label
                {
                    Text = body,
                    Location = new Point(14, 72),
                    Size = new Size(cardW - 28, 126),
                    Font = new Font("Segoe UI", 8.75F),
                    Tag = "no-theme-muted"
                };

                card.Controls.AddRange([lblNum, lblTitle, lblBody]);
                _tourCards.Add(card);
                _pageProfileTour.Controls.Add(card);
            }

            _pageProfileTour.Controls.Add(_cardProfile);
            _pageProfileTour.Controls.Add(_lblTourHeading);
        }

        private void BuildFinishPage()
        {
            _pageFinish = new Panel { Tag = "no-theme" };

            _cardSummary = CreateCardPanel(new Rectangle(0, 0, 600, 248));
            _cardSummary.Paint += CardSummary_Paint;

            _cardNextStep = CreateCardPanel(new Rectangle(0, 262, 600, 184));

            var lblNextTitle = new Label
            {
                Text = "What happens next?",
                Location = new Point(18, 14),
                Size = new Size(564, 22),
                Font = new Font("Segoe UI Semibold", 10.5F),
                Tag = "no-theme-heading"
            };

            _lblNextStepBody = new Label
            {
                Location = new Point(18, 40),
                Size = new Size(564, 54),
                Font = new Font("Segoe UI", 9.25F),
                Tag = "no-theme-primary"
            };

            _btFinishOpenSettings = new Button
            {
                Text = "Finish && Open Full Settings",
                Location = new Point(18, 102),
                Size = new Size(204, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
                Tag = "no-theme"
            };
            _btFinishOpenSettings.Click += (_, _) =>
            {
                if (!_isDownloading)
                    CompleteWizard(openModelLauncher: false, openSettings: true);
            };

            _btOpenDocs = new Button
            {
                Text = "Open Documentation",
                Location = new Point(234, 102),
                Size = new Size(168, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
                Tag = "no-theme"
            };
            _btOpenDocs.Click += (_, _) => OpenUrl(DocsUrl);

            var lblDocsHint = new Label
            {
                Text = "Guides for Memory, Characters, Tools & llama.cpp: github.com/SerialKicked/Lethe-Chat/tree/master/docs",
                Location = new Point(18, 146),
                Size = new Size(564, 22),
                Font = new Font("Segoe UI", 8.25F),
                Tag = "no-theme-muted"
            };

            _cardNextStep.Controls.AddRange([lblNextTitle, _lblNextStepBody, _btFinishOpenSettings, _btOpenDocs, lblDocsHint]);
            _pageFinish.Controls.AddRange([_cardSummary, _cardNextStep]);
        }

        #endregion

        #region Navigation & Step Logic

        private void ShowStepAtIndex(int index)
        {
            if (index < 0 || index >= _activeFlow.Count)
                return;

            _currentFlowIndex = index;
            var step = _activeFlow[index];
            _visitedSteps.Add(step);

            _pageWelcome.Visible = step == WizardStep.Welcome;
            _pageLlamaSetup.Visible = step == WizardStep.LlamaSetup;
            _pageExternalBackend.Visible = step == WizardStep.ExternalBackend;
            _pageModels.Visible = step == WizardStep.Models;
            _pageProfileTour.Visible = step == WizardStep.ProfileAndTour;
            _pageFinish.Visible = step == WizardStep.Finish;

            switch (step)
            {
                case WizardStep.Welcome:
                    _lblStepTitle.Text = "Welcome to Lethe Chat";
                    _lblStepSubtitle.Text = "Let's get your local AI setup ready in just a couple of minutes.";
                    break;

                case WizardStep.LlamaSetup:
                    _lblStepTitle.Text = "Set up llama.cpp";
                    _lblStepSubtitle.Text = "Download the latest official Windows build or point to an existing llama-server.exe.";
                    UpdateLlamaStatusBanner();
                    if (!_releaseFetchStarted)
                        _ = FetchReleaseInfoAsync(force: false);
                    break;

                case WizardStep.ExternalBackend:
                    _lblStepTitle.Text = "Connect to an External Backend";
                    _lblStepSubtitle.Text = "Configure your local or LAN inference server.";
                    UpdateExternalBackendFields();
                    break;

                case WizardStep.Models:
                    _lblStepTitle.Text = "GGUF Model Folders";
                    _lblStepSubtitle.Text = "Tell Lethe Chat where your .gguf language models live.";
                    RefreshModelFoldersList();
                    UpdateRagWarningBanner();
                    break;

                case WizardStep.ProfileAndTour:
                    _lblStepTitle.Text = "Profile & Quick Tour";
                    _lblStepSubtitle.Text = "Personalize your profile and learn the key habits for great long-term memory.";
                    break;

                case WizardStep.Finish:
                    _lblStepTitle.Text = "You're Ready to Go";
                    _lblStepSubtitle.Text = "Review your setup below and start chatting.";
                    RefreshSummaryPage();
                    break;
            }

            bool isFirst = index == 0;
            bool isLast = index == _activeFlow.Count - 1;

            _btBack.Visible = !isFirst;
            _btNext.Text = isLast ? "Finish" : "Next";
            _btFinishLaunch.Visible = isLast && _useManagedLlama && IsLlamaPathValid();

            var p = GetPalette();
            if (isLast && _btFinishLaunch.Visible)
                StyleSecondaryButton(_btNext, p);
            else if (isLast)
                StylePrimaryButton(_btNext, p.Success);
            else
                StylePrimaryButton(_btNext, p.Accent);

            PositionFooterButtons();
            _sidebar.Invalidate();
        }

        private bool IsLlamaPathValid()
        {
            if (string.IsNullOrWhiteSpace(_llamaServerPath))
                return false;
            try
            {
                return File.Exists(Path.GetFullPath(_llamaServerPath));
            }
            catch
            {
                return false;
            }
        }

        private void UpdateLlamaStatusBanner()
        {
            if (_llamaStatusBanner == null || _lblLlamaStatus == null)
                return;

            var p = GetPalette();
            _lblLlamaStatus.BackColor = Color.Transparent;
            if (IsLlamaPathValid())
            {
                _llamaStatusBanner.BackColor = p.SuccessBg;
                _lblLlamaStatus.ForeColor = p.Success;
                _lblLlamaStatus.Text = $"Ready: {_llamaServerPath}";
            }
            else
            {
                _llamaStatusBanner.BackColor = p.WarningBg;
                _lblLlamaStatus.ForeColor = p.Warning;
                _lblLlamaStatus.Text = "Not configured yet — download llama.cpp below or browse to an existing llama-server.exe.";
            }
            _llamaStatusBanner.Invalidate();
        }

        private void StyleDownloadButton()
        {
            if (_btDownloadLlama == null) return;
            var p = GetPalette();
            if (_btDownloadLlama.Enabled)
            {
                StylePrimaryButton(_btDownloadLlama, p.Success);
            }
            else
            {
                _btDownloadLlama.BackColor = p.IsDark ? Color.FromArgb(0x2F, 0x32, 0x39) : Color.FromArgb(0xDF, 0xE3, 0xE8);
                _btDownloadLlama.ForeColor = p.TextMuted;
                _btDownloadLlama.FlatAppearance.BorderColor = p.Border;
                _btDownloadLlama.FlatAppearance.BorderSize = 1;
                _btDownloadLlama.Cursor = Cursors.Default;
            }
        }

        private void SetAutoDownloadAvailable(bool available)
        {
            _cbBuilds.Enabled = available && !_isDownloading;
            _edInstallDir.Enabled = available && !_isDownloading;
            _btBrowseInstallDir.Enabled = available && !_isDownloading;
            _btDownloadLlama.Enabled = available && !_isDownloading && _cbBuilds.SelectedItem != null;
            StyleDownloadButton();
        }

        private async Task FetchReleaseInfoAsync(bool force)
        {
            if (_releaseFetchStarted && !force)
                return;
            _releaseFetchStarted = true;

            _btRefreshRelease.Enabled = false;
            _cbBuilds.Items.Clear();
            SetAutoDownloadAvailable(false);
            _lblReleaseInfo.Text = "Checking latest GitHub release...";
            _lblBuildDesc.Text = string.Empty;
            _lblDownloadStatus.Text = "Contacting GitHub...";

            try
            {
                _releaseInfo = await LlamaCppDownloader.FetchLatestReleaseAsync(_gpuInfo);
                if (IsDisposed) return;

                _lblReleaseInfo.Text = $"Latest release: {_releaseInfo.DisplayVersion}";
                foreach (var build in _releaseInfo.Builds)
                    _cbBuilds.Items.Add(build);

                if (_cbBuilds.Items.Count > 0)
                {
                    _cbBuilds.SelectedIndex = 0;
                    SetAutoDownloadAvailable(true);
                    _lblDownloadStatus.Text = "Pick a build above and click Download & Install.";
                }
                else
                {
                    SetAutoDownloadAvailable(false);
                    _lblBuildDesc.Text = "No compatible Windows builds were listed in the latest release. Use Option 2 below or download manually.";
                    _lblDownloadStatus.Text = "Automatic download unavailable for this release.";
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _releaseInfo = null;
                SetAutoDownloadAvailable(false);
                _lblReleaseInfo.Text = "Offline / GitHub unreachable";
                _lblBuildDesc.Text = "Automatic download is unavailable right now. Use Option 2 below to select an existing llama-server.exe, or click Refresh once online.";
                _lblDownloadStatus.Text = ex.Message;
            }
            finally
            {
                if (!IsDisposed)
                    _btRefreshRelease.Enabled = !_isDownloading;
            }
        }

        private void UpdateSelectedBuildDescription()
        {
            if (_cbBuilds.SelectedItem is LlamaBuildOption opt)
                _lblBuildDesc.Text = opt.Description;
            else
                _lblBuildDesc.Text = string.Empty;
        }

        private async void BtDownloadLlama_Click(object? sender, EventArgs e)
        {
            if (_cbBuilds.SelectedItem is not LlamaBuildOption build)
                return;

            var destDir = _edInstallDir.Text.Trim();
            if (string.IsNullOrWhiteSpace(destDir))
            {
                MessageBox.Show(this, "Please select a destination folder for llama.cpp.", "Folder Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isDownloading = true;
            _downloadCts = new CancellationTokenSource();
            SetDownloadBusyUi(true);

            var progress = new Progress<LlamaDownloadProgress>(pr =>
            {
                if (IsDisposed) return;
                _downloadPercent = pr.Percent;
                _progressTrack.Invalidate();

                if (pr.TotalBytes > 0 && pr.SpeedBytesPerSecond > 0)
                {
                    double speedMb = pr.SpeedBytesPerSecond / (1024.0 * 1024.0);
                    _lblDownloadStatus.Text = $"{pr.Stage}  ({LlamaBuildOption.FormatBytes(pr.BytesDownloaded)} / {LlamaBuildOption.FormatBytes(pr.TotalBytes)} - {speedMb:F1} MB/s)";
                }
                else
                {
                    _lblDownloadStatus.Text = pr.Stage;
                }
            });

            try
            {
                var fullExePath = await LlamaCppDownloader.DownloadAndInstallAsync(build, destDir, progress, _downloadCts.Token);
                if (IsDisposed) return;

                var portablePath = LlamaCppDownloader.ToPortablePathIfLocal(fullExePath);
                _llamaServerPath = portablePath;
                _edManualLlamaPath.Text = portablePath;
                _ckIkLlama.Checked = false;
                _isIkLlama = false;
                _lblDownloadStatus.Text = $"Installed successfully to {portablePath}. Click Next to continue.";
                UpdateLlamaStatusBanner();
            }
            catch (OperationCanceledException)
            {
                if (IsDisposed) return;
                _downloadPercent = 0;
                _progressTrack.Invalidate();
                _lblDownloadStatus.Text = "Download cancelled.";
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _downloadPercent = 0;
                _progressTrack.Invalidate();
                _lblDownloadStatus.Text = $"Download failed: {ex.Message}";
                MessageBox.Show(this, $"Failed to download llama.cpp:\n\n{ex.Message}", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDownloading = false;
                _downloadCts?.Dispose();
                _downloadCts = null;
                if (!IsDisposed)
                    SetDownloadBusyUi(false);
            }
        }

        private void SetDownloadBusyUi(bool busy)
        {
            bool hasBuilds = _cbBuilds.Items.Count > 0;
            _btDownloadLlama.Enabled = !busy && hasBuilds && _cbBuilds.SelectedItem != null;
            StyleDownloadButton();
            _btCancelDownload.Visible = busy;
            _btRefreshRelease.Enabled = !busy;
            _cbBuilds.Enabled = !busy && hasBuilds;
            _edInstallDir.Enabled = !busy && hasBuilds;
            _btBrowseInstallDir.Enabled = !busy && hasBuilds;
            _edManualLlamaPath.Enabled = !busy;
            _btBrowseLlamaExe.Enabled = !busy;
            _btBack.Enabled = !busy;
            _btNext.Enabled = !busy;
            _btSkip.Enabled = !busy;
        }

        private void ProgressTrack_Paint(object? sender, PaintEventArgs e)
        {
            var p = GetPalette();
            var rect = _progressTrack.ClientRectangle;
            using var bg = new SolidBrush(p.IsDark ? Color.FromArgb(0x2E, 0x31, 0x39) : Color.FromArgb(0xDD, 0xE2, 0xE8));
            e.Graphics.FillRectangle(bg, rect);

            if (_downloadPercent > 0)
            {
                int w = Math.Max(2, (int)(rect.Width * (_downloadPercent / 100.0)));
                using var fill = new SolidBrush(p.Success);
                e.Graphics.FillRectangle(fill, new Rectangle(0, 0, w, rect.Height));
            }

            using var border = new Pen(p.Border);
            e.Graphics.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
        }

        private BackendAPI GetSelectedExternalApi()
        {
            return _cbExtApi.SelectedIndex switch
            {
                0 => BackendAPI.KoboldAPI,
                1 => BackendAPI.OpenAI,
                2 => BackendAPI.LlamaCpp,
                3 => BackendAPI.LlamaSharp,
                _ => BackendAPI.LlamaCpp
            };
        }

        private void UpdateExternalBackendFields()
        {
            if (_cbExtApi == null) return;
            var api = GetSelectedExternalApi();

            bool isOpenAi = api == BackendAPI.OpenAI;
            bool isLlamaSharp = api == BackendAPI.LlamaSharp;

            _lblExtKeyCaption.Visible = isOpenAi;
            _edExtKey.Visible = isOpenAi;
            _lblExtModelIdCaption.Visible = isOpenAi;
            _edExtModelId.Visible = isOpenAi;

            _btExtBrowseGguf.Visible = isLlamaSharp;
            _btTestExternal.Enabled = !isLlamaSharp;
            _edExtUrl.Width = isLlamaSharp ? 476 : 564;

            _lblExtUrlCaption.Text = isLlamaSharp ? "Path to GGUF model file:" : "Server URL:";
            _lblExtApiDesc.Text = api switch
            {
                BackendAPI.KoboldAPI => "Text-completion backend. Supports Text-to-Speech (TTS). Default URL is usually http://localhost:5001",
                BackendAPI.OpenAI => "Works with LM Studio, Text Generation WebUI, Ollama, or any OpenAI-compatible server.",
                BackendAPI.LlamaCpp => "Connects to a llama-server instance you launch yourself. Default URL is usually http://localhost:8080",
                BackendAPI.LlamaSharp => "Runs a GGUF file directly inside Lethe Chat without an external server (text completion only).",
                _ => string.Empty
            };
        }

        private async void BtTestExternal_Click(object? sender, EventArgs e)
        {
            var url = _edExtUrl.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                _lblExtTestResult.Text = "Please enter a server URL first.";
                return;
            }

            var p = GetPalette();
            _btTestExternal.Enabled = false;
            _lblExtTestResult.ForeColor = p.TextMuted;
            _lblExtTestResult.Text = "Testing connection...";

            try
            {
                var api = GetSelectedExternalApi();
                var key = string.IsNullOrWhiteSpace(_edExtKey.Text) ? "123" : _edExtKey.Text.Trim();
                LLMEngine.Setup(url, api, key);
                bool ok = await LLMEngine.CheckBackend();
                if (IsDisposed) return;

                if (ok)
                {
                    _lblExtTestResult.ForeColor = p.Success;
                    _lblExtTestResult.Text = "Connection successful! Server responded as expected.";
                }
                else
                {
                    _lblExtTestResult.ForeColor = p.Warning;
                    _lblExtTestResult.Text = "Could not reach the server. Make sure it is running, or continue and connect later from the Backend button.";
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _lblExtTestResult.ForeColor = p.Warning;
                _lblExtTestResult.Text = $"Connection check failed: {ex.Message}";
            }
            finally
            {
                if (!IsDisposed)
                    _btTestExternal.Enabled = GetSelectedExternalApi() != BackendAPI.LlamaSharp;
            }
        }

        private void AddModelDirectory(string path)
        {
            var clean = path.Trim();
            if (string.IsNullOrWhiteSpace(clean))
                return;
            if (!_modelDirectories.Contains(clean, StringComparer.OrdinalIgnoreCase))
                _modelDirectories.Add(clean);
            RefreshModelFoldersList();
        }

        private void RefreshModelFoldersList()
        {
            if (_lstModelFolders == null) return;

            _lstModelFolders.Items.Clear();
            foreach (var dir in _modelDirectories)
                _lstModelFolders.Items.Add(dir);

            _scannedModelCount = CountGgufModels(_modelDirectories);
            UpdateModelScanStatus();
        }

        private static int CountGgufModels(IEnumerable<string> directories)
        {
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dir in directories)
            {
                if (!Directory.Exists(dir))
                    continue;
                try
                {
                    foreach (var file in Directory.GetFiles(dir, "*.gguf", SearchOption.AllDirectories))
                    {
                        var name = Path.GetFileName(file);
                        if (!name.StartsWith("mmproj", StringComparison.OrdinalIgnoreCase))
                            unique.Add(file);
                    }
                }
                catch
                {
                    // Skip folders without read permission.
                }
            }
            return unique.Count;
        }

        private void UpdateModelScanStatus()
        {
            if (_lblModelScanStatus == null) return;
            var p = GetPalette();

            if (_modelDirectories.Count == 0)
            {
                _lblModelScanStatus.ForeColor = p.TextMuted;
                _lblModelScanStatus.Text = "No model folders added yet. Add an existing GGUF folder or create the default \"models\\\" folder.";
            }
            else if (_scannedModelCount > 0)
            {
                _lblModelScanStatus.ForeColor = p.Success;
                _lblModelScanStatus.Text = $"Found {_scannedModelCount} GGUF model{(_scannedModelCount == 1 ? string.Empty : "s")} across {_modelDirectories.Count} folder{(_modelDirectories.Count == 1 ? string.Empty : "s")}.";
            }
            else
            {
                _lblModelScanStatus.ForeColor = p.TextMuted;
                _lblModelScanStatus.Text = "0 GGUF models found right now. You can drop .gguf files into your folder later and click Refresh in the Model Launcher.";
            }
        }

        private void UpdateRagWarningBanner()
        {
            if (_lblRagWarning == null) return;
            var ragPath = Program.Settings.RAGModelPath;
            bool missing = !string.IsNullOrWhiteSpace(ragPath) && !File.Exists(ragPath);
            _lblRagWarning.Visible = missing;
            if (missing)
            {
                var p = GetPalette();
                _lblRagWarning.ForeColor = p.Warning;
                _lblRagWarning.Text = $"Note: Embedding model ({ragPath}) was not found. Semantic RAG memory requires gte-large.Q6_K.gguf in data/classifiers/.";
            }
        }

        private Character? GetActiveUserCharacter()
        {
            if (DataFiles.Characters.TryGetValue(Program.Settings.UserFile, out var c) && c.IsUser)
                return c;
            return DataFiles.Characters.Values.FirstOrDefault(ch => ch.IsUser);
        }

        private void RefreshSummaryPage()
        {
            _summaryItems.Clear();

            if (_useManagedLlama)
            {
                bool llamaReady = IsLlamaPathValid();
                _summaryItems.Add(("Backend Mode", "Managed llama.cpp (Recommended)", true));
                _summaryItems.Add((
                    "llama-server.exe",
                    llamaReady ? _llamaServerPath : "Not set yet — configure later in Settings -> Backend",
                    llamaReady));

                _scannedModelCount = CountGgufModels(_modelDirectories);
                string modelSummary = _modelDirectories.Count == 0
                    ? "No folders configured yet"
                    : $"{_modelDirectories.Count} folder{(_modelDirectories.Count == 1 ? "" : "s")} ({_scannedModelCount} GGUF model{(_scannedModelCount == 1 ? "" : "s")} found)";
                _summaryItems.Add(("GGUF Model Library", modelSummary, _modelDirectories.Count > 0));
            }
            else
            {
                var api = GetSelectedExternalApi();
                _summaryItems.Add(("Backend Mode", $"External Backend ({api})", true));
                var url = string.IsNullOrWhiteSpace(_edExtUrl.Text) ? "(not entered)" : _edExtUrl.Text.Trim();
                _summaryItems.Add(("Server / Path", url, !string.IsNullOrWhiteSpace(_edExtUrl.Text)));
            }

            var displayName = string.IsNullOrWhiteSpace(_edUserName.Text) ? "User" : _edUserName.Text.Trim();
            _summaryItems.Add(("User Profile", $"{displayName}  (Theme: {_selectedSkin})", true));

            if (_useManagedLlama && IsLlamaPathValid() && _scannedModelCount > 0)
            {
                _lblNextStepBody.Text =
                    "Everything is configured and your GGUF models are ready to go!\r\n" +
                    "Click \"Finish & Open Model Launcher\" below to pick a model and start llama-server, or click \"Finish\" to head straight to the main window.";
            }
            else if (_useManagedLlama && IsLlamaPathValid())
            {
                _lblNextStepBody.Text =
                    "llama.cpp is installed and ready. Drop any .gguf model into your model folder, then click the Llama.cpp button on the main window to scan and launch it.";
            }
            else if (_useManagedLlama)
            {
                _lblNextStepBody.Text =
                    "Your preferences have been prepared. Whenever you're ready to download or locate llama-server.exe, open Settings -> Backend or click the Llama.cpp button.";
            }
            else
            {
                _lblNextStepBody.Text =
                    "Click Finish to enter Lethe Chat. Use the Backend button in the top panel whenever you want to connect or switch external servers.";
            }

            _cardSummary.Invalidate();
        }

        private void CardSummary_Paint(object? sender, PaintEventArgs e)
        {
            var p = GetPalette();
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var borderPen = new Pen(p.Border);
            g.DrawRectangle(borderPen, 0, 0, _cardSummary.Width - 1, _cardSummary.Height - 1);

            using var titleFont = new Font("Segoe UI Semibold", 10.5F);
            TextRenderer.DrawText(g, "Setup Summary", titleFont, new Point(18, 14), p.TextPrimary);

            int y = 50;
            using var labelFont = new Font("Segoe UI Semibold", 9.25F);
            using var detailFont = new Font("Segoe UI", 9F);
            using var badgeFont = new Font("Segoe UI Semibold", 8F);

            foreach (var (label, detail, isReady) in _summaryItems)
            {
                // Status pill
                var pillRect = new Rectangle(18, y + 2, 46, 20);
                var pillBg = isReady ? p.SuccessBg : p.WarningBg;
                var pillFg = isReady ? p.Success : p.Warning;
                using (var b = new SolidBrush(pillBg))
                    g.FillRectangle(b, pillRect);
                using (var pen = new Pen(pillFg))
                    g.DrawRectangle(pen, pillRect);
                TextRenderer.DrawText(g, isReady ? "OK" : "TODO", badgeFont, pillRect, pillFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, label, labelFont, new Rectangle(76, y, 160, 22), p.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(g, detail, detailFont, new Rectangle(236, y, 346, 24), p.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                y += 46;
            }
        }

        #endregion

        #region Persist & Close

        private void CompleteWizard(bool openModelLauncher, bool openSettings = false)
        {
            try
            {
                Program.Settings.ManagedLlama = _useManagedLlama;
                Program.Settings.Skin = _selectedSkin;
                Program.Settings.OnboardingCompleted = true;

                if (_useManagedLlama)
                {
                    Program.Settings.PathToLlamaCppServer = _llamaServerPath.Trim();
                    Program.Settings.IsIkLlama = _isIkLlama;
                    Program.Settings.BackendAPI = BackendAPI.LlamaCpp;

                    Program.Settings.ModelDirectories.Clear();
                    foreach (var dir in _modelDirectories)
                        Program.Settings.ModelDirectories.Add(dir);

                    // Rescan local model database
                    DataFiles.LocalModels.SearchModels(false);
                    DataFiles.LocalModels.PruneModels();
                    File.WriteAllText("modelDB.json", JsonConvert.SerializeObject(DataFiles.LocalModels, Formatting.Indented));
                }
                else
                {
                    Program.Settings.BackendAPI = GetSelectedExternalApi();
                    if (!string.IsNullOrWhiteSpace(_edExtUrl.Text))
                        Program.Settings.BackendUrl = _edExtUrl.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(_edExtKey.Text))
                        Program.Settings.OpenAIKey = _edExtKey.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(_edExtModelId.Text))
                        Program.Settings.OpenAIModelID = _edExtModelId.Text.Trim();
                }

                // Persist user profile edits
                var userChar = GetActiveUserCharacter();
                if (userChar != null)
                {
                    var newName = _edUserName.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(newName))
                        userChar.Name = newName;
                    userChar.Bio = _edUserBio.Text.Trim();
                    Directory.CreateDirectory("data/chars");
                    (userChar as IFile).SaveToFile(Path.Combine("data", "chars", userChar.UniqueName + ".json"));
                    if (LLMEngine.User?.UniqueName == userChar.UniqueName)
                    {
                        LLMEngine.User.Name = userChar.Name;
                        LLMEngine.User.Bio = userChar.Bio;
                    }
                }

                File.WriteAllText("settings.json", JsonConvert.SerializeObject(Program.Settings, Formatting.Indented));

                OpenModelLauncherOnClose = openModelLauncher && _useManagedLlama && IsLlamaPathValid();
                OpenSettingsOnClose = openSettings;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"An error occurred while saving setup settings:\n\n{ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfirmSkipAndClose()
        {
            var res = MessageBox.Show(
                this,
                "Skip the initial setup for now?\n\nYou can re-run the Setup Wizard anytime from Settings -> Application.",
                "Skip Setup",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res != DialogResult.Yes)
                return;

            try
            {
                Program.Settings.OnboardingCompleted = true;
                File.WriteAllText("settings.json", JsonConvert.SerializeObject(Program.Settings, Formatting.Indented));
            }
            catch
            {
                // Ignore write failures on skip.
            }

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void OnboardingWizardForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isDownloading)
            {
                var confirm = MessageBox.Show(
                    this,
                    "A download is currently in progress. Cancel the download and close setup?",
                    "Download in Progress",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
                _downloadCts?.Cancel();
            }

            // If the user closed the window via the X button on first run, mark onboarding completed
            // so it doesn't loop forever on every startup.
            if (_isFirstRun && DialogResult == DialogResult.Cancel && !Program.Settings.OnboardingCompleted)
            {
                try
                {
                    Program.Settings.OnboardingCompleted = true;
                    File.WriteAllText("settings.json", JsonConvert.SerializeObject(Program.Settings, Formatting.Indented));
                }
                catch { }
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch { }
        }

        private static (string Title, string Subtitle) GetStepSidebarText(WizardStep step)
        {
            return step switch
            {
                WizardStep.Welcome => ("Welcome", "Backend mode"),
                WizardStep.LlamaSetup => ("llama.cpp", "Download or locate"),
                WizardStep.ExternalBackend => ("Backend", "Server connection"),
                WizardStep.Models => ("GGUF Models", "Model folders"),
                WizardStep.ProfileAndTour => ("Quick Tour", "Profile & basics"),
                WizardStep.Finish => ("Finish", "Review & launch"),
                _ => (step.ToString(), string.Empty)
            };
        }

        #endregion

        #region Custom Painted Controls (Sidebar & Mode Cards)

        private sealed class SidebarPanel : Panel
        {
            private readonly OnboardingWizardForm _owner;
            private int _hoveredStep = -1;

            public SidebarPanel(OnboardingWizardForm owner)
            {
                _owner = owner;
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            private Rectangle GetStepRect(int index) => new(14, 118 + index * 54, Width - 28, 46);

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int hit = -1;
                if (!_owner._isDownloading)
                {
                    for (int i = 0; i < _owner._activeFlow.Count; i++)
                    {
                        if (GetStepRect(i).Contains(e.Location) && CanJumpToStep(i))
                        {
                            hit = i;
                            break;
                        }
                    }
                }
                if (hit != _hoveredStep)
                {
                    _hoveredStep = hit;
                    Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (_hoveredStep != -1)
                {
                    _hoveredStep = -1;
                    Cursor = Cursors.Default;
                    Invalidate();
                }
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                if (_owner._isDownloading) return;
                for (int i = 0; i < _owner._activeFlow.Count; i++)
                {
                    if (GetStepRect(i).Contains(e.Location) && CanJumpToStep(i))
                    {
                        _owner.ShowStepAtIndex(i);
                        break;
                    }
                }
            }

            private bool CanJumpToStep(int flowIndex)
            {
                if (flowIndex == _owner._currentFlowIndex)
                    return false;
                return flowIndex < _owner._currentFlowIndex || _owner._visitedSteps.Contains(_owner._activeFlow[flowIndex]);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var p = _owner.GetPalette();

                using (var bg = new SolidBrush(p.SidebarBg))
                    g.FillRectangle(bg, ClientRectangle);

                // Right border divider
                using (var border = new Pen(p.Border))
                    g.DrawLine(border, Width - 1, 0, Width - 1, Height);

                // Brand header
                var iconRect = new Rectangle(20, 24, 44, 44);
                if (_owner._brandImage != null)
                {
                    using var clip = new GraphicsPath();
                    clip.AddEllipse(iconRect);
                    var state = g.Save();
                    g.SetClip(clip);
                    g.DrawImage(_owner._brandImage, iconRect);
                    g.Restore(state);
                    using var ring = new Pen(p.Accent, 1.5f);
                    g.DrawEllipse(ring, iconRect);
                }
                else
                {
                    using var b = new SolidBrush(p.Accent);
                    g.FillEllipse(b, iconRect);
                    using var f = new Font("Segoe UI Semibold", 15F);
                    TextRenderer.DrawText(g, "L", f, iconRect, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                using (var brandFont = new Font("Segoe UI Semibold", 12.5F))
                using (var subFont = new Font("Segoe UI", 8.5F))
                {
                    TextRenderer.DrawText(g, "Lethe Chat", brandFont, new Point(74, 26), p.TextPrimary);
                    TextRenderer.DrawText(g, "Setup Guide", subFont, new Point(75, 49), p.TextMuted);
                }

                using (var sep = new Pen(p.Border))
                    g.DrawLine(sep, 18, 92, Width - 18, 92);

                // Step items
                using var numFont = new Font("Segoe UI Semibold", 8.5F);
                using var stepTitleFont = new Font("Segoe UI Semibold", 9.25F);
                using var stepSubFont = new Font("Segoe UI", 8F);

                for (int i = 0; i < _owner._activeFlow.Count; i++)
                {
                    var step = _owner._activeFlow[i];
                    var rect = GetStepRect(i);
                    bool isCurrent = i == _owner._currentFlowIndex;
                    bool isCompleted = i < _owner._currentFlowIndex;
                    bool isHovered = i == _hoveredStep;

                    if (isCurrent)
                    {
                        using var pillBrush = new SolidBrush(p.CardSelectedBg);
                        g.FillRectangle(pillBrush, rect);
                        using var accentBar = new SolidBrush(p.Accent);
                        g.FillRectangle(accentBar, new Rectangle(rect.X, rect.Y, 3, rect.Height));
                    }
                    else if (isHovered)
                    {
                        using var hoverBrush = new SolidBrush(p.CardHoverBg);
                        g.FillRectangle(hoverBrush, rect);
                    }

                    // Step circle
                    var circleRect = new Rectangle(rect.X + 12, rect.Y + 10, 26, 26);
                    if (isCurrent)
                    {
                        using var b = new SolidBrush(p.Accent);
                        g.FillEllipse(b, circleRect);
                        TextRenderer.DrawText(g, (i + 1).ToString(), numFont, circleRect, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                    else if (isCompleted)
                    {
                        using var b = new SolidBrush(p.Success);
                        g.FillEllipse(b, circleRect);
                        // Draw crisp checkmark
                        using var ckPen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                        g.DrawLines(ckPen, [
                            new Point(circleRect.X + 7, circleRect.Y + 13),
                            new Point(circleRect.X + 11, circleRect.Y + 17),
                            new Point(circleRect.X + 19, circleRect.Y + 9)
                        ]);
                    }
                    else
                    {
                        using var pen = new Pen(p.Border, 1.5f);
                        g.DrawEllipse(pen, circleRect);
                        TextRenderer.DrawText(g, (i + 1).ToString(), numFont, circleRect, p.TextMuted,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }

                    var (title, subtitle) = GetStepSidebarText(step);
                    var titleColor = isCurrent || isCompleted ? p.TextPrimary : p.TextMuted;
                    TextRenderer.DrawText(g, title, stepTitleFont, new Point(rect.X + 48, rect.Y + 6), titleColor);
                    TextRenderer.DrawText(g, subtitle, stepSubFont, new Point(rect.X + 48, rect.Y + 24), p.TextMuted);
                }

                // Bottom privacy note
                int footY = Height - 70;
                using (var sep = new Pen(p.Border))
                    g.DrawLine(sep, 18, footY, Width - 18, footY);

                using var noteFont = new Font("Segoe UI", 8F);
                TextRenderer.DrawText(
                    g,
                    "100% Local. Portable.\r\nNo accounts. No telemetry.",
                    noteFont,
                    new Rectangle(18, footY + 12, Width - 36, 44),
                    p.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.WordBreak);
            }
        }

        private sealed class ModeCardPanel : Panel
        {
            private readonly OnboardingWizardForm _owner;
            private readonly string _title;
            private readonly string _badge;
            private readonly bool _badgeIsSuccess;
            private readonly string _description;
            private bool _selected;
            private bool _hovered;

            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
            public bool Selected
            {
                get => _selected;
                set
                {
                    if (_selected != value)
                    {
                        _selected = value;
                        Invalidate();
                    }
                }
            }

            public ModeCardPanel(
                OnboardingWizardForm owner,
                string title,
                string badge,
                bool badgeIsSuccess,
                string description,
                bool selected)
            {
                _owner = owner;
                _title = title;
                _badge = badge;
                _badgeIsSuccess = badgeIsSuccess;
                _description = description;
                _selected = selected;

                DoubleBuffered = true;
                Cursor = Cursors.Hand;
                Tag = "no-theme";
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                _hovered = true;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hovered = false;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var p = _owner.GetPalette();

                var bg = _selected ? p.CardSelectedBg : (_hovered ? p.CardHoverBg : p.CardBg);
                using (var b = new SolidBrush(bg))
                    g.FillRectangle(b, ClientRectangle);

                var borderColor = _selected ? p.Accent : p.Border;
                float borderWidth = _selected ? 2f : 1f;
                using (var pen = new Pen(borderColor, borderWidth))
                    g.DrawRectangle(pen, borderWidth / 2f, borderWidth / 2f, Width - borderWidth, Height - borderWidth);

                // Radio circle
                var radioRect = new Rectangle(18, 22, 18, 18);
                using (var pen = new Pen(_selected ? p.Accent : p.TextMuted, 1.75f))
                    g.DrawEllipse(pen, radioRect);
                if (_selected)
                {
                    using var dot = new SolidBrush(p.Accent);
                    g.FillEllipse(dot, new Rectangle(radioRect.X + 4, radioRect.Y + 4, 10, 10));
                }

                // Title
                using var titleFont = new Font("Segoe UI Semibold", 11.5F);
                var titleSize = TextRenderer.MeasureText(_title, titleFont);
                TextRenderer.DrawText(g, _title, titleFont, new Point(48, 19), p.TextPrimary);

                // Badge pill
                using var badgeFont = new Font("Segoe UI Semibold", 7.75F);
                var badgeSize = TextRenderer.MeasureText(_badge, badgeFont);
                var badgeRect = new Rectangle(48 + titleSize.Width + 10, 21, badgeSize.Width + 12, 20);
                var badgeBg = _badgeIsSuccess ? p.SuccessBg : (p.IsDark ? Color.FromArgb(0x32, 0x35, 0x3D) : Color.FromArgb(0xE8, 0xEC, 0xF1));
                var badgeFg = _badgeIsSuccess ? p.Success : p.TextMuted;
                using (var b = new SolidBrush(badgeBg))
                    g.FillRectangle(b, badgeRect);
                using (var pen = new Pen(badgeFg))
                    g.DrawRectangle(pen, badgeRect);
                TextRenderer.DrawText(g, _badge, badgeFont, badgeRect, badgeFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Description
                using var descFont = new Font("Segoe UI", 9.25F);
                TextRenderer.DrawText(
                    g,
                    _description,
                    descFont,
                    new Rectangle(48, 52, Width - 68, Height - 64),
                    p.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.WordBreak);
            }
        }

        #endregion
    }
}
