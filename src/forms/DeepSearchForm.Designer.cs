namespace LetheChat.Forms
{
    partial class DeepSearchForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panTop = new Panel();
            panQuery = new Panel();
            btCancel = new Button();
            btSearch = new Button();
            edQuery = new TextBox();
            lblQuery = new Label();
            panWarning = new Panel();
            btOpenSettings = new Button();
            lblWarning = new Label();
            panWarningAccent = new Panel();
            panStatus = new Panel();
            panProgressTrack = new Panel();
            lblStats = new Label();
            lblStatus = new Label();
            splitMain = new SplitContainer();
            panLogHeader = new Panel();
            lblLogHeader = new Label();
            listProgress = new ListView();
            colTime = new ColumnHeader();
            colPhase = new ColumnHeader();
            colRound = new ColumnHeader();
            colMessage = new ColumnHeader();
            tabResults = new LetheChat.Controls.ModernTabControl();
            tabFinal = new TabPage();
            webFinalReport = new Microsoft.Web.WebView2.WinForms.WebView2();
            tabEvolving = new TabPage();
            webEvolvingReport = new Microsoft.Web.WebView2.WinForms.WebView2();
            tabSources = new TabPage();
            splitSources = new SplitContainer();
            listSources = new ListView();
            colSourceIndex = new ColumnHeader();
            colSourceTitle = new ColumnHeader();
            colSourceUrl = new ColumnHeader();
            colSourceSummary = new ColumnHeader();
            webSourceDetail = new Microsoft.Web.WebView2.WinForms.WebView2();
            tabPlan = new TabPage();
            webPlan = new Microsoft.Web.WebView2.WinForms.WebView2();
            panBottom = new Panel();
            flowActions = new FlowLayoutPanel();
            btSaveMemory = new Button();
            btAddToChat = new Button();
            btCopyReport = new Button();
            btExportReport = new Button();
            btClose = new Button();
            panTop.SuspendLayout();
            panQuery.SuspendLayout();
            panWarning.SuspendLayout();
            panStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            panLogHeader.SuspendLayout();
            tabResults.SuspendLayout();
            tabFinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webFinalReport).BeginInit();
            tabEvolving.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webEvolvingReport).BeginInit();
            tabSources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitSources).BeginInit();
            splitSources.Panel1.SuspendLayout();
            splitSources.Panel2.SuspendLayout();
            splitSources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webSourceDetail).BeginInit();
            tabPlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webPlan).BeginInit();
            panBottom.SuspendLayout();
            flowActions.SuspendLayout();
            SuspendLayout();
            //
            // panTop
            //
            panTop.AutoSize = true;
            panTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panTop.Controls.Add(panStatus);
            panTop.Controls.Add(panWarning);
            panTop.Controls.Add(panQuery);
            panTop.Dock = DockStyle.Top;
            panTop.Location = new Point(0, 0);
            panTop.Name = "panTop";
            panTop.Size = new Size(1180, 96);
            panTop.TabIndex = 0;
            //
            // panQuery
            //
            panQuery.Controls.Add(btCancel);
            panQuery.Controls.Add(btSearch);
            panQuery.Controls.Add(edQuery);
            panQuery.Controls.Add(lblQuery);
            panQuery.Dock = DockStyle.Top;
            panQuery.Location = new Point(0, 0);
            panQuery.Name = "panQuery";
            panQuery.Padding = new Padding(12, 10, 12, 8);
            panQuery.Size = new Size(1180, 54);
            panQuery.TabIndex = 0;
            //
            // lblQuery
            //
            lblQuery.AutoSize = true;
            lblQuery.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblQuery.Location = new Point(14, 17);
            lblQuery.Name = "lblQuery";
            lblQuery.Size = new Size(46, 17);
            lblQuery.TabIndex = 0;
            lblQuery.Text = "Query";
            //
            // edQuery
            //
            edQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            edQuery.BackColor = Color.FromArgb(46, 48, 54);
            edQuery.BorderStyle = BorderStyle.FixedSingle;
            edQuery.Font = new Font("Segoe UI", 10F);
            edQuery.ForeColor = Color.WhiteSmoke;
            edQuery.Location = new Point(68, 13);
            edQuery.Name = "edQuery";
            edQuery.PlaceholderText = "Enter a research question or topic to investigate in depth...";
            edQuery.Size = new Size(896, 25);
            edQuery.TabIndex = 1;
            edQuery.KeyDown += edQuery_KeyDown;
            //
            // btSearch
            //
            btSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btSearch.BackColor = Color.FromArgb(46, 138, 87);
            btSearch.Cursor = Cursors.Hand;
            btSearch.FlatAppearance.BorderColor = Color.FromArgb(34, 104, 65);
            btSearch.FlatAppearance.BorderSize = 1;
            btSearch.FlatStyle = FlatStyle.Flat;
            btSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btSearch.ForeColor = Color.White;
            btSearch.Location = new Point(974, 12);
            btSearch.Name = "btSearch";
            btSearch.Size = new Size(106, 28);
            btSearch.TabIndex = 2;
            btSearch.Tag = "no-theme";
            btSearch.Text = "Start Search";
            btSearch.UseVisualStyleBackColor = false;
            btSearch.Click += btSearch_Click;
            //
            // btCancel
            //
            btCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btCancel.BackColor = Color.FromArgb(148, 48, 48);
            btCancel.Cursor = Cursors.Hand;
            btCancel.Enabled = false;
            btCancel.FlatAppearance.BorderColor = Color.FromArgb(110, 34, 34);
            btCancel.FlatAppearance.BorderSize = 1;
            btCancel.FlatStyle = FlatStyle.Flat;
            btCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btCancel.ForeColor = Color.White;
            btCancel.Location = new Point(1088, 12);
            btCancel.Name = "btCancel";
            btCancel.Size = new Size(80, 28);
            btCancel.TabIndex = 3;
            btCancel.Tag = "no-theme";
            btCancel.Text = "Cancel";
            btCancel.UseVisualStyleBackColor = false;
            btCancel.Click += btCancel_Click;
            //
            // panWarning
            //
            panWarning.BackColor = Color.FromArgb(58, 36, 22);
            panWarning.Controls.Add(btOpenSettings);
            panWarning.Controls.Add(lblWarning);
            panWarning.Controls.Add(panWarningAccent);
            panWarning.Dock = DockStyle.Top;
            panWarning.Location = new Point(0, 54);
            panWarning.Name = "panWarning";
            panWarning.Padding = new Padding(0);
            panWarning.Size = new Size(1180, 44);
            panWarning.TabIndex = 1;
            panWarning.Tag = "no-theme";
            panWarning.Visible = false;
            //
            // panWarningAccent
            //
            panWarningAccent.BackColor = Color.FromArgb(224, 152, 52);
            panWarningAccent.Dock = DockStyle.Left;
            panWarningAccent.Location = new Point(0, 0);
            panWarningAccent.Name = "panWarningAccent";
            panWarningAccent.Size = new Size(5, 44);
            panWarningAccent.TabIndex = 0;
            panWarningAccent.Tag = "no-theme";
            //
            // lblWarning
            //
            lblWarning.BackColor = Color.Transparent;
            lblWarning.Dock = DockStyle.Fill;
            lblWarning.Font = new Font("Segoe UI", 9F);
            lblWarning.ForeColor = Color.FromArgb(255, 226, 178);
            lblWarning.Location = new Point(5, 0);
            lblWarning.Name = "lblWarning";
            lblWarning.Padding = new Padding(10, 4, 150, 4);
            lblWarning.Size = new Size(1175, 44);
            lblWarning.TabIndex = 1;
            lblWarning.Tag = "no-theme";
            lblWarning.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btOpenSettings
            //
            btOpenSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btOpenSettings.BackColor = Color.FromArgb(88, 56, 30);
            btOpenSettings.Cursor = Cursors.Hand;
            btOpenSettings.FlatAppearance.BorderColor = Color.FromArgb(196, 134, 48);
            btOpenSettings.FlatAppearance.BorderSize = 1;
            btOpenSettings.FlatStyle = FlatStyle.Flat;
            btOpenSettings.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btOpenSettings.ForeColor = Color.FromArgb(255, 236, 200);
            btOpenSettings.Location = new Point(1040, 8);
            btOpenSettings.Name = "btOpenSettings";
            btOpenSettings.Size = new Size(128, 28);
            btOpenSettings.TabIndex = 2;
            btOpenSettings.Tag = "no-theme";
            btOpenSettings.Text = "Open Settings...";
            btOpenSettings.UseVisualStyleBackColor = false;
            btOpenSettings.Click += btOpenSettings_Click;
            //
            // panStatus
            //
            panStatus.Controls.Add(lblStatus);
            panStatus.Controls.Add(lblStats);
            panStatus.Controls.Add(panProgressTrack);
            panStatus.Dock = DockStyle.Top;
            panStatus.Location = new Point(0, 54);
            panStatus.Name = "panStatus";
            panStatus.Padding = new Padding(12, 0, 12, 6);
            panStatus.Size = new Size(1180, 42);
            panStatus.TabIndex = 2;
            //
            // panProgressTrack
            //
            panProgressTrack.Dock = DockStyle.Top;
            panProgressTrack.Location = new Point(12, 0);
            panProgressTrack.Name = "panProgressTrack";
            panProgressTrack.Size = new Size(1156, 4);
            panProgressTrack.TabIndex = 0;
            panProgressTrack.Tag = "no-theme";
            panProgressTrack.Paint += panProgressTrack_Paint;
            //
            // lblStatus
            //
            lblStatus.AutoEllipsis = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 8.75F);
            lblStatus.ForeColor = Color.LightSkyBlue;
            lblStatus.Location = new Point(12, 4);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(2, 4, 8, 0);
            lblStatus.Size = new Size(856, 32);
            lblStatus.TabIndex = 1;
            lblStatus.Tag = "no-theme";
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblStats
            //
            lblStats.AutoSize = true;
            lblStats.Dock = DockStyle.Right;
            lblStats.Font = new Font("Consolas", 8.5F);
            lblStats.ForeColor = Color.FromArgb(165, 172, 184);
            lblStats.Location = new Point(868, 4);
            lblStats.Name = "lblStats";
            lblStats.Padding = new Padding(8, 4, 2, 0);
            lblStats.Size = new Size(300, 32);
            lblStats.TabIndex = 2;
            lblStats.Tag = "no-theme";
            lblStats.Text = "Round 0/0  |  Sources: 0  |  Findings: 0  |  00:00";
            lblStats.TextAlign = ContentAlignment.MiddleRight;
            //
            // splitMain
            //
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 96);
            splitMain.Name = "splitMain";
            splitMain.SplitterWidth = 5;
            //
            // splitMain.Panel1
            //
            splitMain.Panel1.Controls.Add(listProgress);
            splitMain.Panel1.Controls.Add(panLogHeader);
            splitMain.Panel1MinSize = 200;
            //
            // splitMain.Panel2
            //
            splitMain.Panel2.Controls.Add(tabResults);
            splitMain.Panel2MinSize = 420;
            splitMain.Size = new Size(1180, 596);
            splitMain.SplitterDistance = 350;
            splitMain.TabIndex = 1;
            //
            // panLogHeader
            //
            panLogHeader.Controls.Add(lblLogHeader);
            panLogHeader.Dock = DockStyle.Top;
            panLogHeader.Location = new Point(0, 0);
            panLogHeader.Name = "panLogHeader";
            panLogHeader.Padding = new Padding(10, 6, 10, 6);
            panLogHeader.Size = new Size(350, 30);
            panLogHeader.TabIndex = 0;
            //
            // lblLogHeader
            //
            lblLogHeader.Dock = DockStyle.Fill;
            lblLogHeader.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            lblLogHeader.ForeColor = Color.FromArgb(150, 158, 170);
            lblLogHeader.Location = new Point(10, 6);
            lblLogHeader.Name = "lblLogHeader";
            lblLogHeader.Size = new Size(330, 18);
            lblLogHeader.TabIndex = 0;
            lblLogHeader.Tag = "no-theme";
            lblLogHeader.Text = "ACTIVITY LOG";
            lblLogHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // listProgress
            //
            listProgress.BackColor = Color.FromArgb(24, 25, 29);
            listProgress.BorderStyle = BorderStyle.None;
            listProgress.Columns.AddRange(new ColumnHeader[] { colTime, colPhase, colRound, colMessage });
            listProgress.Dock = DockStyle.Fill;
            listProgress.Font = new Font("Segoe UI", 8.5F);
            listProgress.ForeColor = Color.FromArgb(210, 214, 220);
            listProgress.FullRowSelect = true;
            listProgress.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listProgress.Location = new Point(0, 30);
            listProgress.Name = "listProgress";
            listProgress.ShowItemToolTips = true;
            listProgress.Size = new Size(350, 566);
            listProgress.TabIndex = 1;
            listProgress.UseCompatibleStateImageBehavior = false;
            listProgress.View = View.Details;
            listProgress.SizeChanged += listProgress_SizeChanged;
            //
            // colTime
            //
            colTime.Text = "Time";
            colTime.Width = 58;
            //
            // colPhase
            //
            colPhase.Text = "Phase";
            colPhase.Width = 74;
            //
            // colRound
            //
            colRound.Text = "Rd";
            colRound.Width = 34;
            //
            // colMessage
            //
            colMessage.Text = "Message";
            colMessage.Width = 178;
            //
            // tabResults
            //
            tabResults.Appearance = TabAppearance.FlatButtons;
            tabResults.Controls.Add(tabFinal);
            tabResults.Controls.Add(tabEvolving);
            tabResults.Controls.Add(tabSources);
            tabResults.Controls.Add(tabPlan);
            tabResults.Dock = DockStyle.Fill;
            tabResults.Font = new Font("Segoe UI", 9F);
            tabResults.ItemSize = new Size(0, 36);
            tabResults.Location = new Point(0, 0);
            tabResults.Name = "tabResults";
            tabResults.SelectedIndex = 0;
            tabResults.Size = new Size(825, 596);
            tabResults.TabIndex = 0;
            tabResults.SelectedIndexChanged += tabResults_SelectedIndexChanged;
            //
            // tabFinal
            //
            tabFinal.BackColor = Color.FromArgb(37, 37, 37);
            tabFinal.Controls.Add(webFinalReport);
            tabFinal.Font = new Font("Segoe UI", 9F);
            tabFinal.ForeColor = Color.FromArgb(230, 230, 230);
            tabFinal.Location = new Point(4, 40);
            tabFinal.Name = "tabFinal";
            tabFinal.Padding = new Padding(0);
            tabFinal.Size = new Size(817, 552);
            tabFinal.TabIndex = 0;
            tabFinal.Text = "Final Report";
            //
            // webFinalReport
            //
            webFinalReport.AllowExternalDrop = false;
            webFinalReport.CreationProperties = null;
            webFinalReport.DefaultBackgroundColor = Color.FromArgb(15, 17, 23);
            webFinalReport.Dock = DockStyle.Fill;
            webFinalReport.Location = new Point(0, 0);
            webFinalReport.Name = "webFinalReport";
            webFinalReport.Size = new Size(817, 552);
            webFinalReport.TabIndex = 0;
            webFinalReport.ZoomFactor = 1D;
            //
            // tabEvolving
            //
            tabEvolving.BackColor = Color.FromArgb(37, 37, 37);
            tabEvolving.Controls.Add(webEvolvingReport);
            tabEvolving.Font = new Font("Segoe UI", 9F);
            tabEvolving.ForeColor = Color.FromArgb(230, 230, 230);
            tabEvolving.Location = new Point(4, 40);
            tabEvolving.Name = "tabEvolving";
            tabEvolving.Padding = new Padding(0);
            tabEvolving.Size = new Size(817, 552);
            tabEvolving.TabIndex = 1;
            tabEvolving.Text = "Evolving Report";
            //
            // webEvolvingReport
            //
            webEvolvingReport.AllowExternalDrop = false;
            webEvolvingReport.CreationProperties = null;
            webEvolvingReport.DefaultBackgroundColor = Color.FromArgb(15, 17, 23);
            webEvolvingReport.Dock = DockStyle.Fill;
            webEvolvingReport.Location = new Point(0, 0);
            webEvolvingReport.Name = "webEvolvingReport";
            webEvolvingReport.Size = new Size(817, 552);
            webEvolvingReport.TabIndex = 0;
            webEvolvingReport.ZoomFactor = 1D;
            //
            // tabSources
            //
            tabSources.BackColor = Color.FromArgb(37, 37, 37);
            tabSources.Controls.Add(splitSources);
            tabSources.Font = new Font("Segoe UI", 9F);
            tabSources.ForeColor = Color.FromArgb(230, 230, 230);
            tabSources.Location = new Point(4, 40);
            tabSources.Name = "tabSources";
            tabSources.Padding = new Padding(0);
            tabSources.Size = new Size(817, 552);
            tabSources.TabIndex = 2;
            tabSources.Text = "Sources";
            //
            // splitSources
            //
            splitSources.Dock = DockStyle.Fill;
            splitSources.Location = new Point(0, 0);
            splitSources.Name = "splitSources";
            splitSources.Orientation = Orientation.Horizontal;
            splitSources.Panel1.Controls.Add(listSources);
            splitSources.Panel1MinSize = 120;
            splitSources.Panel2.Controls.Add(webSourceDetail);
            splitSources.Panel2MinSize = 140;
            splitSources.Size = new Size(817, 552);
            splitSources.SplitterDistance = 230;
            splitSources.SplitterWidth = 5;
            splitSources.TabIndex = 0;
            //
            // listSources
            //
            listSources.BackColor = Color.FromArgb(24, 25, 29);
            listSources.BorderStyle = BorderStyle.None;
            listSources.Columns.AddRange(new ColumnHeader[] { colSourceIndex, colSourceTitle, colSourceUrl, colSourceSummary });
            listSources.Dock = DockStyle.Fill;
            listSources.Font = new Font("Segoe UI", 8.75F);
            listSources.ForeColor = Color.FromArgb(210, 214, 220);
            listSources.FullRowSelect = true;
            listSources.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listSources.HideSelection = false;
            listSources.Location = new Point(0, 0);
            listSources.MultiSelect = false;
            listSources.Name = "listSources";
            listSources.ShowItemToolTips = true;
            listSources.Size = new Size(817, 230);
            listSources.TabIndex = 0;
            listSources.UseCompatibleStateImageBehavior = false;
            listSources.View = View.Details;
            listSources.SelectedIndexChanged += listSources_SelectedIndexChanged;
            listSources.DoubleClick += listSources_DoubleClick;
            listSources.SizeChanged += listSources_SizeChanged;
            //
            // colSourceIndex
            //
            colSourceIndex.Text = "#";
            colSourceIndex.Width = 34;
            //
            // colSourceTitle
            //
            colSourceTitle.Text = "Title";
            colSourceTitle.Width = 220;
            //
            // colSourceUrl
            //
            colSourceUrl.Text = "Source";
            colSourceUrl.Width = 190;
            //
            // colSourceSummary
            //
            colSourceSummary.Text = "Summary";
            colSourceSummary.Width = 355;
            //
            // webSourceDetail
            //
            webSourceDetail.AllowExternalDrop = false;
            webSourceDetail.CreationProperties = null;
            webSourceDetail.DefaultBackgroundColor = Color.FromArgb(15, 17, 23);
            webSourceDetail.Dock = DockStyle.Fill;
            webSourceDetail.Location = new Point(0, 0);
            webSourceDetail.Name = "webSourceDetail";
            webSourceDetail.Size = new Size(817, 317);
            webSourceDetail.TabIndex = 0;
            webSourceDetail.ZoomFactor = 1D;
            //
            // tabPlan
            //
            tabPlan.BackColor = Color.FromArgb(37, 37, 37);
            tabPlan.Controls.Add(webPlan);
            tabPlan.Font = new Font("Segoe UI", 9F);
            tabPlan.ForeColor = Color.FromArgb(230, 230, 230);
            tabPlan.Location = new Point(4, 40);
            tabPlan.Name = "tabPlan";
            tabPlan.Padding = new Padding(0);
            tabPlan.Size = new Size(817, 552);
            tabPlan.TabIndex = 3;
            tabPlan.Text = "Research Plan";
            //
            // webPlan
            //
            webPlan.AllowExternalDrop = false;
            webPlan.CreationProperties = null;
            webPlan.DefaultBackgroundColor = Color.FromArgb(15, 17, 23);
            webPlan.Dock = DockStyle.Fill;
            webPlan.Location = new Point(0, 0);
            webPlan.Name = "webPlan";
            webPlan.Size = new Size(817, 552);
            webPlan.TabIndex = 0;
            webPlan.ZoomFactor = 1D;
            //
            // panBottom
            //
            panBottom.Controls.Add(flowActions);
            panBottom.Controls.Add(btClose);
            panBottom.Dock = DockStyle.Bottom;
            panBottom.Location = new Point(0, 692);
            panBottom.Name = "panBottom";
            panBottom.Padding = new Padding(12, 9, 12, 9);
            panBottom.Size = new Size(1180, 48);
            panBottom.TabIndex = 2;
            panBottom.Paint += panBottom_Paint;
            //
            // flowActions
            //
            flowActions.AutoSize = true;
            flowActions.BackColor = Color.Transparent;
            flowActions.Controls.Add(btSaveMemory);
            flowActions.Controls.Add(btAddToChat);
            flowActions.Controls.Add(btCopyReport);
            flowActions.Controls.Add(btExportReport);
            flowActions.Dock = DockStyle.Left;
            flowActions.Location = new Point(12, 9);
            flowActions.Margin = new Padding(0);
            flowActions.Name = "flowActions";
            flowActions.Size = new Size(540, 30);
            flowActions.TabIndex = 0;
            flowActions.WrapContents = false;
            //
            // btSaveMemory
            //
            btSaveMemory.BackColor = Color.FromArgb(52, 96, 152);
            btSaveMemory.Cursor = Cursors.Hand;
            btSaveMemory.Enabled = false;
            btSaveMemory.FlatAppearance.BorderColor = Color.FromArgb(72, 124, 188);
            btSaveMemory.FlatAppearance.BorderSize = 1;
            btSaveMemory.FlatStyle = FlatStyle.Flat;
            btSaveMemory.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btSaveMemory.ForeColor = Color.White;
            btSaveMemory.Location = new Point(0, 0);
            btSaveMemory.Margin = new Padding(0, 0, 8, 0);
            btSaveMemory.Name = "btSaveMemory";
            btSaveMemory.Size = new Size(138, 30);
            btSaveMemory.TabIndex = 0;
            btSaveMemory.Tag = "no-theme";
            btSaveMemory.Text = "Save to Brain...";
            btSaveMemory.UseVisualStyleBackColor = false;
            btSaveMemory.Click += btSaveMemory_Click;
            //
            // btAddToChat
            //
            btAddToChat.BackColor = Color.FromArgb(58, 124, 88);
            btAddToChat.Cursor = Cursors.Hand;
            btAddToChat.Enabled = false;
            btAddToChat.FlatAppearance.BorderColor = Color.FromArgb(78, 156, 114);
            btAddToChat.FlatAppearance.BorderSize = 1;
            btAddToChat.FlatStyle = FlatStyle.Flat;
            btAddToChat.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btAddToChat.ForeColor = Color.White;
            btAddToChat.Location = new Point(146, 0);
            btAddToChat.Margin = new Padding(0, 0, 8, 0);
            btAddToChat.Name = "btAddToChat";
            btAddToChat.Size = new Size(156, 30);
            btAddToChat.TabIndex = 1;
            btAddToChat.Tag = "no-theme";
            btAddToChat.Text = "Add to Chat (System)";
            btAddToChat.UseVisualStyleBackColor = false;
            btAddToChat.Click += btAddToChat_Click;
            //
            // btCopyReport
            //
            btCopyReport.Cursor = Cursors.Hand;
            btCopyReport.Enabled = false;
            btCopyReport.FlatStyle = FlatStyle.Flat;
            btCopyReport.Font = new Font("Segoe UI", 8.75F);
            btCopyReport.Location = new Point(310, 0);
            btCopyReport.Margin = new Padding(0, 0, 8, 0);
            btCopyReport.Name = "btCopyReport";
            btCopyReport.Size = new Size(112, 30);
            btCopyReport.TabIndex = 2;
            btCopyReport.Text = "Copy Markdown";
            btCopyReport.UseVisualStyleBackColor = false;
            btCopyReport.Click += btCopyReport_Click;
            //
            // btExportReport
            //
            btExportReport.Cursor = Cursors.Hand;
            btExportReport.Enabled = false;
            btExportReport.FlatStyle = FlatStyle.Flat;
            btExportReport.Font = new Font("Segoe UI", 8.75F);
            btExportReport.Location = new Point(430, 0);
            btExportReport.Margin = new Padding(0);
            btExportReport.Name = "btExportReport";
            btExportReport.Size = new Size(96, 30);
            btExportReport.TabIndex = 3;
            btExportReport.Text = "Export .md...";
            btExportReport.UseVisualStyleBackColor = false;
            btExportReport.Click += btExportReport_Click;
            //
            // btClose
            //
            btClose.Cursor = Cursors.Hand;
            btClose.Dock = DockStyle.Right;
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btClose.Location = new Point(1076, 9);
            btClose.Name = "btClose";
            btClose.Size = new Size(92, 30);
            btClose.TabIndex = 1;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = false;
            btClose.Click += btClose_Click;
            //
            // DeepSearchForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 31, 35);
            ClientSize = new Size(1180, 740);
            Controls.Add(splitMain);
            Controls.Add(panBottom);
            Controls.Add(panTop);
            ForeColor = Color.WhiteSmoke;
            FormBorderStyle = FormBorderStyle.Sizable;
            KeyPreview = true;
            MinimumSize = new Size(880, 560);
            Name = "DeepSearchForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deep Search";
            FormClosing += DeepSearchForm_FormClosing;
            KeyDown += DeepSearchForm_KeyDown;
            Load += DeepSearchForm_Load;
            panTop.ResumeLayout(false);
            panQuery.ResumeLayout(false);
            panQuery.PerformLayout();
            panWarning.ResumeLayout(false);
            panStatus.ResumeLayout(false);
            panStatus.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            panLogHeader.ResumeLayout(false);
            tabResults.ResumeLayout(false);
            tabFinal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webFinalReport).EndInit();
            tabEvolving.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webEvolvingReport).EndInit();
            tabSources.ResumeLayout(false);
            splitSources.Panel1.ResumeLayout(false);
            splitSources.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitSources).EndInit();
            splitSources.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webSourceDetail).EndInit();
            tabPlan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webPlan).EndInit();
            panBottom.ResumeLayout(false);
            panBottom.PerformLayout();
            flowActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panTop = null!;
        private Panel panQuery = null!;
        private Label lblQuery = null!;
        private TextBox edQuery = null!;
        private Button btSearch = null!;
        private Button btCancel = null!;
        private Panel panWarning = null!;
        private Panel panWarningAccent = null!;
        private Label lblWarning = null!;
        private Button btOpenSettings = null!;
        private Panel panStatus = null!;
        private Panel panProgressTrack = null!;
        private Label lblStatus = null!;
        private Label lblStats = null!;
        private SplitContainer splitMain = null!;
        private Panel panLogHeader = null!;
        private Label lblLogHeader = null!;
        private ListView listProgress = null!;
        private ColumnHeader colTime = null!;
        private ColumnHeader colPhase = null!;
        private ColumnHeader colRound = null!;
        private ColumnHeader colMessage = null!;
        private Controls.ModernTabControl tabResults = null!;
        private TabPage tabFinal = null!;
        private Microsoft.Web.WebView2.WinForms.WebView2 webFinalReport = null!;
        private TabPage tabEvolving = null!;
        private Microsoft.Web.WebView2.WinForms.WebView2 webEvolvingReport = null!;
        private TabPage tabSources = null!;
        private SplitContainer splitSources = null!;
        private ListView listSources = null!;
        private ColumnHeader colSourceIndex = null!;
        private ColumnHeader colSourceTitle = null!;
        private ColumnHeader colSourceUrl = null!;
        private ColumnHeader colSourceSummary = null!;
        private Microsoft.Web.WebView2.WinForms.WebView2 webSourceDetail = null!;
        private TabPage tabPlan = null!;
        private Microsoft.Web.WebView2.WinForms.WebView2 webPlan = null!;
        private Panel panBottom = null!;
        private FlowLayoutPanel flowActions = null!;
        private Button btSaveMemory = null!;
        private Button btAddToChat = null!;
        private Button btCopyReport = null!;
        private Button btExportReport = null!;
        private Button btClose = null!;
    }
}
