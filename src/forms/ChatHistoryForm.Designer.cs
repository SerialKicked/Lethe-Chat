using LetheChat.Controls;

namespace LetheChat.Forms
{
    partial class ChatHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CleanupResources();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChatHistoryForm));
            _headerPanel = new Panel();
            _tblHeader = new TableLayoutPanel();
            _lblFormTitle = new Label();
            _lblSaveState = new Label();
            _lblHeaderStats = new Label();
            _mainTabs = new ModernTabControl();
            _tabSessions = new TabPage();
            _sessionsSplit = new SplitContainer();
            _listSessions = new ListView();
            _colSessTitle = new ColumnHeader();
            _colSessDate = new ColumnHeader();
            _colSessMsgs = new ColumnHeader();
            _colSessId = new ColumnHeader();
            _tblSessionSearch = new TableLayoutPanel();
            _edSessionSearch = new TextBox();
            _cbSessionFilter = new ModernComboBox();
            _tblSessionLeftActions = new TableLayoutPanel();
            _tblSessionSelectionRow = new TableLayoutPanel();
            _btSetActive = new Button();
            _btInsertSession = new Button();
            _btDeleteSession = new Button();
            _tblSessionMaintenanceRow = new TableLayoutPanel();
            _btEmbedAll = new Button();
            _btDeleteAll = new Button();
            _sessionDetailSplit = new SplitContainer();
            _sessionDetailTabs = new ModernTabControl();
            _tabSessOverview = new TabPage();
            _tblSessOverview = new TableLayoutPanel();
            _tblSessTitleHeader = new TableLayoutPanel();
            _lblSessTitleCaption = new Label();
            _lblSessionMeta = new Label();
            _ckIsRoleplay = new ModernCheckBox();
            _edSessionTitle = new TextBox();
            _tblSessSumHeader = new TableLayoutPanel();
            _lblSessSumCaption = new Label();
            _lblSessionTokens = new Label();
            _edSessionSummary = new TextBox();
            _tblSessActions = new TableLayoutPanel();
            _flowSessLeftActions = new FlowLayoutPanel();
            _btSaveSession = new Button();
            _btUpdateEmbeds = new Button();
            _btMoodCheck = new Button();
            _btRecheckRp = new Button();
            _btMoveToTop = new Button();
            _btRegenerateSession = new Button();
            _tabSessMetadata = new TabPage();
            _tblSessMetadata = new TableLayoutPanel();
            _lblMetaRelCaption = new Label();
            _numRelevance = new ModernNumericUpDown();
            _lblMetaKwCaption = new Label();
            _edMetaKeywords = new TextBox();
            _lblMetaScenCaption = new Label();
            _edScenario = new TextBox();
            _lblMetaGoalsCaption = new Label();
            _edFutureGoals = new TextBox();
            _tabSessActivation = new TabPage();
            _tblSessActivation = new TableLayoutPanel();
            _flowActivationChecks = new FlowLayoutPanel();
            _ckKwEnabled = new ModernCheckBox();
            _ckSticky = new ModernCheckBox();
            _ckCaseSensitive = new ModernCheckBox();
            _lblKw1Caption = new Label();
            _lblKwLinkCaption = new Label();
            _lblKw2Caption = new Label();
            _edKw1 = new TextBox();
            _cbKwLink = new ModernComboBox();
            _edKw2 = new TextBox();
            _lblActivationHint = new Label();
            _webSessionContent = new Microsoft.Web.WebView2.WinForms.WebView2();
            _transcriptHeader = new Panel();
            _tblTranscriptHeader = new TableLayoutPanel();
            _lblTranscriptTitle = new Label();
            _ckShowHidden = new ModernCheckBox();
            _tabPeriods = new TabPage();
            _periodsSplit = new SplitContainer();
            _listPeriods = new ListView();
            _colPeriodType = new ColumnHeader();
            _colPeriodName = new ColumnHeader();
            _colPeriodSources = new ColumnHeader();
            _colPeriodStatus = new ColumnHeader();
            _tblPeriodFilter = new TableLayoutPanel();
            _edPeriodSearch = new TextBox();
            _cbPeriodFilter = new ModernComboBox();
            _tblPeriodBottom = new TableLayoutPanel();
            _lblPeriodListStatus = new Label();
            _tblPeriodGenButtons = new TableLayoutPanel();
            _btUpdatePeriods = new Button();
            _btRegenerateAllPeriods = new Button();
            _periodDetailSplit = new SplitContainer();
            _tblPeriodEditor = new TableLayoutPanel();
            _tblPeriodHeadRow = new TableLayoutPanel();
            _lblPeriodTitle = new Label();
            _lblPeriodBadge = new Label();
            _lblPeriodMeta = new Label();
            _tblPeriodSumRow = new TableLayoutPanel();
            _lblPeriodSumCaption = new Label();
            _lblPeriodTokens = new Label();
            _edPeriodContent = new TextBox();
            _tblPeriodActions = new TableLayoutPanel();
            _flowPeriodLeftActions = new FlowLayoutPanel();
            _btSavePeriod = new Button();
            _btDeletePeriod = new Button();
            _btRerollPeriod = new Button();
            _listPeriodSources = new ListView();
            _colSrcType = new ColumnHeader();
            _colSrcName = new ColumnHeader();
            _colSrcDate = new ColumnHeader();
            _colSrcPreview = new ColumnHeader();
            _sourcesHeader = new Panel();
            _tblSourcesHeader = new TableLayoutPanel();
            _lblSourcesTitle = new Label();
            _lblSourcesHint = new Label();
            _periodDisabledBanner = new Panel();
            _lblPeriodDisabledNotice = new Label();
            _headerPanel.SuspendLayout();
            _tblHeader.SuspendLayout();
            _mainTabs.SuspendLayout();
            _tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_sessionsSplit).BeginInit();
            _sessionsSplit.Panel1.SuspendLayout();
            _sessionsSplit.Panel2.SuspendLayout();
            _sessionsSplit.SuspendLayout();
            _tblSessionSearch.SuspendLayout();
            _tblSessionLeftActions.SuspendLayout();
            _tblSessionSelectionRow.SuspendLayout();
            _tblSessionMaintenanceRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_sessionDetailSplit).BeginInit();
            _sessionDetailSplit.Panel1.SuspendLayout();
            _sessionDetailSplit.Panel2.SuspendLayout();
            _sessionDetailSplit.SuspendLayout();
            _sessionDetailTabs.SuspendLayout();
            _tabSessOverview.SuspendLayout();
            _tblSessOverview.SuspendLayout();
            _tblSessTitleHeader.SuspendLayout();
            _tblSessSumHeader.SuspendLayout();
            _tblSessActions.SuspendLayout();
            _flowSessLeftActions.SuspendLayout();
            _tabSessMetadata.SuspendLayout();
            _tblSessMetadata.SuspendLayout();
            _tabSessActivation.SuspendLayout();
            _tblSessActivation.SuspendLayout();
            _flowActivationChecks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_webSessionContent).BeginInit();
            _transcriptHeader.SuspendLayout();
            _tblTranscriptHeader.SuspendLayout();
            _tabPeriods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_periodsSplit).BeginInit();
            _periodsSplit.Panel1.SuspendLayout();
            _periodsSplit.Panel2.SuspendLayout();
            _periodsSplit.SuspendLayout();
            _tblPeriodFilter.SuspendLayout();
            _tblPeriodBottom.SuspendLayout();
            _tblPeriodGenButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_periodDetailSplit).BeginInit();
            _periodDetailSplit.Panel1.SuspendLayout();
            _periodDetailSplit.Panel2.SuspendLayout();
            _periodDetailSplit.SuspendLayout();
            _tblPeriodEditor.SuspendLayout();
            _tblPeriodHeadRow.SuspendLayout();
            _tblPeriodSumRow.SuspendLayout();
            _tblPeriodActions.SuspendLayout();
            _flowPeriodLeftActions.SuspendLayout();
            _sourcesHeader.SuspendLayout();
            _tblSourcesHeader.SuspendLayout();
            _periodDisabledBanner.SuspendLayout();
            SuspendLayout();
            // 
            // _headerPanel
            // 
            _headerPanel.BackColor = Color.FromArgb(21, 21, 21);
            _headerPanel.Controls.Add(_tblHeader);
            _headerPanel.Dock = DockStyle.Top;
            _headerPanel.Location = new Point(0, 0);
            _headerPanel.Name = "_headerPanel";
            _headerPanel.Padding = new Padding(14, 0, 14, 0);
            _headerPanel.Size = new Size(1280, 46);
            _headerPanel.TabIndex = 0;
            _headerPanel.Tag = "no-theme";
            // 
            // _tblHeader
            // 
            _tblHeader.BackColor = Color.FromArgb(21, 21, 21);
            _tblHeader.ColumnCount = 3;
            _tblHeader.ColumnStyles.Add(new ColumnStyle());
            _tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblHeader.ColumnStyles.Add(new ColumnStyle());
            _tblHeader.Controls.Add(_lblFormTitle, 0, 0);
            _tblHeader.Controls.Add(_lblSaveState, 1, 0);
            _tblHeader.Controls.Add(_lblHeaderStats, 2, 0);
            _tblHeader.Dock = DockStyle.Fill;
            _tblHeader.Location = new Point(14, 0);
            _tblHeader.Name = "_tblHeader";
            _tblHeader.RowCount = 1;
            _tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblHeader.Size = new Size(1252, 46);
            _tblHeader.TabIndex = 0;
            _tblHeader.Tag = "no-theme";
            // 
            // _lblFormTitle
            // 
            _lblFormTitle.Anchor = AnchorStyles.Left;
            _lblFormTitle.AutoSize = true;
            _lblFormTitle.BackColor = Color.FromArgb(21, 21, 21);
            _lblFormTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            _lblFormTitle.ForeColor = Color.FromArgb(230, 230, 230);
            _lblFormTitle.Location = new Point(3, 13);
            _lblFormTitle.Name = "_lblFormTitle";
            _lblFormTitle.Size = new Size(94, 20);
            _lblFormTitle.TabIndex = 0;
            _lblFormTitle.Tag = "no-theme";
            _lblFormTitle.Text = "Chat History";
            // 
            // _lblSaveState
            // 
            _lblSaveState.Anchor = AnchorStyles.Left;
            _lblSaveState.AutoSize = true;
            _lblSaveState.BackColor = Color.FromArgb(21, 21, 21);
            _lblSaveState.ForeColor = Color.FromArgb(159, 159, 159);
            _lblSaveState.Location = new Point(112, 15);
            _lblSaveState.Margin = new Padding(12, 0, 0, 0);
            _lblSaveState.Name = "_lblSaveState";
            _lblSaveState.Size = new Size(0, 15);
            _lblSaveState.TabIndex = 1;
            _lblSaveState.Tag = "no-theme";
            // 
            // _lblHeaderStats
            // 
            _lblHeaderStats.Anchor = AnchorStyles.Right;
            _lblHeaderStats.AutoSize = true;
            _lblHeaderStats.BackColor = Color.FromArgb(21, 21, 21);
            _lblHeaderStats.ForeColor = Color.FromArgb(159, 159, 159);
            _lblHeaderStats.Location = new Point(1250, 15);
            _lblHeaderStats.Name = "_lblHeaderStats";
            _lblHeaderStats.Size = new Size(0, 15);
            _lblHeaderStats.TabIndex = 2;
            _lblHeaderStats.Tag = "no-theme";
            // 
            // _mainTabs
            // 
            _mainTabs.Appearance = TabAppearance.Buttons;
            _mainTabs.Controls.Add(_tabSessions);
            _mainTabs.Controls.Add(_tabPeriods);
            _mainTabs.Dock = DockStyle.Fill;
            _mainTabs.Font = new Font("Segoe UI", 9F);
            _mainTabs.ItemSize = new Size(0, 36);
            _mainTabs.Location = new Point(0, 46);
            _mainTabs.Name = "_mainTabs";
            _mainTabs.SelectedIndex = 0;
            _mainTabs.Size = new Size(1280, 714);
            _mainTabs.TabIndex = 1;
            _mainTabs.SelectedIndexChanged += MainTabs_SelectedIndexChanged;
            // 
            // _tabSessions
            // 
            _tabSessions.BackColor = Color.FromArgb(37, 37, 37);
            _tabSessions.Controls.Add(_sessionsSplit);
            _tabSessions.Font = new Font("Segoe UI", 9F);
            _tabSessions.ForeColor = Color.FromArgb(230, 230, 230);
            _tabSessions.Location = new Point(4, 40);
            _tabSessions.Name = "_tabSessions";
            _tabSessions.Padding = new Padding(6);
            _tabSessions.Size = new Size(1272, 670);
            _tabSessions.TabIndex = 0;
            _tabSessions.Text = "Sessions";
            // 
            // _sessionsSplit
            // 
            _sessionsSplit.BackColor = Color.FromArgb(64, 64, 64);
            _sessionsSplit.Dock = DockStyle.Fill;
            _sessionsSplit.FixedPanel = FixedPanel.Panel1;
            _sessionsSplit.Location = new Point(6, 6);
            _sessionsSplit.Name = "_sessionsSplit";
            // 
            // _sessionsSplit.Panel1
            // 
            _sessionsSplit.Panel1.BackColor = Color.FromArgb(37, 37, 37);
            _sessionsSplit.Panel1.Controls.Add(_listSessions);
            _sessionsSplit.Panel1.Controls.Add(_tblSessionSearch);
            _sessionsSplit.Panel1.Controls.Add(_tblSessionLeftActions);
            _sessionsSplit.Panel1.Padding = new Padding(2);
            // 
            // _sessionsSplit.Panel2
            // 
            _sessionsSplit.Panel2.BackColor = Color.FromArgb(37, 37, 37);
            _sessionsSplit.Panel2.Controls.Add(_sessionDetailSplit);
            _sessionsSplit.Size = new Size(1260, 658);
            _sessionsSplit.SplitterDistance = 380;
            _sessionsSplit.SplitterWidth = 5;
            _sessionsSplit.TabIndex = 0;
            // 
            // _listSessions
            // 
            _listSessions.BackColor = Color.FromArgb(37, 37, 37);
            _listSessions.BorderStyle = BorderStyle.FixedSingle;
            _listSessions.Columns.AddRange(new ColumnHeader[] { _colSessTitle, _colSessDate, _colSessMsgs, _colSessId });
            _listSessions.Dock = DockStyle.Fill;
            _listSessions.ForeColor = Color.FromArgb(230, 230, 230);
            _listSessions.FullRowSelect = true;
            _listSessions.Location = new Point(2, 34);
            _listSessions.MultiSelect = false;
            _listSessions.Name = "_listSessions";
            _listSessions.Size = new Size(376, 546);
            _listSessions.TabIndex = 1;
            _listSessions.UseCompatibleStateImageBehavior = false;
            _listSessions.View = View.Details;
            _listSessions.ColumnClick += ListSessions_ColumnClick;
            _listSessions.SelectedIndexChanged += ListSessions_SelectedIndexChanged;
            _listSessions.SizeChanged += ListSessions_SizeChanged;
            // 
            // _colSessTitle
            // 
            _colSessTitle.Text = "Title";
            _colSessTitle.Width = 180;
            // 
            // _colSessDate
            // 
            _colSessDate.Text = "Date";
            _colSessDate.Width = 96;
            // 
            // _colSessMsgs
            // 
            _colSessMsgs.Text = "Msgs";
            _colSessMsgs.TextAlign = HorizontalAlignment.Right;
            _colSessMsgs.Width = 46;
            // 
            // _colSessId
            // 
            _colSessId.Text = "#";
            _colSessId.TextAlign = HorizontalAlignment.Right;
            _colSessId.Width = 36;
            // 
            // _tblSessionSearch
            // 
            _tblSessionSearch.ColumnCount = 2;
            _tblSessionSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessionSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
            _tblSessionSearch.Controls.Add(_edSessionSearch, 0, 0);
            _tblSessionSearch.Controls.Add(_cbSessionFilter, 1, 0);
            _tblSessionSearch.Dock = DockStyle.Top;
            _tblSessionSearch.Location = new Point(2, 2);
            _tblSessionSearch.Name = "_tblSessionSearch";
            _tblSessionSearch.Padding = new Padding(0, 0, 0, 6);
            _tblSessionSearch.RowCount = 1;
            _tblSessionSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessionSearch.Size = new Size(376, 32);
            _tblSessionSearch.TabIndex = 0;
            // 
            // _edSessionSearch
            // 
            _edSessionSearch.BorderStyle = BorderStyle.FixedSingle;
            _edSessionSearch.Dock = DockStyle.Fill;
            _edSessionSearch.Location = new Point(0, 0);
            _edSessionSearch.Margin = new Padding(0, 0, 6, 0);
            _edSessionSearch.Name = "_edSessionSearch";
            _edSessionSearch.PlaceholderText = "Search sessions...";
            _edSessionSearch.Size = new Size(268, 23);
            _edSessionSearch.TabIndex = 0;
            _edSessionSearch.TextChanged += SessionFilter_Changed;
            // 
            // _cbSessionFilter
            // 
            _cbSessionFilter.BackColor = Color.FromArgb(64, 64, 64);
            _cbSessionFilter.Dock = DockStyle.Fill;
            _cbSessionFilter.DropDownHeight = 180;
            _cbSessionFilter.Font = new Font("Segoe UI", 9F);
            _cbSessionFilter.Items.AddRange(new object[] { "All", "Normal", "Roleplay", "Sticky" });
            _cbSessionFilter.Location = new Point(274, 0);
            _cbSessionFilter.Margin = new Padding(0);
            _cbSessionFilter.MaxDropDownItems = 10;
            _cbSessionFilter.Name = "_cbSessionFilter";
            _cbSessionFilter.Padding = new Padding(1);
            _cbSessionFilter.Size = new Size(102, 26);
            _cbSessionFilter.TabIndex = 1;
            _cbSessionFilter.SelectedIndexChanged += SessionFilter_Changed;
            // 
            // _tblSessionLeftActions
            // 
            _tblSessionLeftActions.ColumnCount = 1;
            _tblSessionLeftActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessionLeftActions.Controls.Add(_tblSessionSelectionRow, 0, 0);
            _tblSessionLeftActions.Controls.Add(_tblSessionMaintenanceRow, 0, 1);
            _tblSessionLeftActions.Dock = DockStyle.Bottom;
            _tblSessionLeftActions.Location = new Point(2, 580);
            _tblSessionLeftActions.Name = "_tblSessionLeftActions";
            _tblSessionLeftActions.Padding = new Padding(0, 6, 0, 0);
            _tblSessionLeftActions.RowCount = 2;
            _tblSessionLeftActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _tblSessionLeftActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _tblSessionLeftActions.Size = new Size(376, 76);
            _tblSessionLeftActions.TabIndex = 2;
            // 
            // _tblSessionSelectionRow
            // 
            _tblSessionSelectionRow.ColumnCount = 3;
            _tblSessionSelectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            _tblSessionSelectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            _tblSessionSelectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            _tblSessionSelectionRow.Controls.Add(_btSetActive, 0, 0);
            _tblSessionSelectionRow.Controls.Add(_btInsertSession, 1, 0);
            _tblSessionSelectionRow.Controls.Add(_btDeleteSession, 2, 0);
            _tblSessionSelectionRow.Dock = DockStyle.Fill;
            _tblSessionSelectionRow.Location = new Point(0, 6);
            _tblSessionSelectionRow.Margin = new Padding(0, 0, 0, 4);
            _tblSessionSelectionRow.Name = "_tblSessionSelectionRow";
            _tblSessionSelectionRow.RowCount = 1;
            _tblSessionSelectionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessionSelectionRow.Size = new Size(376, 31);
            _tblSessionSelectionRow.TabIndex = 0;
            // 
            // _btSetActive
            // 
            _btSetActive.Dock = DockStyle.Fill;
            _btSetActive.FlatStyle = FlatStyle.Flat;
            _btSetActive.Location = new Point(0, 0);
            _btSetActive.Margin = new Padding(0, 0, 4, 0);
            _btSetActive.Name = "_btSetActive";
            _btSetActive.Size = new Size(127, 31);
            _btSetActive.TabIndex = 0;
            _btSetActive.Text = "Set Active";
            _btSetActive.Click += BtSetActive_Click;
            // 
            // _btInsertSession
            // 
            _btInsertSession.Dock = DockStyle.Fill;
            _btInsertSession.FlatStyle = FlatStyle.Flat;
            _btInsertSession.Location = new Point(131, 0);
            _btInsertSession.Margin = new Padding(0, 0, 4, 0);
            _btInsertSession.Name = "_btInsertSession";
            _btInsertSession.Size = new Size(127, 31);
            _btInsertSession.TabIndex = 1;
            _btInsertSession.Text = "New Below";
            _btInsertSession.Click += BtInsertSession_Click;
            // 
            // _btDeleteSession
            // 
            _btDeleteSession.Dock = DockStyle.Fill;
            _btDeleteSession.FlatStyle = FlatStyle.Flat;
            _btDeleteSession.Location = new Point(262, 0);
            _btDeleteSession.Margin = new Padding(0);
            _btDeleteSession.Name = "_btDeleteSession";
            _btDeleteSession.Size = new Size(114, 31);
            _btDeleteSession.TabIndex = 2;
            _btDeleteSession.Text = "Delete";
            _btDeleteSession.Click += BtDeleteSession_Click;
            // 
            // _tblSessionMaintenanceRow
            // 
            _tblSessionMaintenanceRow.ColumnCount = 2;
            _tblSessionMaintenanceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _tblSessionMaintenanceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _tblSessionMaintenanceRow.Controls.Add(_btEmbedAll, 0, 0);
            _tblSessionMaintenanceRow.Controls.Add(_btDeleteAll, 1, 0);
            _tblSessionMaintenanceRow.Dock = DockStyle.Fill;
            _tblSessionMaintenanceRow.Location = new Point(0, 41);
            _tblSessionMaintenanceRow.Margin = new Padding(0);
            _tblSessionMaintenanceRow.Name = "_tblSessionMaintenanceRow";
            _tblSessionMaintenanceRow.RowCount = 1;
            _tblSessionMaintenanceRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessionMaintenanceRow.Size = new Size(376, 35);
            _tblSessionMaintenanceRow.TabIndex = 1;
            // 
            // _btEmbedAll
            // 
            _btEmbedAll.Dock = DockStyle.Fill;
            _btEmbedAll.FlatStyle = FlatStyle.Flat;
            _btEmbedAll.Location = new Point(0, 0);
            _btEmbedAll.Margin = new Padding(0, 0, 4, 0);
            _btEmbedAll.Name = "_btEmbedAll";
            _btEmbedAll.Size = new Size(184, 35);
            _btEmbedAll.TabIndex = 0;
            _btEmbedAll.Text = "Embed All";
            _btEmbedAll.Click += btEmbedAll_Click;
            // 
            // _btDeleteAll
            // 
            _btDeleteAll.BackColor = Color.FromArgb(160, 64, 64);
            _btDeleteAll.Dock = DockStyle.Fill;
            _btDeleteAll.FlatStyle = FlatStyle.Flat;
            _btDeleteAll.Font = new Font("Segoe UI Semibold", 9F);
            _btDeleteAll.ForeColor = Color.White;
            _btDeleteAll.Location = new Point(188, 0);
            _btDeleteAll.Margin = new Padding(0);
            _btDeleteAll.Name = "_btDeleteAll";
            _btDeleteAll.Size = new Size(188, 35);
            _btDeleteAll.TabIndex = 1;
            _btDeleteAll.Tag = "no-theme";
            _btDeleteAll.Text = "Delete All History";
            _btDeleteAll.UseVisualStyleBackColor = false;
            _btDeleteAll.Click += bt_deleteAllHistory_Click;
            // 
            // _sessionDetailSplit
            // 
            _sessionDetailSplit.BackColor = Color.FromArgb(64, 64, 64);
            _sessionDetailSplit.Dock = DockStyle.Fill;
            _sessionDetailSplit.Location = new Point(0, 0);
            _sessionDetailSplit.Name = "_sessionDetailSplit";
            _sessionDetailSplit.Orientation = Orientation.Horizontal;
            // 
            // _sessionDetailSplit.Panel1
            // 
            _sessionDetailSplit.Panel1.BackColor = Color.FromArgb(37, 37, 37);
            _sessionDetailSplit.Panel1.Controls.Add(_sessionDetailTabs);
            // 
            // _sessionDetailSplit.Panel2
            // 
            _sessionDetailSplit.Panel2.BackColor = Color.FromArgb(37, 37, 37);
            _sessionDetailSplit.Panel2.Controls.Add(_webSessionContent);
            _sessionDetailSplit.Panel2.Controls.Add(_transcriptHeader);
            _sessionDetailSplit.Size = new Size(875, 658);
            _sessionDetailSplit.SplitterDistance = 285;
            _sessionDetailSplit.SplitterWidth = 5;
            _sessionDetailSplit.TabIndex = 0;
            // 
            // _sessionDetailTabs
            // 
            _sessionDetailTabs.Appearance = TabAppearance.Buttons;
            _sessionDetailTabs.Controls.Add(_tabSessOverview);
            _sessionDetailTabs.Controls.Add(_tabSessMetadata);
            _sessionDetailTabs.Controls.Add(_tabSessActivation);
            _sessionDetailTabs.Dock = DockStyle.Fill;
            _sessionDetailTabs.Font = new Font("Segoe UI", 9F);
            _sessionDetailTabs.ItemSize = new Size(0, 36);
            _sessionDetailTabs.Location = new Point(0, 0);
            _sessionDetailTabs.Name = "_sessionDetailTabs";
            _sessionDetailTabs.SelectedIndex = 0;
            _sessionDetailTabs.Size = new Size(875, 285);
            _sessionDetailTabs.TabIndex = 0;
            // 
            // _tabSessOverview
            // 
            _tabSessOverview.BackColor = Color.FromArgb(37, 37, 37);
            _tabSessOverview.Controls.Add(_tblSessOverview);
            _tabSessOverview.Font = new Font("Segoe UI", 9F);
            _tabSessOverview.ForeColor = Color.FromArgb(230, 230, 230);
            _tabSessOverview.Location = new Point(4, 40);
            _tabSessOverview.Name = "_tabSessOverview";
            _tabSessOverview.Padding = new Padding(8, 6, 8, 6);
            _tabSessOverview.Size = new Size(867, 241);
            _tabSessOverview.TabIndex = 0;
            _tabSessOverview.Text = "Overview";
            // 
            // _tblSessOverview
            // 
            _tblSessOverview.ColumnCount = 1;
            _tblSessOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessOverview.Controls.Add(_tblSessTitleHeader, 0, 0);
            _tblSessOverview.Controls.Add(_edSessionTitle, 0, 1);
            _tblSessOverview.Controls.Add(_tblSessSumHeader, 0, 2);
            _tblSessOverview.Controls.Add(_edSessionSummary, 0, 3);
            _tblSessOverview.Controls.Add(_tblSessActions, 0, 4);
            _tblSessOverview.Dock = DockStyle.Fill;
            _tblSessOverview.Location = new Point(8, 6);
            _tblSessOverview.Name = "_tblSessOverview";
            _tblSessOverview.RowCount = 5;
            _tblSessOverview.RowStyles.Add(new RowStyle());
            _tblSessOverview.RowStyles.Add(new RowStyle());
            _tblSessOverview.RowStyles.Add(new RowStyle());
            _tblSessOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessOverview.RowStyles.Add(new RowStyle());
            _tblSessOverview.Size = new Size(851, 229);
            _tblSessOverview.TabIndex = 0;
            // 
            // _tblSessTitleHeader
            // 
            _tblSessTitleHeader.AutoSize = true;
            _tblSessTitleHeader.ColumnCount = 3;
            _tblSessTitleHeader.ColumnStyles.Add(new ColumnStyle());
            _tblSessTitleHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessTitleHeader.ColumnStyles.Add(new ColumnStyle());
            _tblSessTitleHeader.Controls.Add(_lblSessTitleCaption, 0, 0);
            _tblSessTitleHeader.Controls.Add(_lblSessionMeta, 1, 0);
            _tblSessTitleHeader.Controls.Add(_ckIsRoleplay, 2, 0);
            _tblSessTitleHeader.Dock = DockStyle.Fill;
            _tblSessTitleHeader.Location = new Point(0, 0);
            _tblSessTitleHeader.Margin = new Padding(0, 0, 0, 2);
            _tblSessTitleHeader.Name = "_tblSessTitleHeader";
            _tblSessTitleHeader.RowCount = 1;
            _tblSessTitleHeader.RowStyles.Add(new RowStyle());
            _tblSessTitleHeader.Size = new Size(851, 24);
            _tblSessTitleHeader.TabIndex = 0;
            // 
            // _lblSessTitleCaption
            // 
            _lblSessTitleCaption.Anchor = AnchorStyles.Left;
            _lblSessTitleCaption.AutoSize = true;
            _lblSessTitleCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSessTitleCaption.Location = new Point(3, 4);
            _lblSessTitleCaption.Name = "_lblSessTitleCaption";
            _lblSessTitleCaption.Size = new Size(32, 15);
            _lblSessTitleCaption.TabIndex = 0;
            _lblSessTitleCaption.Text = "Title";
            // 
            // _lblSessionMeta
            // 
            _lblSessionMeta.Anchor = AnchorStyles.Left;
            _lblSessionMeta.AutoSize = true;
            _lblSessionMeta.ForeColor = Color.FromArgb(159, 159, 159);
            _lblSessionMeta.Location = new Point(50, 4);
            _lblSessionMeta.Margin = new Padding(12, 0, 8, 0);
            _lblSessionMeta.Name = "_lblSessionMeta";
            _lblSessionMeta.Size = new Size(0, 15);
            _lblSessionMeta.TabIndex = 1;
            _lblSessionMeta.Tag = "no-theme";
            // 
            // _ckIsRoleplay
            // 
            _ckIsRoleplay.Anchor = AnchorStyles.Right;
            _ckIsRoleplay.Font = new Font("Segoe UI", 9F);
            _ckIsRoleplay.Location = new Point(719, 0);
            _ckIsRoleplay.Margin = new Padding(0);
            _ckIsRoleplay.Name = "_ckIsRoleplay";
            _ckIsRoleplay.Size = new Size(132, 24);
            _ckIsRoleplay.TabIndex = 2;
            _ckIsRoleplay.Text = "Roleplay Only";
            _ckIsRoleplay.UseVisualStyleBackColor = true;
            _ckIsRoleplay.CheckedChanged += UpdateSessionActivationOrFlags;
            // 
            // _edSessionTitle
            // 
            _edSessionTitle.BorderStyle = BorderStyle.FixedSingle;
            _edSessionTitle.Dock = DockStyle.Fill;
            _edSessionTitle.Location = new Point(0, 26);
            _edSessionTitle.Margin = new Padding(0, 0, 0, 6);
            _edSessionTitle.Name = "_edSessionTitle";
            _edSessionTitle.PlaceholderText = "No session selected";
            _edSessionTitle.Size = new Size(851, 23);
            _edSessionTitle.TabIndex = 1;
            _edSessionTitle.TextChanged += EdSessionTitle_TextChanged;
            // 
            // _tblSessSumHeader
            // 
            _tblSessSumHeader.AutoSize = true;
            _tblSessSumHeader.ColumnCount = 2;
            _tblSessSumHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessSumHeader.ColumnStyles.Add(new ColumnStyle());
            _tblSessSumHeader.Controls.Add(_lblSessSumCaption, 0, 0);
            _tblSessSumHeader.Controls.Add(_lblSessionTokens, 1, 0);
            _tblSessSumHeader.Dock = DockStyle.Fill;
            _tblSessSumHeader.Location = new Point(0, 55);
            _tblSessSumHeader.Margin = new Padding(0, 0, 0, 2);
            _tblSessSumHeader.Name = "_tblSessSumHeader";
            _tblSessSumHeader.RowCount = 1;
            _tblSessSumHeader.RowStyles.Add(new RowStyle());
            _tblSessSumHeader.Size = new Size(851, 15);
            _tblSessSumHeader.TabIndex = 2;
            // 
            // _lblSessSumCaption
            // 
            _lblSessSumCaption.Anchor = AnchorStyles.Left;
            _lblSessSumCaption.AutoSize = true;
            _lblSessSumCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSessSumCaption.Location = new Point(3, 0);
            _lblSessSumCaption.Name = "_lblSessSumCaption";
            _lblSessSumCaption.Size = new Size(60, 15);
            _lblSessSumCaption.TabIndex = 0;
            _lblSessSumCaption.Text = "Summary";
            // 
            // _lblSessionTokens
            // 
            _lblSessionTokens.Anchor = AnchorStyles.Right;
            _lblSessionTokens.AutoSize = true;
            _lblSessionTokens.ForeColor = Color.FromArgb(159, 159, 159);
            _lblSessionTokens.Location = new Point(849, 0);
            _lblSessionTokens.Name = "_lblSessionTokens";
            _lblSessionTokens.Size = new Size(0, 15);
            _lblSessionTokens.TabIndex = 1;
            _lblSessionTokens.Tag = "no-theme";
            // 
            // _edSessionSummary
            // 
            _edSessionSummary.AcceptsReturn = true;
            _edSessionSummary.BorderStyle = BorderStyle.FixedSingle;
            _edSessionSummary.Dock = DockStyle.Fill;
            _edSessionSummary.Location = new Point(0, 72);
            _edSessionSummary.Margin = new Padding(0, 0, 0, 6);
            _edSessionSummary.Multiline = true;
            _edSessionSummary.Name = "_edSessionSummary";
            _edSessionSummary.PlaceholderText = "Select a session from the left panel to view or edit its summary.";
            _edSessionSummary.ScrollBars = ScrollBars.Vertical;
            _edSessionSummary.Size = new Size(851, 119);
            _edSessionSummary.TabIndex = 3;
            _edSessionSummary.TextChanged += EdSessionSummary_TextChanged;
            // 
            // _tblSessActions
            // 
            _tblSessActions.ColumnCount = 2;
            _tblSessActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessActions.ColumnStyles.Add(new ColumnStyle());
            _tblSessActions.Controls.Add(_flowSessLeftActions, 0, 0);
            _tblSessActions.Controls.Add(_btRegenerateSession, 1, 0);
            _tblSessActions.Dock = DockStyle.Fill;
            _tblSessActions.Location = new Point(0, 197);
            _tblSessActions.Margin = new Padding(0);
            _tblSessActions.Name = "_tblSessActions";
            _tblSessActions.RowCount = 1;
            _tblSessActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessActions.Size = new Size(851, 32);
            _tblSessActions.TabIndex = 4;
            // 
            // _flowSessLeftActions
            // 
            _flowSessLeftActions.Controls.Add(_btSaveSession);
            _flowSessLeftActions.Controls.Add(_btUpdateEmbeds);
            _flowSessLeftActions.Controls.Add(_btMoodCheck);
            _flowSessLeftActions.Controls.Add(_btRecheckRp);
            _flowSessLeftActions.Controls.Add(_btMoveToTop);
            _flowSessLeftActions.Dock = DockStyle.Fill;
            _flowSessLeftActions.Location = new Point(0, 0);
            _flowSessLeftActions.Margin = new Padding(0);
            _flowSessLeftActions.Name = "_flowSessLeftActions";
            _flowSessLeftActions.Size = new Size(699, 32);
            _flowSessLeftActions.TabIndex = 0;
            _flowSessLeftActions.WrapContents = false;
            // 
            // _btSaveSession
            // 
            _btSaveSession.FlatStyle = FlatStyle.Flat;
            _btSaveSession.Location = new Point(0, 2);
            _btSaveSession.Margin = new Padding(0, 2, 6, 0);
            _btSaveSession.Name = "_btSaveSession";
            _btSaveSession.Size = new Size(72, 28);
            _btSaveSession.TabIndex = 0;
            _btSaveSession.Text = "Save";
            _btSaveSession.Click += BtSaveNow_Click;
            // 
            // _btUpdateEmbeds
            // 
            _btUpdateEmbeds.FlatStyle = FlatStyle.Flat;
            _btUpdateEmbeds.Location = new Point(78, 2);
            _btUpdateEmbeds.Margin = new Padding(0, 2, 6, 0);
            _btUpdateEmbeds.Name = "_btUpdateEmbeds";
            _btUpdateEmbeds.Size = new Size(112, 28);
            _btUpdateEmbeds.TabIndex = 1;
            _btUpdateEmbeds.Text = "Update Embeds";
            _btUpdateEmbeds.Click += bt_historyupdate_Click;
            // 
            // _btMoodCheck
            // 
            _btMoodCheck.FlatStyle = FlatStyle.Flat;
            _btMoodCheck.Location = new Point(196, 2);
            _btMoodCheck.Margin = new Padding(0, 2, 6, 0);
            _btMoodCheck.Name = "_btMoodCheck";
            _btMoodCheck.Size = new Size(96, 28);
            _btMoodCheck.TabIndex = 2;
            _btMoodCheck.Text = "Mood Check";
            _btMoodCheck.Click += btMoodCheck_Click;
            // 
            // _btRecheckRp
            // 
            _btRecheckRp.FlatStyle = FlatStyle.Flat;
            _btRecheckRp.Location = new Point(298, 2);
            _btRecheckRp.Margin = new Padding(0, 2, 6, 0);
            _btRecheckRp.Name = "_btRecheckRp";
            _btRecheckRp.Size = new Size(92, 28);
            _btRecheckRp.TabIndex = 3;
            _btRecheckRp.Text = "Recheck RP";
            _btRecheckRp.Click += BtRecheckRp_Click;
            // 
            // _btMoveToTop
            // 
            _btMoveToTop.FlatStyle = FlatStyle.Flat;
            _btMoveToTop.Location = new Point(396, 2);
            _btMoveToTop.Margin = new Padding(0, 2, 6, 0);
            _btMoveToTop.Name = "_btMoveToTop";
            _btMoveToTop.Size = new Size(96, 28);
            _btMoveToTop.TabIndex = 4;
            _btMoveToTop.Text = "Move to Top";
            _btMoveToTop.Click += btMoveToTop_Click;
            // 
            // _btRegenerateSession
            // 
            _btRegenerateSession.BackColor = Color.FromArgb(54, 160, 54);
            _btRegenerateSession.FlatStyle = FlatStyle.Flat;
            _btRegenerateSession.Font = new Font("Segoe UI Semibold", 9F);
            _btRegenerateSession.ForeColor = Color.White;
            _btRegenerateSession.Location = new Point(705, 2);
            _btRegenerateSession.Margin = new Padding(6, 2, 0, 0);
            _btRegenerateSession.Name = "_btRegenerateSession";
            _btRegenerateSession.Size = new Size(146, 28);
            _btRegenerateSession.TabIndex = 1;
            _btRegenerateSession.Tag = "no-theme";
            _btRegenerateSession.Text = "Regenerate Entry";
            _btRegenerateSession.UseVisualStyleBackColor = false;
            _btRegenerateSession.Click += bt_sessionrefresh_Click;
            // 
            // _tabSessMetadata
            // 
            _tabSessMetadata.BackColor = Color.FromArgb(37, 37, 37);
            _tabSessMetadata.Controls.Add(_tblSessMetadata);
            _tabSessMetadata.Font = new Font("Segoe UI", 9F);
            _tabSessMetadata.ForeColor = Color.FromArgb(230, 230, 230);
            _tabSessMetadata.Location = new Point(4, 40);
            _tabSessMetadata.Name = "_tabSessMetadata";
            _tabSessMetadata.Padding = new Padding(10, 8, 10, 8);
            _tabSessMetadata.Size = new Size(867, 241);
            _tabSessMetadata.TabIndex = 1;
            _tabSessMetadata.Text = "Metadata";
            // 
            // _tblSessMetadata
            // 
            _tblSessMetadata.ColumnCount = 2;
            _tblSessMetadata.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            _tblSessMetadata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSessMetadata.Controls.Add(_lblMetaRelCaption, 0, 0);
            _tblSessMetadata.Controls.Add(_numRelevance, 1, 0);
            _tblSessMetadata.Controls.Add(_lblMetaKwCaption, 0, 1);
            _tblSessMetadata.Controls.Add(_edMetaKeywords, 1, 1);
            _tblSessMetadata.Controls.Add(_lblMetaScenCaption, 0, 2);
            _tblSessMetadata.Controls.Add(_edScenario, 1, 2);
            _tblSessMetadata.Controls.Add(_lblMetaGoalsCaption, 0, 3);
            _tblSessMetadata.Controls.Add(_edFutureGoals, 1, 3);
            _tblSessMetadata.Dock = DockStyle.Fill;
            _tblSessMetadata.Location = new Point(10, 8);
            _tblSessMetadata.Name = "_tblSessMetadata";
            _tblSessMetadata.RowCount = 4;
            _tblSessMetadata.RowStyles.Add(new RowStyle());
            _tblSessMetadata.RowStyles.Add(new RowStyle());
            _tblSessMetadata.RowStyles.Add(new RowStyle());
            _tblSessMetadata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessMetadata.Size = new Size(847, 225);
            _tblSessMetadata.TabIndex = 0;
            // 
            // _lblMetaRelCaption
            // 
            _lblMetaRelCaption.Anchor = AnchorStyles.Left;
            _lblMetaRelCaption.AutoSize = true;
            _lblMetaRelCaption.Location = new Point(0, 6);
            _lblMetaRelCaption.Margin = new Padding(0, 4, 8, 6);
            _lblMetaRelCaption.Name = "_lblMetaRelCaption";
            _lblMetaRelCaption.Size = new Size(88, 15);
            _lblMetaRelCaption.TabIndex = 0;
            _lblMetaRelCaption.Text = "Relevance (1-5)";
            // 
            // _numRelevance
            // 
            _numRelevance.BackColor = Color.FromArgb(64, 64, 64);
            _numRelevance.Font = new Font("Segoe UI", 9F);
            _numRelevance.Location = new Point(140, 0);
            _numRelevance.Margin = new Padding(0, 0, 0, 6);
            _numRelevance.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            _numRelevance.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _numRelevance.Name = "_numRelevance";
            _numRelevance.Padding = new Padding(1);
            _numRelevance.Size = new Size(90, 24);
            _numRelevance.TabIndex = 1;
            _numRelevance.Value = new decimal(new int[] { 1, 0, 0, 0 });
            _numRelevance.ValueChanged += UpdateSessionMetadataFields;
            // 
            // _lblMetaKwCaption
            // 
            _lblMetaKwCaption.Anchor = AnchorStyles.Left;
            _lblMetaKwCaption.AutoSize = true;
            _lblMetaKwCaption.Location = new Point(0, 36);
            _lblMetaKwCaption.Margin = new Padding(0, 4, 8, 6);
            _lblMetaKwCaption.Name = "_lblMetaKwCaption";
            _lblMetaKwCaption.Size = new Size(109, 15);
            _lblMetaKwCaption.TabIndex = 2;
            _lblMetaKwCaption.Text = "Extracted Keywords";
            // 
            // _edMetaKeywords
            // 
            _edMetaKeywords.BorderStyle = BorderStyle.FixedSingle;
            _edMetaKeywords.Dock = DockStyle.Fill;
            _edMetaKeywords.Location = new Point(140, 30);
            _edMetaKeywords.Margin = new Padding(0, 0, 0, 6);
            _edMetaKeywords.Name = "_edMetaKeywords";
            _edMetaKeywords.PlaceholderText = "keyword1, keyword2, ...";
            _edMetaKeywords.Size = new Size(707, 23);
            _edMetaKeywords.TabIndex = 3;
            _edMetaKeywords.TextChanged += UpdateSessionMetadataFields;
            // 
            // _lblMetaScenCaption
            // 
            _lblMetaScenCaption.Anchor = AnchorStyles.Left;
            _lblMetaScenCaption.AutoSize = true;
            _lblMetaScenCaption.Location = new Point(0, 65);
            _lblMetaScenCaption.Margin = new Padding(0, 4, 8, 6);
            _lblMetaScenCaption.Name = "_lblMetaScenCaption";
            _lblMetaScenCaption.Size = new Size(52, 15);
            _lblMetaScenCaption.TabIndex = 4;
            _lblMetaScenCaption.Text = "Scenario";
            // 
            // _edScenario
            // 
            _edScenario.BorderStyle = BorderStyle.FixedSingle;
            _edScenario.Dock = DockStyle.Fill;
            _edScenario.Location = new Point(140, 59);
            _edScenario.Margin = new Padding(0, 0, 0, 6);
            _edScenario.Name = "_edScenario";
            _edScenario.PlaceholderText = "Optional session scenario override";
            _edScenario.Size = new Size(707, 23);
            _edScenario.TabIndex = 5;
            _edScenario.TextChanged += UpdateSessionMetadataFields;
            // 
            // _lblMetaGoalsCaption
            // 
            _lblMetaGoalsCaption.AutoSize = true;
            _lblMetaGoalsCaption.Location = new Point(0, 92);
            _lblMetaGoalsCaption.Margin = new Padding(0, 4, 8, 0);
            _lblMetaGoalsCaption.Name = "_lblMetaGoalsCaption";
            _lblMetaGoalsCaption.Size = new Size(77, 30);
            _lblMetaGoalsCaption.TabIndex = 6;
            _lblMetaGoalsCaption.Text = "Future Goals\r\n(one per line)";
            // 
            // _edFutureGoals
            // 
            _edFutureGoals.AcceptsReturn = true;
            _edFutureGoals.BorderStyle = BorderStyle.FixedSingle;
            _edFutureGoals.Dock = DockStyle.Fill;
            _edFutureGoals.Location = new Point(140, 88);
            _edFutureGoals.Margin = new Padding(0);
            _edFutureGoals.Multiline = true;
            _edFutureGoals.Name = "_edFutureGoals";
            _edFutureGoals.PlaceholderText = "Short-term plans and goals extracted from this session";
            _edFutureGoals.ScrollBars = ScrollBars.Vertical;
            _edFutureGoals.Size = new Size(707, 137);
            _edFutureGoals.TabIndex = 7;
            _edFutureGoals.TextChanged += UpdateSessionMetadataFields;
            // 
            // _tabSessActivation
            // 
            _tabSessActivation.BackColor = Color.FromArgb(37, 37, 37);
            _tabSessActivation.Controls.Add(_tblSessActivation);
            _tabSessActivation.Font = new Font("Segoe UI", 9F);
            _tabSessActivation.ForeColor = Color.FromArgb(230, 230, 230);
            _tabSessActivation.Location = new Point(4, 40);
            _tabSessActivation.Name = "_tabSessActivation";
            _tabSessActivation.Padding = new Padding(10, 8, 10, 8);
            _tabSessActivation.Size = new Size(867, 241);
            _tabSessActivation.TabIndex = 2;
            _tabSessActivation.Text = "Activation";
            // 
            // _tblSessActivation
            // 
            _tblSessActivation.ColumnCount = 3;
            _tblSessActivation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            _tblSessActivation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            _tblSessActivation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            _tblSessActivation.Controls.Add(_flowActivationChecks, 0, 0);
            _tblSessActivation.Controls.Add(_lblKw1Caption, 0, 1);
            _tblSessActivation.Controls.Add(_lblKwLinkCaption, 1, 1);
            _tblSessActivation.Controls.Add(_lblKw2Caption, 2, 1);
            _tblSessActivation.Controls.Add(_edKw1, 0, 2);
            _tblSessActivation.Controls.Add(_cbKwLink, 1, 2);
            _tblSessActivation.Controls.Add(_edKw2, 2, 2);
            _tblSessActivation.Controls.Add(_lblActivationHint, 0, 3);
            _tblSessActivation.Dock = DockStyle.Fill;
            _tblSessActivation.Location = new Point(10, 8);
            _tblSessActivation.Name = "_tblSessActivation";
            _tblSessActivation.RowCount = 4;
            _tblSessActivation.RowStyles.Add(new RowStyle());
            _tblSessActivation.RowStyles.Add(new RowStyle());
            _tblSessActivation.RowStyles.Add(new RowStyle());
            _tblSessActivation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSessActivation.Size = new Size(847, 225);
            _tblSessActivation.TabIndex = 0;
            // 
            // _flowActivationChecks
            // 
            _flowActivationChecks.AutoSize = true;
            _tblSessActivation.SetColumnSpan(_flowActivationChecks, 3);
            _flowActivationChecks.Controls.Add(_ckKwEnabled);
            _flowActivationChecks.Controls.Add(_ckSticky);
            _flowActivationChecks.Controls.Add(_ckCaseSensitive);
            _flowActivationChecks.Dock = DockStyle.Fill;
            _flowActivationChecks.Location = new Point(0, 0);
            _flowActivationChecks.Margin = new Padding(0, 0, 0, 10);
            _flowActivationChecks.Name = "_flowActivationChecks";
            _flowActivationChecks.Size = new Size(847, 28);
            _flowActivationChecks.TabIndex = 0;
            // 
            // _ckKwEnabled
            // 
            _ckKwEnabled.Font = new Font("Segoe UI", 9F);
            _ckKwEnabled.Location = new Point(0, 0);
            _ckKwEnabled.Margin = new Padding(0, 0, 18, 4);
            _ckKwEnabled.Name = "_ckKwEnabled";
            _ckKwEnabled.Size = new Size(195, 24);
            _ckKwEnabled.TabIndex = 0;
            _ckKwEnabled.Text = "Enable Keyword Trigger";
            _ckKwEnabled.UseVisualStyleBackColor = true;
            _ckKwEnabled.CheckedChanged += UpdateSessionActivationOrFlags;
            // 
            // _ckSticky
            // 
            _ckSticky.Font = new Font("Segoe UI", 9F);
            _ckSticky.Location = new Point(213, 0);
            _ckSticky.Margin = new Padding(0, 0, 18, 4);
            _ckSticky.Name = "_ckSticky";
            _ckSticky.Size = new Size(210, 24);
            _ckSticky.TabIndex = 1;
            _ckSticky.Text = "Always Activated (Sticky)";
            _ckSticky.UseVisualStyleBackColor = true;
            _ckSticky.CheckedChanged += UpdateSessionActivationOrFlags;
            // 
            // _ckCaseSensitive
            // 
            _ckCaseSensitive.Font = new Font("Segoe UI", 9F);
            _ckCaseSensitive.Location = new Point(441, 0);
            _ckCaseSensitive.Margin = new Padding(0, 0, 0, 4);
            _ckCaseSensitive.Name = "_ckCaseSensitive";
            _ckCaseSensitive.Size = new Size(135, 24);
            _ckCaseSensitive.TabIndex = 2;
            _ckCaseSensitive.Text = "Case Sensitive";
            _ckCaseSensitive.UseVisualStyleBackColor = true;
            _ckCaseSensitive.CheckedChanged += UpdateSessionActivationOrFlags;
            // 
            // _lblKw1Caption
            // 
            _lblKw1Caption.AutoSize = true;
            _lblKw1Caption.Location = new Point(0, 38);
            _lblKw1Caption.Margin = new Padding(0, 0, 8, 3);
            _lblKw1Caption.Name = "_lblKw1Caption";
            _lblKw1Caption.Size = new Size(67, 15);
            _lblKw1Caption.TabIndex = 1;
            _lblKw1Caption.Text = "Keywords 1";
            // 
            // _lblKwLinkCaption
            // 
            _lblKwLinkCaption.AutoSize = true;
            _lblKwLinkCaption.Location = new Point(286, 38);
            _lblKwLinkCaption.Margin = new Padding(0, 0, 8, 3);
            _lblKwLinkCaption.Name = "_lblKwLinkCaption";
            _lblKwLinkCaption.Size = new Size(78, 15);
            _lblKwLinkCaption.TabIndex = 2;
            _lblKwLinkCaption.Text = "Keyword Link";
            // 
            // _lblKw2Caption
            // 
            _lblKw2Caption.AutoSize = true;
            _lblKw2Caption.Location = new Point(416, 38);
            _lblKw2Caption.Margin = new Padding(0, 0, 0, 3);
            _lblKw2Caption.Name = "_lblKw2Caption";
            _lblKw2Caption.Size = new Size(67, 15);
            _lblKw2Caption.TabIndex = 3;
            _lblKw2Caption.Text = "Keywords 2";
            // 
            // _edKw1
            // 
            _edKw1.BorderStyle = BorderStyle.FixedSingle;
            _edKw1.Dock = DockStyle.Fill;
            _edKw1.Location = new Point(0, 56);
            _edKw1.Margin = new Padding(0, 0, 8, 8);
            _edKw1.Name = "_edKw1";
            _edKw1.PlaceholderText = "comma, separated, words";
            _edKw1.Size = new Size(278, 23);
            _edKw1.TabIndex = 4;
            _edKw1.TextChanged += UpdateSessionActivationOrFlags;
            // 
            // _cbKwLink
            // 
            _cbKwLink.BackColor = Color.FromArgb(64, 64, 64);
            _cbKwLink.Dock = DockStyle.Fill;
            _cbKwLink.DropDownHeight = 180;
            _cbKwLink.Font = new Font("Segoe UI", 9F);
            _cbKwLink.Items.AddRange(new object[] { "And", "Or", "Not" });
            _cbKwLink.Location = new Point(286, 56);
            _cbKwLink.Margin = new Padding(0, 0, 8, 8);
            _cbKwLink.MaxDropDownItems = 10;
            _cbKwLink.Name = "_cbKwLink";
            _cbKwLink.Padding = new Padding(1);
            _cbKwLink.Size = new Size(122, 23);
            _cbKwLink.TabIndex = 5;
            _cbKwLink.SelectedIndexChanged += UpdateSessionActivationOrFlags;
            // 
            // _edKw2
            // 
            _edKw2.BorderStyle = BorderStyle.FixedSingle;
            _edKw2.Dock = DockStyle.Fill;
            _edKw2.Location = new Point(416, 56);
            _edKw2.Margin = new Padding(0, 0, 0, 8);
            _edKw2.Name = "_edKw2";
            _edKw2.PlaceholderText = "optional second group";
            _edKw2.Size = new Size(431, 23);
            _edKw2.TabIndex = 6;
            _edKw2.TextChanged += UpdateSessionActivationOrFlags;
            // 
            // _lblActivationHint
            // 
            _lblActivationHint.AutoSize = true;
            _tblSessActivation.SetColumnSpan(_lblActivationHint, 3);
            _lblActivationHint.Dock = DockStyle.Top;
            _lblActivationHint.ForeColor = Color.FromArgb(159, 159, 159);
            _lblActivationHint.Location = new Point(0, 93);
            _lblActivationHint.Margin = new Padding(0, 6, 0, 0);
            _lblActivationHint.Name = "_lblActivationHint";
            _lblActivationHint.Size = new Size(847, 15);
            _lblActivationHint.TabIndex = 7;
            _lblActivationHint.Tag = "no-theme";
            _lblActivationHint.Text = "Use comma-separated keywords to trigger this session's summary when mentioned in chat. Sticky sessions are always included in context.";
            // 
            // _webSessionContent
            // 
            _webSessionContent.AllowExternalDrop = true;
            _webSessionContent.CreationProperties = null;
            _webSessionContent.DefaultBackgroundColor = Color.FromArgb(28, 28, 32);
            _webSessionContent.Dock = DockStyle.Fill;
            _webSessionContent.Location = new Point(0, 30);
            _webSessionContent.Name = "_webSessionContent";
            _webSessionContent.Size = new Size(875, 338);
            _webSessionContent.TabIndex = 1;
            _webSessionContent.ZoomFactor = 1D;
            // 
            // _transcriptHeader
            // 
            _transcriptHeader.Controls.Add(_tblTranscriptHeader);
            _transcriptHeader.Dock = DockStyle.Top;
            _transcriptHeader.Location = new Point(0, 0);
            _transcriptHeader.Name = "_transcriptHeader";
            _transcriptHeader.Padding = new Padding(8, 0, 8, 0);
            _transcriptHeader.Size = new Size(875, 30);
            _transcriptHeader.TabIndex = 0;
            // 
            // _tblTranscriptHeader
            // 
            _tblTranscriptHeader.ColumnCount = 2;
            _tblTranscriptHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblTranscriptHeader.ColumnStyles.Add(new ColumnStyle());
            _tblTranscriptHeader.Controls.Add(_lblTranscriptTitle, 0, 0);
            _tblTranscriptHeader.Controls.Add(_ckShowHidden, 1, 0);
            _tblTranscriptHeader.Dock = DockStyle.Fill;
            _tblTranscriptHeader.Location = new Point(8, 0);
            _tblTranscriptHeader.Name = "_tblTranscriptHeader";
            _tblTranscriptHeader.RowCount = 1;
            _tblTranscriptHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblTranscriptHeader.Size = new Size(859, 30);
            _tblTranscriptHeader.TabIndex = 0;
            // 
            // _lblTranscriptTitle
            // 
            _lblTranscriptTitle.Anchor = AnchorStyles.Left;
            _lblTranscriptTitle.AutoSize = true;
            _lblTranscriptTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblTranscriptTitle.Location = new Point(3, 7);
            _lblTranscriptTitle.Name = "_lblTranscriptTitle";
            _lblTranscriptTitle.Size = new Size(90, 15);
            _lblTranscriptTitle.TabIndex = 0;
            _lblTranscriptTitle.Text = "Chat Transcript";
            // 
            // _ckShowHidden
            // 
            _ckShowHidden.Anchor = AnchorStyles.Right;
            _ckShowHidden.Font = new Font("Segoe UI", 9F);
            _ckShowHidden.Location = new Point(679, 3);
            _ckShowHidden.Margin = new Padding(0);
            _ckShowHidden.Name = "_ckShowHidden";
            _ckShowHidden.Size = new Size(180, 24);
            _ckShowHidden.TabIndex = 1;
            _ckShowHidden.Text = "Show hidden messages";
            _ckShowHidden.UseVisualStyleBackColor = true;
            _ckShowHidden.CheckedChanged += CkShowHidden_CheckedChanged;
            // 
            // _tabPeriods
            // 
            _tabPeriods.BackColor = Color.FromArgb(37, 37, 37);
            _tabPeriods.Controls.Add(_periodsSplit);
            _tabPeriods.Controls.Add(_periodDisabledBanner);
            _tabPeriods.Font = new Font("Segoe UI", 9F);
            _tabPeriods.ForeColor = Color.FromArgb(230, 230, 230);
            _tabPeriods.Location = new Point(4, 40);
            _tabPeriods.Name = "_tabPeriods";
            _tabPeriods.Padding = new Padding(6);
            _tabPeriods.Size = new Size(1272, 670);
            _tabPeriods.TabIndex = 1;
            _tabPeriods.Text = "Period Summaries";
            // 
            // _periodsSplit
            // 
            _periodsSplit.BackColor = Color.FromArgb(64, 64, 64);
            _periodsSplit.Dock = DockStyle.Fill;
            _periodsSplit.FixedPanel = FixedPanel.Panel1;
            _periodsSplit.Location = new Point(6, 38);
            _periodsSplit.Name = "_periodsSplit";
            // 
            // _periodsSplit.Panel1
            // 
            _periodsSplit.Panel1.BackColor = Color.FromArgb(37, 37, 37);
            _periodsSplit.Panel1.Controls.Add(_listPeriods);
            _periodsSplit.Panel1.Controls.Add(_tblPeriodFilter);
            _periodsSplit.Panel1.Controls.Add(_tblPeriodBottom);
            _periodsSplit.Panel1.Padding = new Padding(2);
            // 
            // _periodsSplit.Panel2
            // 
            _periodsSplit.Panel2.BackColor = Color.FromArgb(37, 37, 37);
            _periodsSplit.Panel2.Controls.Add(_periodDetailSplit);
            _periodsSplit.Size = new Size(1260, 626);
            _periodsSplit.SplitterDistance = 380;
            _periodsSplit.SplitterWidth = 5;
            _periodsSplit.TabIndex = 1;
            // 
            // _listPeriods
            // 
            _listPeriods.BackColor = Color.FromArgb(37, 37, 37);
            _listPeriods.BorderStyle = BorderStyle.FixedSingle;
            _listPeriods.Columns.AddRange(new ColumnHeader[] { _colPeriodType, _colPeriodName, _colPeriodSources, _colPeriodStatus });
            _listPeriods.Dock = DockStyle.Fill;
            _listPeriods.ForeColor = Color.FromArgb(230, 230, 230);
            _listPeriods.FullRowSelect = true;
            _listPeriods.Location = new Point(2, 34);
            _listPeriods.MultiSelect = false;
            _listPeriods.Name = "_listPeriods";
            _listPeriods.Size = new Size(376, 528);
            _listPeriods.TabIndex = 1;
            _listPeriods.UseCompatibleStateImageBehavior = false;
            _listPeriods.View = View.Details;
            _listPeriods.ColumnClick += ListPeriods_ColumnClick;
            _listPeriods.SelectedIndexChanged += ListPeriods_SelectedIndexChanged;
            _listPeriods.SizeChanged += ListPeriods_SizeChanged;
            // 
            // _colPeriodType
            // 
            _colPeriodType.Text = "Tier";
            _colPeriodType.Width = 66;
            // 
            // _colPeriodName
            // 
            _colPeriodName.Text = "Period";
            _colPeriodName.Width = 180;
            // 
            // _colPeriodSources
            // 
            _colPeriodSources.Text = "Src";
            _colPeriodSources.TextAlign = HorizontalAlignment.Right;
            _colPeriodSources.Width = 42;
            // 
            // _colPeriodStatus
            // 
            _colPeriodStatus.Text = "Status";
            _colPeriodStatus.Width = 76;
            // 
            // _tblPeriodFilter
            // 
            _tblPeriodFilter.ColumnCount = 2;
            _tblPeriodFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
            _tblPeriodFilter.Controls.Add(_edPeriodSearch, 0, 0);
            _tblPeriodFilter.Controls.Add(_cbPeriodFilter, 1, 0);
            _tblPeriodFilter.Dock = DockStyle.Top;
            _tblPeriodFilter.Location = new Point(2, 2);
            _tblPeriodFilter.Name = "_tblPeriodFilter";
            _tblPeriodFilter.Padding = new Padding(0, 0, 0, 6);
            _tblPeriodFilter.RowCount = 1;
            _tblPeriodFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblPeriodFilter.Size = new Size(376, 32);
            _tblPeriodFilter.TabIndex = 0;
            // 
            // _edPeriodSearch
            // 
            _edPeriodSearch.BorderStyle = BorderStyle.FixedSingle;
            _edPeriodSearch.Dock = DockStyle.Fill;
            _edPeriodSearch.Location = new Point(0, 0);
            _edPeriodSearch.Margin = new Padding(0, 0, 6, 0);
            _edPeriodSearch.Name = "_edPeriodSearch";
            _edPeriodSearch.PlaceholderText = "Search period summaries...";
            _edPeriodSearch.Size = new Size(268, 23);
            _edPeriodSearch.TabIndex = 0;
            _edPeriodSearch.TextChanged += PeriodFilter_Changed;
            // 
            // _cbPeriodFilter
            // 
            _cbPeriodFilter.BackColor = Color.FromArgb(64, 64, 64);
            _cbPeriodFilter.Dock = DockStyle.Fill;
            _cbPeriodFilter.DropDownHeight = 180;
            _cbPeriodFilter.Font = new Font("Segoe UI", 9F);
            _cbPeriodFilter.Items.AddRange(new object[] { "All", "Weeks", "Months", "Quarters" });
            _cbPeriodFilter.Location = new Point(274, 0);
            _cbPeriodFilter.Margin = new Padding(0);
            _cbPeriodFilter.MaxDropDownItems = 10;
            _cbPeriodFilter.Name = "_cbPeriodFilter";
            _cbPeriodFilter.Padding = new Padding(1);
            _cbPeriodFilter.Size = new Size(102, 26);
            _cbPeriodFilter.TabIndex = 1;
            _cbPeriodFilter.SelectedIndexChanged += PeriodFilter_Changed;
            // 
            // _tblPeriodBottom
            // 
            _tblPeriodBottom.ColumnCount = 1;
            _tblPeriodBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodBottom.Controls.Add(_lblPeriodListStatus, 0, 0);
            _tblPeriodBottom.Controls.Add(_tblPeriodGenButtons, 0, 1);
            _tblPeriodBottom.Dock = DockStyle.Bottom;
            _tblPeriodBottom.Location = new Point(2, 562);
            _tblPeriodBottom.Name = "_tblPeriodBottom";
            _tblPeriodBottom.Padding = new Padding(0, 6, 0, 0);
            _tblPeriodBottom.RowCount = 2;
            _tblPeriodBottom.RowStyles.Add(new RowStyle());
            _tblPeriodBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblPeriodBottom.Size = new Size(376, 62);
            _tblPeriodBottom.TabIndex = 2;
            // 
            // _lblPeriodListStatus
            // 
            _lblPeriodListStatus.AutoSize = true;
            _lblPeriodListStatus.ForeColor = Color.FromArgb(159, 159, 159);
            _lblPeriodListStatus.Location = new Point(0, 6);
            _lblPeriodListStatus.Margin = new Padding(0, 0, 0, 4);
            _lblPeriodListStatus.Name = "_lblPeriodListStatus";
            _lblPeriodListStatus.Size = new Size(0, 15);
            _lblPeriodListStatus.TabIndex = 0;
            _lblPeriodListStatus.Tag = "no-theme";
            // 
            // _tblPeriodGenButtons
            // 
            _tblPeriodGenButtons.ColumnCount = 2;
            _tblPeriodGenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            _tblPeriodGenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            _tblPeriodGenButtons.Controls.Add(_btUpdatePeriods, 0, 0);
            _tblPeriodGenButtons.Controls.Add(_btRegenerateAllPeriods, 1, 0);
            _tblPeriodGenButtons.Dock = DockStyle.Fill;
            _tblPeriodGenButtons.Location = new Point(0, 25);
            _tblPeriodGenButtons.Margin = new Padding(0);
            _tblPeriodGenButtons.Name = "_tblPeriodGenButtons";
            _tblPeriodGenButtons.RowCount = 1;
            _tblPeriodGenButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblPeriodGenButtons.Size = new Size(376, 37);
            _tblPeriodGenButtons.TabIndex = 1;
            // 
            // _btUpdatePeriods
            // 
            _btUpdatePeriods.BackColor = Color.FromArgb(54, 160, 54);
            _btUpdatePeriods.Dock = DockStyle.Fill;
            _btUpdatePeriods.FlatStyle = FlatStyle.Flat;
            _btUpdatePeriods.Font = new Font("Segoe UI Semibold", 9F);
            _btUpdatePeriods.ForeColor = Color.White;
            _btUpdatePeriods.Location = new Point(0, 0);
            _btUpdatePeriods.Margin = new Padding(0, 0, 4, 0);
            _btUpdatePeriods.Name = "_btUpdatePeriods";
            _btUpdatePeriods.Size = new Size(202, 37);
            _btUpdatePeriods.TabIndex = 0;
            _btUpdatePeriods.Tag = "no-theme";
            _btUpdatePeriods.Text = "Update Missing";
            _btUpdatePeriods.UseVisualStyleBackColor = false;
            _btUpdatePeriods.Click += BtUpdatePeriods_Click;
            // 
            // _btRegenerateAllPeriods
            // 
            _btRegenerateAllPeriods.Dock = DockStyle.Fill;
            _btRegenerateAllPeriods.FlatStyle = FlatStyle.Flat;
            _btRegenerateAllPeriods.Location = new Point(206, 0);
            _btRegenerateAllPeriods.Margin = new Padding(0);
            _btRegenerateAllPeriods.Name = "_btRegenerateAllPeriods";
            _btRegenerateAllPeriods.Size = new Size(170, 37);
            _btRegenerateAllPeriods.TabIndex = 1;
            _btRegenerateAllPeriods.Text = "Regenerate All";
            _btRegenerateAllPeriods.Click += BtRegenerateAllPeriods_Click;
            // 
            // _periodDetailSplit
            // 
            _periodDetailSplit.BackColor = Color.FromArgb(64, 64, 64);
            _periodDetailSplit.Dock = DockStyle.Fill;
            _periodDetailSplit.Location = new Point(0, 0);
            _periodDetailSplit.Name = "_periodDetailSplit";
            _periodDetailSplit.Orientation = Orientation.Horizontal;
            // 
            // _periodDetailSplit.Panel1
            // 
            _periodDetailSplit.Panel1.BackColor = Color.FromArgb(37, 37, 37);
            _periodDetailSplit.Panel1.Controls.Add(_tblPeriodEditor);
            // 
            // _periodDetailSplit.Panel2
            // 
            _periodDetailSplit.Panel2.BackColor = Color.FromArgb(37, 37, 37);
            _periodDetailSplit.Panel2.Controls.Add(_listPeriodSources);
            _periodDetailSplit.Panel2.Controls.Add(_sourcesHeader);
            _periodDetailSplit.Size = new Size(875, 626);
            _periodDetailSplit.SplitterDistance = 380;
            _periodDetailSplit.SplitterWidth = 5;
            _periodDetailSplit.TabIndex = 0;
            // 
            // _tblPeriodEditor
            // 
            _tblPeriodEditor.ColumnCount = 1;
            _tblPeriodEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodEditor.Controls.Add(_tblPeriodHeadRow, 0, 0);
            _tblPeriodEditor.Controls.Add(_lblPeriodMeta, 0, 1);
            _tblPeriodEditor.Controls.Add(_tblPeriodSumRow, 0, 2);
            _tblPeriodEditor.Controls.Add(_edPeriodContent, 0, 3);
            _tblPeriodEditor.Controls.Add(_tblPeriodActions, 0, 4);
            _tblPeriodEditor.Dock = DockStyle.Fill;
            _tblPeriodEditor.Location = new Point(0, 0);
            _tblPeriodEditor.Name = "_tblPeriodEditor";
            _tblPeriodEditor.Padding = new Padding(10, 8, 10, 8);
            _tblPeriodEditor.RowCount = 5;
            _tblPeriodEditor.RowStyles.Add(new RowStyle());
            _tblPeriodEditor.RowStyles.Add(new RowStyle());
            _tblPeriodEditor.RowStyles.Add(new RowStyle());
            _tblPeriodEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblPeriodEditor.RowStyles.Add(new RowStyle());
            _tblPeriodEditor.Size = new Size(875, 380);
            _tblPeriodEditor.TabIndex = 0;
            // 
            // _tblPeriodHeadRow
            // 
            _tblPeriodHeadRow.AutoSize = true;
            _tblPeriodHeadRow.ColumnCount = 2;
            _tblPeriodHeadRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodHeadRow.ColumnStyles.Add(new ColumnStyle());
            _tblPeriodHeadRow.Controls.Add(_lblPeriodTitle, 0, 0);
            _tblPeriodHeadRow.Controls.Add(_lblPeriodBadge, 1, 0);
            _tblPeriodHeadRow.Dock = DockStyle.Fill;
            _tblPeriodHeadRow.Location = new Point(10, 8);
            _tblPeriodHeadRow.Margin = new Padding(0, 0, 0, 2);
            _tblPeriodHeadRow.Name = "_tblPeriodHeadRow";
            _tblPeriodHeadRow.RowCount = 1;
            _tblPeriodHeadRow.RowStyles.Add(new RowStyle());
            _tblPeriodHeadRow.Size = new Size(855, 20);
            _tblPeriodHeadRow.TabIndex = 0;
            // 
            // _lblPeriodTitle
            // 
            _lblPeriodTitle.Anchor = AnchorStyles.Left;
            _lblPeriodTitle.AutoSize = true;
            _lblPeriodTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            _lblPeriodTitle.Location = new Point(3, 0);
            _lblPeriodTitle.Name = "_lblPeriodTitle";
            _lblPeriodTitle.Size = new Size(209, 20);
            _lblPeriodTitle.TabIndex = 0;
            _lblPeriodTitle.Text = "No Period Summary Selected";
            // 
            // _lblPeriodBadge
            // 
            _lblPeriodBadge.Anchor = AnchorStyles.Right;
            _lblPeriodBadge.AutoSize = true;
            _lblPeriodBadge.ForeColor = Color.FromArgb(159, 159, 159);
            _lblPeriodBadge.Location = new Point(853, 2);
            _lblPeriodBadge.Name = "_lblPeriodBadge";
            _lblPeriodBadge.Size = new Size(0, 15);
            _lblPeriodBadge.TabIndex = 1;
            _lblPeriodBadge.Tag = "no-theme";
            // 
            // _lblPeriodMeta
            // 
            _lblPeriodMeta.AutoSize = true;
            _lblPeriodMeta.ForeColor = Color.FromArgb(159, 159, 159);
            _lblPeriodMeta.Location = new Point(10, 30);
            _lblPeriodMeta.Margin = new Padding(0, 0, 0, 8);
            _lblPeriodMeta.Name = "_lblPeriodMeta";
            _lblPeriodMeta.Size = new Size(583, 15);
            _lblPeriodMeta.TabIndex = 1;
            _lblPeriodMeta.Tag = "no-theme";
            _lblPeriodMeta.Text = "Select a period summary from the left list, or click 'Update Missing' to generate summaries for closed periods.";
            // 
            // _tblPeriodSumRow
            // 
            _tblPeriodSumRow.AutoSize = true;
            _tblPeriodSumRow.ColumnCount = 2;
            _tblPeriodSumRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodSumRow.ColumnStyles.Add(new ColumnStyle());
            _tblPeriodSumRow.Controls.Add(_lblPeriodSumCaption, 0, 0);
            _tblPeriodSumRow.Controls.Add(_lblPeriodTokens, 1, 0);
            _tblPeriodSumRow.Dock = DockStyle.Fill;
            _tblPeriodSumRow.Location = new Point(10, 53);
            _tblPeriodSumRow.Margin = new Padding(0, 0, 0, 3);
            _tblPeriodSumRow.Name = "_tblPeriodSumRow";
            _tblPeriodSumRow.RowCount = 1;
            _tblPeriodSumRow.RowStyles.Add(new RowStyle());
            _tblPeriodSumRow.Size = new Size(855, 15);
            _tblPeriodSumRow.TabIndex = 2;
            // 
            // _lblPeriodSumCaption
            // 
            _lblPeriodSumCaption.Anchor = AnchorStyles.Left;
            _lblPeriodSumCaption.AutoSize = true;
            _lblPeriodSumCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblPeriodSumCaption.Location = new Point(3, 0);
            _lblPeriodSumCaption.Name = "_lblPeriodSumCaption";
            _lblPeriodSumCaption.Size = new Size(94, 15);
            _lblPeriodSumCaption.TabIndex = 0;
            _lblPeriodSumCaption.Text = "Meta-Summary";
            // 
            // _lblPeriodTokens
            // 
            _lblPeriodTokens.Anchor = AnchorStyles.Right;
            _lblPeriodTokens.AutoSize = true;
            _lblPeriodTokens.ForeColor = Color.FromArgb(159, 159, 159);
            _lblPeriodTokens.Location = new Point(853, 0);
            _lblPeriodTokens.Name = "_lblPeriodTokens";
            _lblPeriodTokens.Size = new Size(0, 15);
            _lblPeriodTokens.TabIndex = 1;
            _lblPeriodTokens.Tag = "no-theme";
            // 
            // _edPeriodContent
            // 
            _edPeriodContent.AcceptsReturn = true;
            _edPeriodContent.BorderStyle = BorderStyle.FixedSingle;
            _edPeriodContent.Dock = DockStyle.Fill;
            _edPeriodContent.Location = new Point(10, 71);
            _edPeriodContent.Margin = new Padding(0, 0, 0, 8);
            _edPeriodContent.Multiline = true;
            _edPeriodContent.Name = "_edPeriodContent";
            _edPeriodContent.PlaceholderText = "Select a period summary to inspect or edit its long-term memory text...";
            _edPeriodContent.ScrollBars = ScrollBars.Vertical;
            _edPeriodContent.Size = new Size(855, 261);
            _edPeriodContent.TabIndex = 3;
            _edPeriodContent.TextChanged += EdPeriodContent_TextChanged;
            // 
            // _tblPeriodActions
            // 
            _tblPeriodActions.ColumnCount = 2;
            _tblPeriodActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblPeriodActions.ColumnStyles.Add(new ColumnStyle());
            _tblPeriodActions.Controls.Add(_flowPeriodLeftActions, 0, 0);
            _tblPeriodActions.Controls.Add(_btRerollPeriod, 1, 0);
            _tblPeriodActions.Dock = DockStyle.Fill;
            _tblPeriodActions.Location = new Point(10, 340);
            _tblPeriodActions.Margin = new Padding(0);
            _tblPeriodActions.Name = "_tblPeriodActions";
            _tblPeriodActions.RowCount = 1;
            _tblPeriodActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblPeriodActions.Size = new Size(855, 32);
            _tblPeriodActions.TabIndex = 4;
            // 
            // _flowPeriodLeftActions
            // 
            _flowPeriodLeftActions.Controls.Add(_btSavePeriod);
            _flowPeriodLeftActions.Controls.Add(_btDeletePeriod);
            _flowPeriodLeftActions.Dock = DockStyle.Fill;
            _flowPeriodLeftActions.Location = new Point(0, 0);
            _flowPeriodLeftActions.Margin = new Padding(0);
            _flowPeriodLeftActions.Name = "_flowPeriodLeftActions";
            _flowPeriodLeftActions.Size = new Size(703, 32);
            _flowPeriodLeftActions.TabIndex = 0;
            _flowPeriodLeftActions.WrapContents = false;
            // 
            // _btSavePeriod
            // 
            _btSavePeriod.FlatStyle = FlatStyle.Flat;
            _btSavePeriod.Location = new Point(0, 2);
            _btSavePeriod.Margin = new Padding(0, 2, 6, 0);
            _btSavePeriod.Name = "_btSavePeriod";
            _btSavePeriod.Size = new Size(112, 28);
            _btSavePeriod.TabIndex = 0;
            _btSavePeriod.Text = "Save Changes";
            _btSavePeriod.Click += BtSaveNow_Click;
            // 
            // _btDeletePeriod
            // 
            _btDeletePeriod.BackColor = Color.FromArgb(160, 64, 64);
            _btDeletePeriod.FlatStyle = FlatStyle.Flat;
            _btDeletePeriod.Font = new Font("Segoe UI Semibold", 9F);
            _btDeletePeriod.ForeColor = Color.White;
            _btDeletePeriod.Location = new Point(118, 2);
            _btDeletePeriod.Margin = new Padding(0, 2, 0, 0);
            _btDeletePeriod.Name = "_btDeletePeriod";
            _btDeletePeriod.Size = new Size(122, 28);
            _btDeletePeriod.TabIndex = 1;
            _btDeletePeriod.Tag = "no-theme";
            _btDeletePeriod.Text = "Delete Summary";
            _btDeletePeriod.UseVisualStyleBackColor = false;
            _btDeletePeriod.Click += BtDeletePeriod_Click;
            // 
            // _btRerollPeriod
            // 
            _btRerollPeriod.BackColor = Color.FromArgb(54, 160, 54);
            _btRerollPeriod.FlatStyle = FlatStyle.Flat;
            _btRerollPeriod.Font = new Font("Segoe UI Semibold", 9F);
            _btRerollPeriod.ForeColor = Color.White;
            _btRerollPeriod.Location = new Point(709, 2);
            _btRerollPeriod.Margin = new Padding(6, 2, 0, 0);
            _btRerollPeriod.Name = "_btRerollPeriod";
            _btRerollPeriod.Size = new Size(146, 28);
            _btRerollPeriod.TabIndex = 1;
            _btRerollPeriod.Tag = "no-theme";
            _btRerollPeriod.Text = "Reroll Summary";
            _btRerollPeriod.UseVisualStyleBackColor = false;
            _btRerollPeriod.Click += BtRerollPeriod_Click;
            // 
            // _listPeriodSources
            // 
            _listPeriodSources.BackColor = Color.FromArgb(37, 37, 37);
            _listPeriodSources.BorderStyle = BorderStyle.FixedSingle;
            _listPeriodSources.Columns.AddRange(new ColumnHeader[] { _colSrcType, _colSrcName, _colSrcDate, _colSrcPreview });
            _listPeriodSources.Dock = DockStyle.Fill;
            _listPeriodSources.ForeColor = Color.FromArgb(230, 230, 230);
            _listPeriodSources.FullRowSelect = true;
            _listPeriodSources.Location = new Point(0, 28);
            _listPeriodSources.MultiSelect = false;
            _listPeriodSources.Name = "_listPeriodSources";
            _listPeriodSources.Size = new Size(875, 213);
            _listPeriodSources.TabIndex = 1;
            _listPeriodSources.UseCompatibleStateImageBehavior = false;
            _listPeriodSources.View = View.Details;
            _listPeriodSources.SizeChanged += ListPeriodSources_SizeChanged;
            _listPeriodSources.DoubleClick += ListPeriodSources_DoubleClick;
            // 
            // _colSrcType
            // 
            _colSrcType.Text = "Type";
            _colSrcType.Width = 68;
            // 
            // _colSrcName
            // 
            _colSrcName.Text = "Title / Period";
            _colSrcName.Width = 220;
            // 
            // _colSrcDate
            // 
            _colSrcDate.Text = "Date";
            _colSrcDate.Width = 96;
            // 
            // _colSrcPreview
            // 
            _colSrcPreview.Text = "Summary Preview";
            _colSrcPreview.Width = 300;
            // 
            // _sourcesHeader
            // 
            _sourcesHeader.Controls.Add(_tblSourcesHeader);
            _sourcesHeader.Dock = DockStyle.Top;
            _sourcesHeader.Location = new Point(0, 0);
            _sourcesHeader.Name = "_sourcesHeader";
            _sourcesHeader.Padding = new Padding(10, 0, 10, 0);
            _sourcesHeader.Size = new Size(875, 28);
            _sourcesHeader.TabIndex = 0;
            // 
            // _tblSourcesHeader
            // 
            _tblSourcesHeader.ColumnCount = 2;
            _tblSourcesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblSourcesHeader.ColumnStyles.Add(new ColumnStyle());
            _tblSourcesHeader.Controls.Add(_lblSourcesTitle, 0, 0);
            _tblSourcesHeader.Controls.Add(_lblSourcesHint, 1, 0);
            _tblSourcesHeader.Dock = DockStyle.Fill;
            _tblSourcesHeader.Location = new Point(10, 0);
            _tblSourcesHeader.Name = "_tblSourcesHeader";
            _tblSourcesHeader.RowCount = 1;
            _tblSourcesHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblSourcesHeader.Size = new Size(855, 28);
            _tblSourcesHeader.TabIndex = 0;
            // 
            // _lblSourcesTitle
            // 
            _lblSourcesTitle.Anchor = AnchorStyles.Left;
            _lblSourcesTitle.AutoSize = true;
            _lblSourcesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSourcesTitle.Location = new Point(3, 6);
            _lblSourcesTitle.Name = "_lblSourcesTitle";
            _lblSourcesTitle.Size = new Size(91, 15);
            _lblSourcesTitle.TabIndex = 0;
            _lblSourcesTitle.Text = "Compiled From";
            // 
            // _lblSourcesHint
            // 
            _lblSourcesHint.Anchor = AnchorStyles.Right;
            _lblSourcesHint.AutoSize = true;
            _lblSourcesHint.ForeColor = Color.FromArgb(159, 159, 159);
            _lblSourcesHint.Location = new Point(677, 6);
            _lblSourcesHint.Name = "_lblSourcesHint";
            _lblSourcesHint.Size = new Size(175, 15);
            _lblSourcesHint.TabIndex = 1;
            _lblSourcesHint.Tag = "no-theme";
            _lblSourcesHint.Text = "Double-click a source to open it";
            // 
            // _periodDisabledBanner
            // 
            _periodDisabledBanner.BackColor = Color.FromArgb(62, 52, 24);
            _periodDisabledBanner.Controls.Add(_lblPeriodDisabledNotice);
            _periodDisabledBanner.Dock = DockStyle.Top;
            _periodDisabledBanner.Location = new Point(6, 6);
            _periodDisabledBanner.Name = "_periodDisabledBanner";
            _periodDisabledBanner.Padding = new Padding(10, 0, 10, 0);
            _periodDisabledBanner.Size = new Size(1260, 32);
            _periodDisabledBanner.TabIndex = 0;
            _periodDisabledBanner.Tag = "no-theme";
            _periodDisabledBanner.Visible = false;
            // 
            // _lblPeriodDisabledNotice
            // 
            _lblPeriodDisabledNotice.BackColor = Color.FromArgb(62, 52, 24);
            _lblPeriodDisabledNotice.Dock = DockStyle.Fill;
            _lblPeriodDisabledNotice.ForeColor = Color.FromArgb(240, 216, 130);
            _lblPeriodDisabledNotice.Location = new Point(10, 0);
            _lblPeriodDisabledNotice.Name = "_lblPeriodDisabledNotice";
            _lblPeriodDisabledNotice.Size = new Size(1240, 32);
            _lblPeriodDisabledNotice.TabIndex = 0;
            _lblPeriodDisabledNotice.Tag = "no-theme";
            _lblPeriodDisabledNotice.Text = "Period summaries are currently disabled in Settings (Session Memory System is off or PeriodSummaryReservedTokens is 0). You can still view, edit, or generate them here.";
            _lblPeriodDisabledNotice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ChatHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(21, 21, 21);
            ClientSize = new Size(1280, 760);
            Controls.Add(_mainTabs);
            Controls.Add(_headerPanel);
            ForeColor = Color.FromArgb(230, 230, 230);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MinimizeBox = false;
            MinimumSize = new Size(960, 620);
            Name = "ChatHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chat History Manager";
            FormClosing += ChatHistoryForm_FormClosing;
            Load += ChatHistoryForm_Load;
            Shown += ChatHistoryForm_Shown;
            KeyDown += ChatHistoryForm_KeyDown;
            _headerPanel.ResumeLayout(false);
            _tblHeader.ResumeLayout(false);
            _tblHeader.PerformLayout();
            _mainTabs.ResumeLayout(false);
            _tabSessions.ResumeLayout(false);
            _sessionsSplit.Panel1.ResumeLayout(false);
            _sessionsSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_sessionsSplit).EndInit();
            _sessionsSplit.ResumeLayout(false);
            _tblSessionSearch.ResumeLayout(false);
            _tblSessionSearch.PerformLayout();
            _tblSessionLeftActions.ResumeLayout(false);
            _tblSessionSelectionRow.ResumeLayout(false);
            _tblSessionMaintenanceRow.ResumeLayout(false);
            _sessionDetailSplit.Panel1.ResumeLayout(false);
            _sessionDetailSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_sessionDetailSplit).EndInit();
            _sessionDetailSplit.ResumeLayout(false);
            _sessionDetailTabs.ResumeLayout(false);
            _tabSessOverview.ResumeLayout(false);
            _tblSessOverview.ResumeLayout(false);
            _tblSessOverview.PerformLayout();
            _tblSessTitleHeader.ResumeLayout(false);
            _tblSessTitleHeader.PerformLayout();
            _tblSessSumHeader.ResumeLayout(false);
            _tblSessSumHeader.PerformLayout();
            _tblSessActions.ResumeLayout(false);
            _flowSessLeftActions.ResumeLayout(false);
            _tabSessMetadata.ResumeLayout(false);
            _tblSessMetadata.ResumeLayout(false);
            _tblSessMetadata.PerformLayout();
            _tabSessActivation.ResumeLayout(false);
            _tblSessActivation.ResumeLayout(false);
            _tblSessActivation.PerformLayout();
            _flowActivationChecks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_webSessionContent).EndInit();
            _transcriptHeader.ResumeLayout(false);
            _tblTranscriptHeader.ResumeLayout(false);
            _tblTranscriptHeader.PerformLayout();
            _tabPeriods.ResumeLayout(false);
            _periodsSplit.Panel1.ResumeLayout(false);
            _periodsSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_periodsSplit).EndInit();
            _periodsSplit.ResumeLayout(false);
            _tblPeriodFilter.ResumeLayout(false);
            _tblPeriodFilter.PerformLayout();
            _tblPeriodBottom.ResumeLayout(false);
            _tblPeriodBottom.PerformLayout();
            _tblPeriodGenButtons.ResumeLayout(false);
            _periodDetailSplit.Panel1.ResumeLayout(false);
            _periodDetailSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_periodDetailSplit).EndInit();
            _periodDetailSplit.ResumeLayout(false);
            _tblPeriodEditor.ResumeLayout(false);
            _tblPeriodEditor.PerformLayout();
            _tblPeriodHeadRow.ResumeLayout(false);
            _tblPeriodHeadRow.PerformLayout();
            _tblPeriodSumRow.ResumeLayout(false);
            _tblPeriodSumRow.PerformLayout();
            _tblPeriodActions.ResumeLayout(false);
            _flowPeriodLeftActions.ResumeLayout(false);
            _sourcesHeader.ResumeLayout(false);
            _tblSourcesHeader.ResumeLayout(false);
            _tblSourcesHeader.PerformLayout();
            _periodDisabledBanner.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel _headerPanel;
        private TableLayoutPanel _tblHeader;
        private Label _lblFormTitle;
        private Label _lblSaveState;
        private Label _lblHeaderStats;
        private ModernTabControl _mainTabs;
        private TabPage _tabSessions;
        private SplitContainer _sessionsSplit;
        private ListView _listSessions;
        private ColumnHeader _colSessTitle;
        private ColumnHeader _colSessDate;
        private ColumnHeader _colSessMsgs;
        private ColumnHeader _colSessId;
        private TableLayoutPanel _tblSessionSearch;
        private TextBox _edSessionSearch;
        private ModernComboBox _cbSessionFilter;
        private TableLayoutPanel _tblSessionLeftActions;
        private TableLayoutPanel _tblSessionSelectionRow;
        private Button _btSetActive;
        private Button _btInsertSession;
        private Button _btDeleteSession;
        private TableLayoutPanel _tblSessionMaintenanceRow;
        private Button _btEmbedAll;
        private Button _btDeleteAll;
        private SplitContainer _sessionDetailSplit;
        private ModernTabControl _sessionDetailTabs;
        private TabPage _tabSessOverview;
        private TableLayoutPanel _tblSessOverview;
        private TableLayoutPanel _tblSessTitleHeader;
        private Label _lblSessTitleCaption;
        private Label _lblSessionMeta;
        private ModernCheckBox _ckIsRoleplay;
        private TextBox _edSessionTitle;
        private TableLayoutPanel _tblSessSumHeader;
        private Label _lblSessSumCaption;
        private Label _lblSessionTokens;
        private TextBox _edSessionSummary;
        private TableLayoutPanel _tblSessActions;
        private FlowLayoutPanel _flowSessLeftActions;
        private Button _btSaveSession;
        private Button _btUpdateEmbeds;
        private Button _btMoodCheck;
        private Button _btRecheckRp;
        private Button _btMoveToTop;
        private Button _btRegenerateSession;
        private TabPage _tabSessMetadata;
        private TableLayoutPanel _tblSessMetadata;
        private Label _lblMetaRelCaption;
        private ModernNumericUpDown _numRelevance;
        private Label _lblMetaKwCaption;
        private TextBox _edMetaKeywords;
        private Label _lblMetaScenCaption;
        private TextBox _edScenario;
        private Label _lblMetaGoalsCaption;
        private TextBox _edFutureGoals;
        private TabPage _tabSessActivation;
        private TableLayoutPanel _tblSessActivation;
        private FlowLayoutPanel _flowActivationChecks;
        private ModernCheckBox _ckKwEnabled;
        private ModernCheckBox _ckSticky;
        private ModernCheckBox _ckCaseSensitive;
        private Label _lblKw1Caption;
        private Label _lblKwLinkCaption;
        private Label _lblKw2Caption;
        private TextBox _edKw1;
        private ModernComboBox _cbKwLink;
        private TextBox _edKw2;
        private Label _lblActivationHint;
        private Microsoft.Web.WebView2.WinForms.WebView2 _webSessionContent;
        private Panel _transcriptHeader;
        private TableLayoutPanel _tblTranscriptHeader;
        private Label _lblTranscriptTitle;
        private ModernCheckBox _ckShowHidden;
        private TabPage _tabPeriods;
        private SplitContainer _periodsSplit;
        private ListView _listPeriods;
        private ColumnHeader _colPeriodType;
        private ColumnHeader _colPeriodName;
        private ColumnHeader _colPeriodSources;
        private ColumnHeader _colPeriodStatus;
        private TableLayoutPanel _tblPeriodFilter;
        private TextBox _edPeriodSearch;
        private ModernComboBox _cbPeriodFilter;
        private TableLayoutPanel _tblPeriodBottom;
        private Label _lblPeriodListStatus;
        private TableLayoutPanel _tblPeriodGenButtons;
        private Button _btUpdatePeriods;
        private Button _btRegenerateAllPeriods;
        private SplitContainer _periodDetailSplit;
        private TableLayoutPanel _tblPeriodEditor;
        private TableLayoutPanel _tblPeriodHeadRow;
        private Label _lblPeriodTitle;
        private Label _lblPeriodBadge;
        private Label _lblPeriodMeta;
        private TableLayoutPanel _tblPeriodSumRow;
        private Label _lblPeriodSumCaption;
        private Label _lblPeriodTokens;
        private TextBox _edPeriodContent;
        private TableLayoutPanel _tblPeriodActions;
        private FlowLayoutPanel _flowPeriodLeftActions;
        private Button _btSavePeriod;
        private Button _btDeletePeriod;
        private Button _btRerollPeriod;
        private ListView _listPeriodSources;
        private ColumnHeader _colSrcType;
        private ColumnHeader _colSrcName;
        private ColumnHeader _colSrcDate;
        private ColumnHeader _colSrcPreview;
        private Panel _sourcesHeader;
        private TableLayoutPanel _tblSourcesHeader;
        private Label _lblSourcesTitle;
        private Label _lblSourcesHint;
        private Panel _periodDisabledBanner;
        private Label _lblPeriodDisabledNotice;
    }
}
