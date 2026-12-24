namespace LetheChat.Forms
{
    partial class SettingsForm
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
            if (disposing && (components != null))
            {
                components.Dispose();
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            panel1 = new Panel();
            button1 = new Button();
            MainTab = new LetheChat.Controls.ModernTabControl();
            tabBackend = new TabPage();
            collapsibleGroupBox4 = new LetheChat.Controls.CollapsibleGroupBox();
            verticalStackPanel3 = new LetheChat.Controls.VerticalStackPanel();
            ckLlamaMMProj = new LetheChat.Controls.ModernCheckBox();
            ckLlamaJinja = new LetheChat.Controls.ModernCheckBox();
            ckLlamaMMap = new LetheChat.Controls.ModernCheckBox();
            ckLlamaMLock = new LetheChat.Controls.ModernCheckBox();
            ckLlamaKV = new LetheChat.Controls.ModernCheckBox();
            ckLlamaProps = new LetheChat.Controls.ModernCheckBox();
            verticalStackPanel2 = new LetheChat.Controls.VerticalStackPanel();
            panel2 = new Panel();
            cbLlamaKV = new LetheChat.Controls.ModernComboBox();
            label3 = new Label();
            panel10 = new Panel();
            numLlamaReasonBudget = new LetheChat.Controls.ModernNumericUpDown();
            label10 = new Label();
            panel12 = new Panel();
            cbLlamaReason = new LetheChat.Controls.ModernComboBox();
            label15 = new Label();
            panel11 = new Panel();
            cbLlamaFlash = new LetheChat.Controls.ModernComboBox();
            label14 = new Label();
            panel8 = new Panel();
            numLlamaContext = new LetheChat.Controls.ModernNumericUpDown();
            label9 = new Label();
            panel7 = new Panel();
            numLlamaLayers = new LetheChat.Controls.ModernNumericUpDown();
            label8 = new Label();
            panel6 = new Panel();
            numLlamaThreads = new LetheChat.Controls.ModernNumericUpDown();
            label7 = new Label();
            panel5 = new Panel();
            numLlamaPort = new LetheChat.Controls.ModernNumericUpDown();
            label6 = new Label();
            collapsibleGroupBox3 = new LetheChat.Controls.CollapsibleGroupBox();
            ckUseIkLlama = new LetheChat.Controls.ModernCheckBox();
            btModelFolders = new Button();
            btFindLlamaExe = new Button();
            edLlamaPath = new TextBox();
            label5 = new Label();
            ckManagedLlama = new LetheChat.Controls.ModernCheckBox();
            collapsibleGroupBox2 = new LetheChat.Controls.CollapsibleGroupBox();
            ck_backendbostoken = new LetheChat.Controls.ModernCheckBox();
            cbChatAllowPrefill = new LetheChat.Controls.ModernComboBox();
            label2 = new Label();
            panel3 = new Panel();
            cbParallel = new LetheChat.Controls.ModernComboBox();
            label1 = new Label();
            panel29 = new Panel();
            cbDefaultCompletion = new LetheChat.Controls.ModernComboBox();
            label4 = new Label();
            tabCore = new TabPage();
            collapsibleGroupBox16 = new LetheChat.Controls.CollapsibleGroupBox();
            panel31 = new Panel();
            numAFKDelay = new LetheChat.Controls.ModernNumericUpDown();
            label41 = new Label();
            collapsibleGroupBox10 = new LetheChat.Controls.CollapsibleGroupBox();
            panel28 = new Panel();
            numImageRes = new LetheChat.Controls.ModernNumericUpDown();
            label40 = new Label();
            panel14 = new Panel();
            num_ImgCount = new LetheChat.Controls.ModernNumericUpDown();
            label18 = new Label();
            panel9 = new Panel();
            num_imgEmbed = new LetheChat.Controls.ModernNumericUpDown();
            label19 = new Label();
            collapsibleGroupBox1 = new LetheChat.Controls.CollapsibleGroupBox();
            panel36 = new Panel();
            num_preservethinkingcount = new LetheChat.Controls.ModernNumericUpDown();
            label55 = new Label();
            ck_preservethinking = new LetheChat.Controls.ModernCheckBox();
            ckMergeSysMessages = new LetheChat.Controls.ModernCheckBox();
            ckForceInternalGram = new LetheChat.Controls.ModernCheckBox();
            ckNoPastInserts = new LetheChat.Controls.ModernCheckBox();
            ck_hallusafe = new LetheChat.Controls.ModernCheckBox();
            ck_sysrag = new LetheChat.Controls.ModernCheckBox();
            tabMemory = new TabPage();
            collapsibleGroupBox9 = new LetheChat.Controls.CollapsibleGroupBox();
            ckFactRoleplay = new LetheChat.Controls.ModernCheckBox();
            panel13 = new Panel();
            numFactSuper = new LetheChat.Controls.ModernNumericUpDown();
            label17 = new Label();
            panel15 = new Panel();
            numFactRetrieval = new LetheChat.Controls.ModernNumericUpDown();
            label16 = new Label();
            panel16 = new Panel();
            numFactDedup = new LetheChat.Controls.ModernNumericUpDown();
            label20 = new Label();
            panel17 = new Panel();
            numFactTokens = new LetheChat.Controls.ModernNumericUpDown();
            label21 = new Label();
            ckFactRetrieval = new LetheChat.Controls.ModernCheckBox();
            collapsibleGroupBox5 = new LetheChat.Controls.CollapsibleGroupBox();
            numWIEntries = new LetheChat.Controls.ModernNumericUpDown();
            label22 = new Label();
            ckThirdPerson = new LetheChat.Controls.ModernCheckBox();
            label23 = new Label();
            num_ragM = new LetheChat.Controls.ModernNumericUpDown();
            cb_ragheuristic = new LetheChat.Controls.ModernComboBox();
            label24 = new Label();
            num_ragcutoff = new LetheChat.Controls.ModernNumericUpDown();
            label25 = new Label();
            label26 = new Label();
            num_ragindex = new LetheChat.Controls.ModernNumericUpDown();
            num_ragmaxretrieve = new LetheChat.Controls.ModernNumericUpDown();
            label27 = new Label();
            collapsibleGroupBox6 = new LetheChat.Controls.CollapsibleGroupBox();
            ckDetailedSum = new LetheChat.Controls.ModernCheckBox();
            mck_cutmiddle = new LetheChat.Controls.ModernCheckBox();
            cb_pastsession = new LetheChat.Controls.ModernComboBox();
            label65 = new Label();
            panel35 = new Panel();
            num_longterm = new LetheChat.Controls.ModernNumericUpDown();
            label54 = new Label();
            panel18 = new Panel();
            num_memtokens = new LetheChat.Controls.ModernNumericUpDown();
            label32 = new Label();
            ck_sessionmemory = new LetheChat.Controls.ModernCheckBox();
            TabGroup = new TabPage();
            collapsibleGroupBox8 = new LetheChat.Controls.CollapsibleGroupBox();
            ckGroupThinkPrompt = new LetheChat.Controls.ModernCheckBox();
            ckGroupCommit = new LetheChat.Controls.ModernCheckBox();
            ckGroupAltern = new LetheChat.Controls.ModernCheckBox();
            cbGroupSessionStrategy = new LetheChat.Controls.ModernComboBox();
            label28 = new Label();
            panel19 = new Panel();
            numGroupQueue = new LetheChat.Controls.ModernNumericUpDown();
            label29 = new Label();
            ckGroupRouting = new LetheChat.Controls.ModernComboBox();
            label30 = new Label();
            tabWeb = new TabPage();
            collapsibleGroupBox19 = new LetheChat.Controls.CollapsibleGroupBox();
            panel34 = new Panel();
            numDeepSearchRuntime = new LetheChat.Controls.ModernNumericUpDown();
            label53 = new Label();
            panel33 = new Panel();
            numDeepSearchSynthesis = new LetheChat.Controls.ModernNumericUpDown();
            label52 = new Label();
            label50 = new Label();
            panel32 = new Panel();
            numDeepSearchSearchRound = new LetheChat.Controls.ModernNumericUpDown();
            label51 = new Label();
            numDeepSearchMaxRound = new LetheChat.Controls.ModernNumericUpDown();
            label49 = new Label();
            numDeepSearchMinRound = new LetheChat.Controls.ModernNumericUpDown();
            label48 = new Label();
            label47 = new Label();
            collapsibleGroupBox7 = new LetheChat.Controls.CollapsibleGroupBox();
            ck_alwayswebsearch = new LetheChat.Controls.ModernCheckBox();
            panel25 = new Panel();
            numWebSearchDetailedMaxLength = new LetheChat.Controls.ModernNumericUpDown();
            label39 = new Label();
            ck_searchextract = new LetheChat.Controls.ModernCheckBox();
            panel30 = new Panel();
            numWebResultPerSearch = new LetheChat.Controls.ModernNumericUpDown();
            label46 = new Label();
            panel20 = new Panel();
            ed_searchkey = new TextBox();
            label33 = new Label();
            panel21 = new Panel();
            cb_searchapi = new LetheChat.Controls.ModernComboBox();
            label34 = new Label();
            tabOutput = new TabPage();
            collapsibleGroupBox11 = new LetheChat.Controls.CollapsibleGroupBox();
            panel4 = new Panel();
            label13 = new Label();
            numEmojiBaseRemoval = new LetheChat.Controls.ModernNumericUpDown();
            label45 = new Label();
            numEmojiRemovalEscalation = new LetheChat.Controls.ModernNumericUpDown();
            ckEmojiRemoval = new LetheChat.Controls.ModernCheckBox();
            ckParenthesizeToItalic = new LetheChat.Controls.ModernCheckBox();
            ck_lastparaphfilter = new LetheChat.Controls.ModernCheckBox();
            ckDelStartSlop = new LetheChat.Controls.ModernCheckBox();
            ck_fixasterix = new LetheChat.Controls.ModernCheckBox();
            ck_oneparagraph = new LetheChat.Controls.ModernCheckBox();
            ck_remlastsentence = new LetheChat.Controls.ModernCheckBox();
            ck_unbold = new LetheChat.Controls.ModernCheckBox();
            ck_noquotes = new LetheChat.Controls.ModernCheckBox();
            ck_fixquotes = new LetheChat.Controls.ModernCheckBox();
            ck_noemphasisword = new LetheChat.Controls.ModernCheckBox();
            panel22 = new Panel();
            label62 = new Label();
            num_italicratio = new LetheChat.Controls.ModernNumericUpDown();
            label63 = new Label();
            num_removeitalicmaxword = new LetheChat.Controls.ModernNumericUpDown();
            ck_reduceitalic = new LetheChat.Controls.ModernCheckBox();
            panel23 = new Panel();
            ed_sloplist = new TextBox();
            label61 = new Label();
            num_antislopchance = new LetheChat.Controls.ModernNumericUpDown();
            ck_antislop = new LetheChat.Controls.ModernCheckBox();
            tabAudio = new TabPage();
            collapsibleGroupBox18 = new LetheChat.Controls.CollapsibleGroupBox();
            num_audiotimeout = new LetheChat.Controls.ModernNumericUpDown();
            label44 = new Label();
            num_audioSilenceThreshold = new LetheChat.Controls.ModernNumericUpDown();
            label38 = new Label();
            collapsibleGroupBox17 = new LetheChat.Controls.CollapsibleGroupBox();
            cb_audiomodel = new LetheChat.Controls.ModernComboBox();
            label12 = new Label();
            cb_audiolanguage = new LetheChat.Controls.ModernComboBox();
            label11 = new Label();
            ck_audiodynamic = new LetheChat.Controls.ModernCheckBox();
            ck_audioenabled = new LetheChat.Controls.ModernCheckBox();
            tabTools = new TabPage();
            edToolinfo = new TextBox();
            collapsibleGroupBox15 = new LetheChat.Controls.CollapsibleGroupBox();
            edToolInstruct = new TextBox();
            label56 = new Label();
            panel27 = new Panel();
            numToolMemory = new LetheChat.Controls.ModernNumericUpDown();
            label43 = new Label();
            panel26 = new Panel();
            numToolLimit = new LetheChat.Controls.ModernNumericUpDown();
            label42 = new Label();
            ckToolAlwaysAsk = new LetheChat.Controls.ModernCheckBox();
            ckAllowtools = new LetheChat.Controls.ModernCheckBox();
            collapsibleGroupBox14 = new LetheChat.Controls.CollapsibleGroupBox();
            btToolSettings = new Button();
            cklToolsets = new LetheChat.Controls.ModernCheckedListBox();
            tabApp = new TabPage();
            collapsibleGroupBox13 = new LetheChat.Controls.CollapsibleGroupBox();
            bt_chattosessions = new Button();
            bt_ImportSTChat = new Button();
            bt_importworld = new Button();
            collapsibleGroupBox12 = new LetheChat.Controls.CollapsibleGroupBox();
            mcbSkin = new LetheChat.Controls.ModernComboBox();
            ck_forcePW = new LetheChat.Controls.ModernCheckBox();
            ckShowHidden = new LetheChat.Controls.ModernCheckBox();
            num_msgcount = new LetheChat.Controls.ModernNumericUpDown();
            label31 = new Label();
            label35 = new Label();
            num_fontsize = new LetheChat.Controls.ModernNumericUpDown();
            label36 = new Label();
            panel24 = new Panel();
            cb_background = new LetheChat.Controls.ModernComboBox();
            label37 = new Label();
            tabSkills = new TabPage();
            collapsibleGroupBox23 = new LetheChat.Controls.CollapsibleGroupBox();
            lblSkillHint = new Label();
            bt_skillreload = new Button();
            bt_skillfolder = new Button();
            bt_skilleditor = new Button();
            collapsibleGroupBox22 = new LetheChat.Controls.CollapsibleGroupBox();
            panel52 = new Panel();
            numSkillMaxCount = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillMaxCount = new Label();
            panel51 = new Panel();
            numSkillMaxContent = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillMaxContent = new Label();
            ckSkillPlainDraft = new LetheChat.Controls.ModernCheckBox();
            ckSkillAllowWrites = new LetheChat.Controls.ModernCheckBox();
            collapsibleGroupBox21 = new LetheChat.Controls.CollapsibleGroupBox();
            panel56 = new Panel();
            numSkillCutoff = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillCutoff = new Label();
            ckSkillEmbeddings = new LetheChat.Controls.ModernCheckBox();
            panel55 = new Panel();
            numSkillAutoChars = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillAutoChars = new Label();
            panel54 = new Panel();
            numSkillAutoMax = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillAutoMax = new Label();
            ckSkillAutoSuggest = new LetheChat.Controls.ModernCheckBox();
            collapsibleGroupBox20 = new LetheChat.Controls.CollapsibleGroupBox();
            panel58 = new Panel();
            numSkillIndexDesc = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillIndexDesc = new Label();
            panel57 = new Panel();
            numSkillIndexMax = new LetheChat.Controls.ModernNumericUpDown();
            lblSkillIndexMax = new Label();
            MainButtonStack = new LetheChat.Controls.VerticalStackPanel();
            btApp = new Button();
            btOutput = new Button();
            btAudio = new Button();
            btSkills = new Button();
            btTools = new Button();
            btWeb = new Button();
            brGroup = new Button();
            btMemory = new Button();
            btCore = new Button();
            btBackend = new Button();
            HelptoolTip = new ToolTip(components);
            openFileDialog1 = new OpenFileDialog();
            panel1.SuspendLayout();
            MainTab.SuspendLayout();
            tabBackend.SuspendLayout();
            collapsibleGroupBox4.SuspendLayout();
            verticalStackPanel3.SuspendLayout();
            verticalStackPanel2.SuspendLayout();
            panel2.SuspendLayout();
            panel10.SuspendLayout();
            panel12.SuspendLayout();
            panel11.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            collapsibleGroupBox3.SuspendLayout();
            collapsibleGroupBox2.SuspendLayout();
            tabCore.SuspendLayout();
            collapsibleGroupBox16.SuspendLayout();
            panel31.SuspendLayout();
            collapsibleGroupBox10.SuspendLayout();
            panel28.SuspendLayout();
            panel14.SuspendLayout();
            panel9.SuspendLayout();
            collapsibleGroupBox1.SuspendLayout();
            panel36.SuspendLayout();
            tabMemory.SuspendLayout();
            collapsibleGroupBox9.SuspendLayout();
            panel13.SuspendLayout();
            panel15.SuspendLayout();
            panel16.SuspendLayout();
            panel17.SuspendLayout();
            collapsibleGroupBox5.SuspendLayout();
            collapsibleGroupBox6.SuspendLayout();
            panel35.SuspendLayout();
            panel18.SuspendLayout();
            TabGroup.SuspendLayout();
            collapsibleGroupBox8.SuspendLayout();
            panel19.SuspendLayout();
            tabWeb.SuspendLayout();
            collapsibleGroupBox19.SuspendLayout();
            panel34.SuspendLayout();
            panel33.SuspendLayout();
            panel32.SuspendLayout();
            collapsibleGroupBox7.SuspendLayout();
            panel25.SuspendLayout();
            panel30.SuspendLayout();
            panel20.SuspendLayout();
            tabOutput.SuspendLayout();
            collapsibleGroupBox11.SuspendLayout();
            panel4.SuspendLayout();
            panel22.SuspendLayout();
            panel23.SuspendLayout();
            tabAudio.SuspendLayout();
            collapsibleGroupBox18.SuspendLayout();
            collapsibleGroupBox17.SuspendLayout();
            tabTools.SuspendLayout();
            collapsibleGroupBox15.SuspendLayout();
            panel27.SuspendLayout();
            panel26.SuspendLayout();
            collapsibleGroupBox14.SuspendLayout();
            tabApp.SuspendLayout();
            collapsibleGroupBox13.SuspendLayout();
            collapsibleGroupBox12.SuspendLayout();
            tabSkills.SuspendLayout();
            collapsibleGroupBox23.SuspendLayout();
            collapsibleGroupBox22.SuspendLayout();
            panel52.SuspendLayout();
            panel51.SuspendLayout();
            collapsibleGroupBox21.SuspendLayout();
            panel56.SuspendLayout();
            panel55.SuspendLayout();
            panel54.SuspendLayout();
            collapsibleGroupBox20.SuspendLayout();
            panel58.SuspendLayout();
            panel57.SuspendLayout();
            MainButtonStack.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 524);
            panel1.Name = "panel1";
            panel1.Size = new Size(1026, 38);
            panel1.TabIndex = 32;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.DarkSeaGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(3, 6);
            button1.Name = "button1";
            button1.Size = new Size(1020, 27);
            button1.TabIndex = 2;
            button1.Tag = "no-theme";
            button1.Text = "Apply and Close";
            button1.UseVisualStyleBackColor = false;
            button1.Click += bt_Close_Click;
            // 
            // MainTab
            // 
            MainTab.Appearance = TabAppearance.Buttons;
            MainTab.Controls.Add(tabBackend);
            MainTab.Controls.Add(tabCore);
            MainTab.Controls.Add(tabMemory);
            MainTab.Controls.Add(TabGroup);
            MainTab.Controls.Add(tabWeb);
            MainTab.Controls.Add(tabOutput);
            MainTab.Controls.Add(tabAudio);
            MainTab.Controls.Add(tabTools);
            MainTab.Controls.Add(tabApp);
            MainTab.Controls.Add(tabSkills);
            MainTab.Dock = DockStyle.Fill;
            MainTab.Font = new Font("Segoe UI", 9F);
            MainTab.ItemSize = new Size(0, 36);
            MainTab.Location = new Point(228, 0);
            MainTab.Name = "MainTab";
            MainTab.SelectedIndex = 0;
            MainTab.ShowTabs = false;
            MainTab.Size = new Size(798, 524);
            MainTab.TabIndex = 33;
            // 
            // tabBackend
            // 
            tabBackend.BackColor = Color.FromArgb(37, 37, 37);
            tabBackend.Controls.Add(collapsibleGroupBox4);
            tabBackend.Controls.Add(collapsibleGroupBox3);
            tabBackend.Controls.Add(collapsibleGroupBox2);
            tabBackend.Font = new Font("Segoe UI", 9F);
            tabBackend.ForeColor = Color.FromArgb(230, 230, 230);
            tabBackend.Location = new Point(0, 0);
            tabBackend.Name = "tabBackend";
            tabBackend.Padding = new Padding(3);
            tabBackend.Size = new Size(798, 524);
            tabBackend.TabIndex = 0;
            tabBackend.Text = "Backend";
            // 
            // collapsibleGroupBox4
            // 
            collapsibleGroupBox4.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox4.CanCollapse = false;
            collapsibleGroupBox4.Controls.Add(verticalStackPanel3);
            collapsibleGroupBox4.Controls.Add(verticalStackPanel2);
            collapsibleGroupBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox4.Location = new Point(6, 200);
            collapsibleGroupBox4.Name = "collapsibleGroupBox4";
            collapsibleGroupBox4.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox4.Size = new Size(780, 318);
            collapsibleGroupBox4.TabIndex = 42;
            collapsibleGroupBox4.Text = "Managed Llama.cpp Default Settings";
            // 
            // verticalStackPanel3
            // 
            verticalStackPanel3.Controls.Add(ckLlamaMMProj);
            verticalStackPanel3.Controls.Add(ckLlamaJinja);
            verticalStackPanel3.Controls.Add(ckLlamaMMap);
            verticalStackPanel3.Controls.Add(ckLlamaMLock);
            verticalStackPanel3.Controls.Add(ckLlamaKV);
            verticalStackPanel3.Controls.Add(ckLlamaProps);
            verticalStackPanel3.Dock = DockStyle.Fill;
            verticalStackPanel3.Gap = 4;
            verticalStackPanel3.Location = new Point(329, 32);
            verticalStackPanel3.Name = "verticalStackPanel3";
            verticalStackPanel3.Padding = new Padding(4);
            verticalStackPanel3.Size = new Size(439, 276);
            verticalStackPanel3.TabIndex = 1;
            // 
            // ckLlamaMMProj
            // 
            ckLlamaMMProj.Dock = DockStyle.Top;
            ckLlamaMMProj.Font = new Font("Segoe UI", 9F);
            ckLlamaMMProj.Location = new Point(4, 154);
            ckLlamaMMProj.Name = "ckLlamaMMProj";
            ckLlamaMMProj.Size = new Size(431, 26);
            ckLlamaMMProj.TabIndex = 43;
            ckLlamaMMProj.Text = "Load MMProj file when available (image recognition)";
            ckLlamaMMProj.UseVisualStyleBackColor = true;
            // 
            // ckLlamaJinja
            // 
            ckLlamaJinja.Dock = DockStyle.Top;
            ckLlamaJinja.Font = new Font("Segoe UI", 9F);
            ckLlamaJinja.Location = new Point(4, 124);
            ckLlamaJinja.Name = "ckLlamaJinja";
            ckLlamaJinja.Size = new Size(431, 26);
            ckLlamaJinja.TabIndex = 42;
            ckLlamaJinja.Text = "Load custom Jinja file when available";
            ckLlamaJinja.UseVisualStyleBackColor = true;
            // 
            // ckLlamaMMap
            // 
            ckLlamaMMap.Dock = DockStyle.Top;
            ckLlamaMMap.Font = new Font("Segoe UI", 9F);
            ckLlamaMMap.Location = new Point(4, 94);
            ckLlamaMMap.Name = "ckLlamaMMap";
            ckLlamaMMap.Size = new Size(431, 26);
            ckLlamaMMap.TabIndex = 41;
            ckLlamaMMap.Text = "Memory Map";
            ckLlamaMMap.UseVisualStyleBackColor = true;
            // 
            // ckLlamaMLock
            // 
            ckLlamaMLock.Dock = DockStyle.Top;
            ckLlamaMLock.Font = new Font("Segoe UI", 9F);
            ckLlamaMLock.Location = new Point(4, 64);
            ckLlamaMLock.Name = "ckLlamaMLock";
            ckLlamaMLock.Size = new Size(431, 26);
            ckLlamaMLock.TabIndex = 40;
            ckLlamaMLock.Text = "Memory Lock";
            ckLlamaMLock.UseVisualStyleBackColor = true;
            // 
            // ckLlamaKV
            // 
            ckLlamaKV.Dock = DockStyle.Top;
            ckLlamaKV.Font = new Font("Segoe UI", 9F);
            ckLlamaKV.Location = new Point(4, 34);
            ckLlamaKV.Name = "ckLlamaKV";
            ckLlamaKV.Size = new Size(431, 26);
            ckLlamaKV.TabIndex = 38;
            ckLlamaKV.Text = "KV Cache in GPU's VRAM";
            ckLlamaKV.UseVisualStyleBackColor = true;
            // 
            // ckLlamaProps
            // 
            ckLlamaProps.Dock = DockStyle.Top;
            ckLlamaProps.Font = new Font("Segoe UI", 9F);
            ckLlamaProps.Location = new Point(4, 4);
            ckLlamaProps.Name = "ckLlamaProps";
            ckLlamaProps.Size = new Size(431, 26);
            ckLlamaProps.TabIndex = 37;
            ckLlamaProps.Text = "Enable Props";
            ckLlamaProps.UseVisualStyleBackColor = true;
            // 
            // verticalStackPanel2
            // 
            verticalStackPanel2.Controls.Add(panel2);
            verticalStackPanel2.Controls.Add(panel10);
            verticalStackPanel2.Controls.Add(panel12);
            verticalStackPanel2.Controls.Add(panel11);
            verticalStackPanel2.Controls.Add(panel8);
            verticalStackPanel2.Controls.Add(panel7);
            verticalStackPanel2.Controls.Add(panel6);
            verticalStackPanel2.Controls.Add(panel5);
            verticalStackPanel2.Dock = DockStyle.Left;
            verticalStackPanel2.Gap = 4;
            verticalStackPanel2.Location = new Point(12, 32);
            verticalStackPanel2.Margin = new Padding(0);
            verticalStackPanel2.Name = "verticalStackPanel2";
            verticalStackPanel2.Padding = new Padding(0, 6, 0, 6);
            verticalStackPanel2.Size = new Size(317, 276);
            verticalStackPanel2.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(cbLlamaKV);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 244);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(317, 30);
            panel2.TabIndex = 64;
            // 
            // cbLlamaKV
            // 
            cbLlamaKV.BackColor = Color.FromArgb(64, 64, 64);
            cbLlamaKV.DropDownHeight = 180;
            cbLlamaKV.Font = new Font("Segoe UI", 9F);
            cbLlamaKV.Items.AddRange(new object[] { "Full", "Q8_0", "Q5_0", "Q4_0" });
            cbLlamaKV.Location = new Point(189, 3);
            cbLlamaKV.MaxDropDownItems = 10;
            cbLlamaKV.Name = "cbLlamaKV";
            cbLlamaKV.Padding = new Padding(1);
            cbLlamaKV.Size = new Size(117, 24);
            cbLlamaKV.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(128, 15);
            label3.TabIndex = 28;
            label3.Text = "KV Cache Quantization";
            // 
            // panel10
            // 
            panel10.Controls.Add(numLlamaReasonBudget);
            panel10.Controls.Add(label10);
            panel10.Dock = DockStyle.Top;
            panel10.Location = new Point(0, 210);
            panel10.Margin = new Padding(0);
            panel10.Name = "panel10";
            panel10.Size = new Size(317, 30);
            panel10.TabIndex = 61;
            // 
            // numLlamaReasonBudget
            // 
            numLlamaReasonBudget.BackColor = Color.FromArgb(64, 64, 64);
            numLlamaReasonBudget.Font = new Font("Segoe UI", 9F);
            numLlamaReasonBudget.Location = new Point(189, 3);
            numLlamaReasonBudget.Maximum = new decimal(new int[] { 65000, 0, 0, 0 });
            numLlamaReasonBudget.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            numLlamaReasonBudget.Name = "numLlamaReasonBudget";
            numLlamaReasonBudget.Padding = new Padding(1);
            numLlamaReasonBudget.Size = new Size(117, 23);
            numLlamaReasonBudget.TabIndex = 27;
            numLlamaReasonBudget.Value = new decimal(new int[] { 1, 0, 0, int.MinValue });
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F);
            label10.Location = new Point(3, 8);
            label10.Name = "label10";
            label10.Size = new Size(103, 15);
            label10.TabIndex = 28;
            label10.Text = "Reasoning Budget";
            // 
            // panel12
            // 
            panel12.Controls.Add(cbLlamaReason);
            panel12.Controls.Add(label15);
            panel12.Dock = DockStyle.Top;
            panel12.Location = new Point(0, 176);
            panel12.Margin = new Padding(0);
            panel12.Name = "panel12";
            panel12.Size = new Size(317, 30);
            panel12.TabIndex = 63;
            // 
            // cbLlamaReason
            // 
            cbLlamaReason.BackColor = Color.FromArgb(64, 64, 64);
            cbLlamaReason.DropDownHeight = 180;
            cbLlamaReason.Font = new Font("Segoe UI", 9F);
            cbLlamaReason.Items.AddRange(new object[] { "Auto", "Allow", "Disallow" });
            cbLlamaReason.Location = new Point(189, 3);
            cbLlamaReason.MaxDropDownItems = 10;
            cbLlamaReason.Name = "cbLlamaReason";
            cbLlamaReason.Padding = new Padding(1);
            cbLlamaReason.Size = new Size(117, 24);
            cbLlamaReason.TabIndex = 29;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F);
            label15.Location = new Point(3, 8);
            label15.Name = "label15";
            label15.Size = new Size(62, 15);
            label15.TabIndex = 28;
            label15.Text = "Reasoning";
            // 
            // panel11
            // 
            panel11.Controls.Add(cbLlamaFlash);
            panel11.Controls.Add(label14);
            panel11.Dock = DockStyle.Top;
            panel11.Location = new Point(0, 142);
            panel11.Margin = new Padding(0);
            panel11.Name = "panel11";
            panel11.Size = new Size(317, 30);
            panel11.TabIndex = 62;
            // 
            // cbLlamaFlash
            // 
            cbLlamaFlash.BackColor = Color.FromArgb(64, 64, 64);
            cbLlamaFlash.DropDownHeight = 180;
            cbLlamaFlash.Font = new Font("Segoe UI", 9F);
            cbLlamaFlash.Items.AddRange(new object[] { "Auto", "Allow", "Disallow" });
            cbLlamaFlash.Location = new Point(189, 3);
            cbLlamaFlash.MaxDropDownItems = 10;
            cbLlamaFlash.Name = "cbLlamaFlash";
            cbLlamaFlash.Padding = new Padding(1);
            cbLlamaFlash.Size = new Size(117, 24);
            cbLlamaFlash.TabIndex = 29;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F);
            label14.Location = new Point(3, 8);
            label14.Name = "label14";
            label14.Size = new Size(87, 15);
            label14.TabIndex = 28;
            label14.Text = "Flash Attention";
            // 
            // panel8
            // 
            panel8.Controls.Add(numLlamaContext);
            panel8.Controls.Add(label9);
            panel8.Dock = DockStyle.Top;
            panel8.Location = new Point(0, 108);
            panel8.Margin = new Padding(0);
            panel8.Name = "panel8";
            panel8.Size = new Size(317, 30);
            panel8.TabIndex = 60;
            // 
            // numLlamaContext
            // 
            numLlamaContext.BackColor = Color.FromArgb(64, 64, 64);
            numLlamaContext.Font = new Font("Segoe UI", 9F);
            numLlamaContext.Increment = new decimal(new int[] { 512, 0, 0, 0 });
            numLlamaContext.Location = new Point(189, 3);
            numLlamaContext.Maximum = new decimal(new int[] { 10240000, 0, 0, 0 });
            numLlamaContext.Minimum = new decimal(new int[] { 512, 0, 0, 0 });
            numLlamaContext.Name = "numLlamaContext";
            numLlamaContext.Padding = new Padding(1);
            numLlamaContext.Size = new Size(117, 23);
            numLlamaContext.TabIndex = 27;
            numLlamaContext.Value = new decimal(new int[] { 16384, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F);
            label9.Location = new Point(3, 8);
            label9.Name = "label9";
            label9.Size = new Size(71, 15);
            label9.TabIndex = 28;
            label9.Text = "Context Size";
            // 
            // panel7
            // 
            panel7.Controls.Add(numLlamaLayers);
            panel7.Controls.Add(label8);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(0, 74);
            panel7.Margin = new Padding(0);
            panel7.Name = "panel7";
            panel7.Size = new Size(317, 30);
            panel7.TabIndex = 59;
            // 
            // numLlamaLayers
            // 
            numLlamaLayers.BackColor = Color.FromArgb(64, 64, 64);
            numLlamaLayers.Font = new Font("Segoe UI", 9F);
            numLlamaLayers.Location = new Point(189, 3);
            numLlamaLayers.Maximum = new decimal(new int[] { 65000, 0, 0, 0 });
            numLlamaLayers.Name = "numLlamaLayers";
            numLlamaLayers.Padding = new Padding(1);
            numLlamaLayers.Size = new Size(117, 23);
            numLlamaLayers.TabIndex = 27;
            numLlamaLayers.Value = new decimal(new int[] { 255, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.Location = new Point(3, 8);
            label8.Name = "label8";
            label8.Size = new Size(65, 15);
            label8.TabIndex = 28;
            label8.Text = "Gpu Layers";
            // 
            // panel6
            // 
            panel6.Controls.Add(numLlamaThreads);
            panel6.Controls.Add(label7);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 40);
            panel6.Margin = new Padding(0);
            panel6.Name = "panel6";
            panel6.Size = new Size(317, 30);
            panel6.TabIndex = 58;
            // 
            // numLlamaThreads
            // 
            numLlamaThreads.BackColor = Color.FromArgb(64, 64, 64);
            numLlamaThreads.Font = new Font("Segoe UI", 9F);
            numLlamaThreads.Location = new Point(189, 3);
            numLlamaThreads.Maximum = new decimal(new int[] { 65000, 0, 0, 0 });
            numLlamaThreads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLlamaThreads.Name = "numLlamaThreads";
            numLlamaThreads.Padding = new Padding(1);
            numLlamaThreads.Size = new Size(117, 23);
            numLlamaThreads.TabIndex = 27;
            numLlamaThreads.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.Location = new Point(3, 8);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 28;
            label7.Text = "Threads";
            // 
            // panel5
            // 
            panel5.Controls.Add(numLlamaPort);
            panel5.Controls.Add(label6);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 6);
            panel5.Margin = new Padding(0);
            panel5.Name = "panel5";
            panel5.Size = new Size(317, 30);
            panel5.TabIndex = 57;
            // 
            // numLlamaPort
            // 
            numLlamaPort.BackColor = Color.FromArgb(64, 64, 64);
            numLlamaPort.Font = new Font("Segoe UI", 9F);
            numLlamaPort.Location = new Point(189, 3);
            numLlamaPort.Maximum = new decimal(new int[] { 65000, 0, 0, 0 });
            numLlamaPort.Name = "numLlamaPort";
            numLlamaPort.Padding = new Padding(1);
            numLlamaPort.Size = new Size(117, 23);
            numLlamaPort.TabIndex = 27;
            numLlamaPort.Value = new decimal(new int[] { 8080, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(3, 8);
            label6.Name = "label6";
            label6.Size = new Size(94, 15);
            label6.TabIndex = 28;
            label6.Text = "Connection Port";
            // 
            // collapsibleGroupBox3
            // 
            collapsibleGroupBox3.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox3.CanCollapse = false;
            collapsibleGroupBox3.Controls.Add(ckUseIkLlama);
            collapsibleGroupBox3.Controls.Add(btModelFolders);
            collapsibleGroupBox3.Controls.Add(btFindLlamaExe);
            collapsibleGroupBox3.Controls.Add(edLlamaPath);
            collapsibleGroupBox3.Controls.Add(label5);
            collapsibleGroupBox3.Controls.Add(ckManagedLlama);
            collapsibleGroupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox3.Location = new Point(6, 6);
            collapsibleGroupBox3.Name = "collapsibleGroupBox3";
            collapsibleGroupBox3.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox3.Size = new Size(407, 188);
            collapsibleGroupBox3.TabIndex = 41;
            collapsibleGroupBox3.Text = "Managed Llama.cpp";
            // 
            // ckUseIkLlama
            // 
            ckUseIkLlama.Font = new Font("Segoe UI", 9F);
            ckUseIkLlama.Location = new Point(15, 115);
            ckUseIkLlama.Name = "ckUseIkLlama";
            ckUseIkLlama.Size = new Size(377, 26);
            ckUseIkLlama.TabIndex = 8;
            ckUseIkLlama.Text = "Using ik_llama.cpp instead of llama.cpp";
            ckUseIkLlama.UseVisualStyleBackColor = true;
            // 
            // btModelFolders
            // 
            btModelFolders.BackColor = Color.PaleGoldenrod;
            btModelFolders.FlatAppearance.BorderColor = Color.Black;
            btModelFolders.FlatStyle = FlatStyle.Flat;
            btModelFolders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btModelFolders.ForeColor = Color.Black;
            btModelFolders.Location = new Point(15, 148);
            btModelFolders.Name = "btModelFolders";
            btModelFolders.Size = new Size(377, 27);
            btModelFolders.TabIndex = 7;
            btModelFolders.Tag = "no-theme";
            btModelFolders.Text = "Select Models' Folders";
            btModelFolders.UseVisualStyleBackColor = false;
            btModelFolders.Click += btModelFolders_Click;
            // 
            // btFindLlamaExe
            // 
            btFindLlamaExe.BackColor = Color.PaleGoldenrod;
            btFindLlamaExe.FlatAppearance.BorderColor = Color.Black;
            btFindLlamaExe.FlatStyle = FlatStyle.Flat;
            btFindLlamaExe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btFindLlamaExe.ForeColor = Color.Black;
            btFindLlamaExe.Location = new Point(351, 87);
            btFindLlamaExe.Name = "btFindLlamaExe";
            btFindLlamaExe.Size = new Size(41, 23);
            btFindLlamaExe.TabIndex = 6;
            btFindLlamaExe.Tag = "no-theme";
            btFindLlamaExe.Text = "...";
            btFindLlamaExe.UseVisualStyleBackColor = false;
            btFindLlamaExe.Click += btFindLlamaExe_Click;
            // 
            // edLlamaPath
            // 
            edLlamaPath.Location = new Point(15, 87);
            edLlamaPath.Name = "edLlamaPath";
            edLlamaPath.Size = new Size(330, 23);
            edLlamaPath.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 69);
            label5.Name = "label5";
            label5.Size = new Size(146, 15);
            label5.TabIndex = 1;
            label5.Text = "Path to Llama-server.exe";
            // 
            // ckManagedLlama
            // 
            ckManagedLlama.Font = new Font("Segoe UI", 9F);
            ckManagedLlama.Location = new Point(15, 35);
            ckManagedLlama.Name = "ckManagedLlama";
            ckManagedLlama.Size = new Size(377, 26);
            ckManagedLlama.TabIndex = 0;
            ckManagedLlama.Text = "Allow Lethe Chat to manage Llama.cpp directly";
            ckManagedLlama.UseVisualStyleBackColor = true;
            // 
            // collapsibleGroupBox2
            // 
            collapsibleGroupBox2.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox2.CanCollapse = false;
            collapsibleGroupBox2.Controls.Add(ck_backendbostoken);
            collapsibleGroupBox2.Controls.Add(cbChatAllowPrefill);
            collapsibleGroupBox2.Controls.Add(label2);
            collapsibleGroupBox2.Controls.Add(panel3);
            collapsibleGroupBox2.Controls.Add(cbParallel);
            collapsibleGroupBox2.Controls.Add(label1);
            collapsibleGroupBox2.Controls.Add(panel29);
            collapsibleGroupBox2.Controls.Add(cbDefaultCompletion);
            collapsibleGroupBox2.Controls.Add(label4);
            collapsibleGroupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox2.Location = new Point(419, 6);
            collapsibleGroupBox2.Name = "collapsibleGroupBox2";
            collapsibleGroupBox2.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox2.Size = new Size(367, 188);
            collapsibleGroupBox2.TabIndex = 40;
            collapsibleGroupBox2.Text = "Backend-Compatibility Settings";
            // 
            // ck_backendbostoken
            // 
            ck_backendbostoken.Dock = DockStyle.Top;
            ck_backendbostoken.Font = new Font("Segoe UI", 9F);
            ck_backendbostoken.Location = new Point(12, 157);
            ck_backendbostoken.Name = "ck_backendbostoken";
            ck_backendbostoken.Size = new Size(343, 26);
            ck_backendbostoken.TabIndex = 62;
            ck_backendbostoken.Text = "Backend manages the BOS token";
            ck_backendbostoken.UseVisualStyleBackColor = true;
            // 
            // cbChatAllowPrefill
            // 
            cbChatAllowPrefill.BackColor = Color.FromArgb(64, 64, 64);
            cbChatAllowPrefill.Dock = DockStyle.Top;
            cbChatAllowPrefill.DropDownHeight = 180;
            cbChatAllowPrefill.Font = new Font("Segoe UI", 9F);
            cbChatAllowPrefill.Items.AddRange(new object[] { "Auto", "Allow", "Disallow" });
            cbChatAllowPrefill.Location = new Point(12, 133);
            cbChatAllowPrefill.MaxDropDownItems = 10;
            cbChatAllowPrefill.Name = "cbChatAllowPrefill";
            cbChatAllowPrefill.Padding = new Padding(1);
            cbChatAllowPrefill.Size = new Size(343, 24);
            cbChatAllowPrefill.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(12, 118);
            label2.Name = "label2";
            label2.Size = new Size(230, 15);
            label2.TabIndex = 3;
            label2.Text = "Chat Completion: Assistant Prefill Allowed";
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(12, 114);
            panel3.Margin = new Padding(8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(8);
            panel3.Size = new Size(343, 4);
            panel3.TabIndex = 57;
            // 
            // cbParallel
            // 
            cbParallel.BackColor = Color.FromArgb(64, 64, 64);
            cbParallel.Dock = DockStyle.Top;
            cbParallel.DropDownHeight = 180;
            cbParallel.Font = new Font("Segoe UI", 9F);
            cbParallel.Items.AddRange(new object[] { "Auto", "Allow", "Disallow" });
            cbParallel.Location = new Point(12, 90);
            cbParallel.MaxDropDownItems = 10;
            cbParallel.Name = "cbParallel";
            cbParallel.Padding = new Padding(1);
            cbParallel.Size = new Size(343, 24);
            cbParallel.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 1;
            label1.Text = "Parallel Tool Calling";
            // 
            // panel29
            // 
            panel29.Dock = DockStyle.Top;
            panel29.Location = new Point(12, 71);
            panel29.Margin = new Padding(8);
            panel29.Name = "panel29";
            panel29.Padding = new Padding(8);
            panel29.Size = new Size(343, 4);
            panel29.TabIndex = 61;
            // 
            // cbDefaultCompletion
            // 
            cbDefaultCompletion.BackColor = Color.FromArgb(64, 64, 64);
            cbDefaultCompletion.Dock = DockStyle.Top;
            cbDefaultCompletion.DropDownHeight = 180;
            cbDefaultCompletion.Font = new Font("Segoe UI", 9F);
            cbDefaultCompletion.Items.AddRange(new object[] { "Auto", "Allow", "Disallow" });
            cbDefaultCompletion.Location = new Point(12, 47);
            cbDefaultCompletion.MaxDropDownItems = 10;
            cbDefaultCompletion.Name = "cbDefaultCompletion";
            cbDefaultCompletion.Padding = new Padding(1);
            cbDefaultCompletion.Size = new Size(343, 24);
            cbDefaultCompletion.TabIndex = 60;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(12, 32);
            label4.Name = "label4";
            label4.Size = new Size(238, 15);
            label4.TabIndex = 59;
            label4.Text = "Favored Completion Mode (when available)";
            // 
            // tabCore
            // 
            tabCore.BackColor = Color.FromArgb(37, 37, 37);
            tabCore.Controls.Add(collapsibleGroupBox16);
            tabCore.Controls.Add(collapsibleGroupBox10);
            tabCore.Controls.Add(collapsibleGroupBox1);
            tabCore.Font = new Font("Segoe UI", 9F);
            tabCore.ForeColor = Color.FromArgb(230, 230, 230);
            tabCore.Location = new Point(0, 0);
            tabCore.Name = "tabCore";
            tabCore.Padding = new Padding(3);
            tabCore.Size = new Size(798, 524);
            tabCore.TabIndex = 1;
            tabCore.Text = "Core LLM";
            // 
            // collapsibleGroupBox16
            // 
            collapsibleGroupBox16.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox16.CanCollapse = false;
            collapsibleGroupBox16.Controls.Add(panel31);
            collapsibleGroupBox16.Font = new Font("Segoe UI", 9F);
            collapsibleGroupBox16.Location = new Point(6, 403);
            collapsibleGroupBox16.Name = "collapsibleGroupBox16";
            collapsibleGroupBox16.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox16.Size = new Size(780, 84);
            collapsibleGroupBox16.TabIndex = 43;
            collapsibleGroupBox16.Text = "Background Agent";
            // 
            // panel31
            // 
            panel31.Controls.Add(numAFKDelay);
            panel31.Controls.Add(label41);
            panel31.Dock = DockStyle.Top;
            panel31.Location = new Point(12, 32);
            panel31.Margin = new Padding(8);
            panel31.Name = "panel31";
            panel31.Padding = new Padding(8);
            panel31.Size = new Size(756, 36);
            panel31.TabIndex = 56;
            // 
            // numAFKDelay
            // 
            numAFKDelay.BackColor = Color.FromArgb(64, 64, 64);
            numAFKDelay.DecimalPlaces = 2;
            numAFKDelay.Font = new Font("Segoe UI", 9F);
            numAFKDelay.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numAFKDelay.Location = new Point(11, 6);
            numAFKDelay.Maximum = new decimal(new int[] { 1024, 0, 0, 0 });
            numAFKDelay.Minimum = new decimal(new int[] { 25, 0, 0, 131072 });
            numAFKDelay.Name = "numAFKDelay";
            numAFKDelay.Padding = new Padding(1);
            numAFKDelay.Size = new Size(117, 23);
            numAFKDelay.TabIndex = 27;
            numAFKDelay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Font = new Font("Segoe UI", 9F);
            label41.Location = new Point(134, 10);
            label41.Name = "label41";
            label41.Size = new Size(475, 15);
            label41.TabIndex = 28;
            label41.Text = "Hours the user has to be AFK before current character is allowed to run background tasks";
            // 
            // collapsibleGroupBox10
            // 
            collapsibleGroupBox10.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox10.CanCollapse = false;
            collapsibleGroupBox10.Controls.Add(panel28);
            collapsibleGroupBox10.Controls.Add(panel14);
            collapsibleGroupBox10.Controls.Add(panel9);
            collapsibleGroupBox10.Font = new Font("Segoe UI", 9F);
            collapsibleGroupBox10.Location = new Point(6, 249);
            collapsibleGroupBox10.Name = "collapsibleGroupBox10";
            collapsibleGroupBox10.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox10.Size = new Size(780, 148);
            collapsibleGroupBox10.TabIndex = 42;
            collapsibleGroupBox10.Text = "Image Processing";
            // 
            // panel28
            // 
            panel28.Controls.Add(numImageRes);
            panel28.Controls.Add(label40);
            panel28.Dock = DockStyle.Top;
            panel28.Location = new Point(12, 104);
            panel28.Margin = new Padding(8);
            panel28.Name = "panel28";
            panel28.Padding = new Padding(8);
            panel28.Size = new Size(756, 36);
            panel28.TabIndex = 60;
            // 
            // numImageRes
            // 
            numImageRes.BackColor = Color.FromArgb(64, 64, 64);
            numImageRes.Font = new Font("Segoe UI", 9F);
            numImageRes.Increment = new decimal(new int[] { 256, 0, 0, 0 });
            numImageRes.Location = new Point(11, 6);
            numImageRes.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numImageRes.Minimum = new decimal(new int[] { 256, 0, 0, 0 });
            numImageRes.Name = "numImageRes";
            numImageRes.Padding = new Padding(1);
            numImageRes.Size = new Size(117, 23);
            numImageRes.TabIndex = 27;
            numImageRes.Value = new decimal(new int[] { 1024, 0, 0, 0 });
            // 
            // label40
            // 
            label40.AutoSize = true;
            label40.Font = new Font("Segoe UI", 9F);
            label40.Location = new Point(134, 10);
            label40.Name = "label40";
            label40.Size = new Size(249, 15);
            label40.TabIndex = 28;
            label40.Text = "Max Image Resolution (1024 for most models)";
            // 
            // panel14
            // 
            panel14.Controls.Add(num_ImgCount);
            panel14.Controls.Add(label18);
            panel14.Dock = DockStyle.Top;
            panel14.Location = new Point(12, 68);
            panel14.Margin = new Padding(8);
            panel14.Name = "panel14";
            panel14.Padding = new Padding(8);
            panel14.Size = new Size(756, 36);
            panel14.TabIndex = 57;
            // 
            // num_ImgCount
            // 
            num_ImgCount.BackColor = Color.FromArgb(64, 64, 64);
            num_ImgCount.Font = new Font("Segoe UI", 9F);
            num_ImgCount.Location = new Point(11, 6);
            num_ImgCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            num_ImgCount.Name = "num_ImgCount";
            num_ImgCount.Padding = new Padding(1);
            num_ImgCount.Size = new Size(117, 23);
            num_ImgCount.TabIndex = 27;
            num_ImgCount.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F);
            label18.Location = new Point(134, 10);
            label18.Name = "label18";
            label18.Size = new Size(179, 15);
            label18.TabIndex = 28;
            label18.Text = "Max Images in prompt (0 = max)";
            // 
            // panel9
            // 
            panel9.Controls.Add(num_imgEmbed);
            panel9.Controls.Add(label19);
            panel9.Dock = DockStyle.Top;
            panel9.Location = new Point(12, 32);
            panel9.Margin = new Padding(8);
            panel9.Name = "panel9";
            panel9.Padding = new Padding(8);
            panel9.Size = new Size(756, 36);
            panel9.TabIndex = 56;
            // 
            // num_imgEmbed
            // 
            num_imgEmbed.BackColor = Color.FromArgb(64, 64, 64);
            num_imgEmbed.Font = new Font("Segoe UI", 9F);
            num_imgEmbed.Increment = new decimal(new int[] { 64, 0, 0, 0 });
            num_imgEmbed.Location = new Point(11, 6);
            num_imgEmbed.Maximum = new decimal(new int[] { 16384, 0, 0, 0 });
            num_imgEmbed.Minimum = new decimal(new int[] { 256, 0, 0, 0 });
            num_imgEmbed.Name = "num_imgEmbed";
            num_imgEmbed.Padding = new Padding(1);
            num_imgEmbed.Size = new Size(117, 23);
            num_imgEmbed.TabIndex = 27;
            num_imgEmbed.Value = new decimal(new int[] { 768, 0, 0, 0 });
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9F);
            label19.Location = new Point(134, 10);
            label19.Name = "label19";
            label19.Size = new Size(400, 15);
            label19.TabIndex = 28;
            label19.Text = "Image Embedding Size (will be autodetected in managed llama.cpp mode)";
            // 
            // collapsibleGroupBox1
            // 
            collapsibleGroupBox1.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox1.CanCollapse = false;
            collapsibleGroupBox1.Controls.Add(panel36);
            collapsibleGroupBox1.Controls.Add(ck_preservethinking);
            collapsibleGroupBox1.Controls.Add(ckMergeSysMessages);
            collapsibleGroupBox1.Controls.Add(ckForceInternalGram);
            collapsibleGroupBox1.Controls.Add(ckNoPastInserts);
            collapsibleGroupBox1.Controls.Add(ck_hallusafe);
            collapsibleGroupBox1.Controls.Add(ck_sysrag);
            collapsibleGroupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox1.Location = new Point(6, 6);
            collapsibleGroupBox1.Name = "collapsibleGroupBox1";
            collapsibleGroupBox1.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox1.Size = new Size(780, 235);
            collapsibleGroupBox1.TabIndex = 34;
            collapsibleGroupBox1.Text = "LLM Core Settings";
            // 
            // panel36
            // 
            panel36.Controls.Add(num_preservethinkingcount);
            panel36.Controls.Add(label55);
            panel36.Dock = DockStyle.Top;
            panel36.Location = new Point(12, 188);
            panel36.Margin = new Padding(8);
            panel36.Name = "panel36";
            panel36.Padding = new Padding(8);
            panel36.Size = new Size(756, 36);
            panel36.TabIndex = 58;
            // 
            // num_preservethinkingcount
            // 
            num_preservethinkingcount.BackColor = Color.FromArgb(64, 64, 64);
            num_preservethinkingcount.Font = new Font("Segoe UI", 9F);
            num_preservethinkingcount.Location = new Point(11, 6);
            num_preservethinkingcount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            num_preservethinkingcount.Name = "num_preservethinkingcount";
            num_preservethinkingcount.Padding = new Padding(1);
            num_preservethinkingcount.Size = new Size(117, 23);
            num_preservethinkingcount.TabIndex = 27;
            num_preservethinkingcount.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label55
            // 
            label55.AutoSize = true;
            label55.Font = new Font("Segoe UI", 9F);
            label55.Location = new Point(134, 10);
            label55.Name = "label55";
            label55.Size = new Size(260, 15);
            label55.TabIndex = 28;
            label55.Text = "Maximum preserved reasoning blocks (0 = max)";
            // 
            // ck_preservethinking
            // 
            ck_preservethinking.Dock = DockStyle.Top;
            ck_preservethinking.Font = new Font("Segoe UI", 9F);
            ck_preservethinking.Location = new Point(12, 162);
            ck_preservethinking.Name = "ck_preservethinking";
            ck_preservethinking.Size = new Size(756, 26);
            ck_preservethinking.TabIndex = 59;
            ck_preservethinking.Text = "Preserve past reasoning in chat completion mode for the models supporting it";
            ck_preservethinking.UseVisualStyleBackColor = true;
            // 
            // ckMergeSysMessages
            // 
            ckMergeSysMessages.Dock = DockStyle.Top;
            ckMergeSysMessages.Font = new Font("Segoe UI", 9F);
            ckMergeSysMessages.Location = new Point(12, 136);
            ckMergeSysMessages.Name = "ckMergeSysMessages";
            ckMergeSysMessages.Size = new Size(756, 26);
            ckMergeSysMessages.TabIndex = 40;
            ckMergeSysMessages.Text = "Merge system message into following user message";
            ckMergeSysMessages.UseVisualStyleBackColor = true;
            // 
            // ckForceInternalGram
            // 
            ckForceInternalGram.Dock = DockStyle.Top;
            ckForceInternalGram.Font = new Font("Segoe UI", 9F);
            ckForceInternalGram.Location = new Point(12, 110);
            ckForceInternalGram.Name = "ckForceInternalGram";
            ckForceInternalGram.Size = new Size(756, 26);
            ckForceInternalGram.TabIndex = 39;
            ckForceInternalGram.Text = "Use Internal library's structured output generator";
            ckForceInternalGram.UseVisualStyleBackColor = true;
            // 
            // ckNoPastInserts
            // 
            ckNoPastInserts.Dock = DockStyle.Top;
            ckNoPastInserts.Font = new Font("Segoe UI", 9F);
            ckNoPastInserts.Location = new Point(12, 84);
            ckNoPastInserts.Name = "ckNoPastInserts";
            ckNoPastInserts.Size = new Size(756, 26);
            ckNoPastInserts.TabIndex = 38;
            ckNoPastInserts.Text = "Never insert meta-data and memory when chatting in older session";
            ckNoPastInserts.UseVisualStyleBackColor = true;
            // 
            // ck_hallusafe
            // 
            ck_hallusafe.Dock = DockStyle.Top;
            ck_hallusafe.Font = new Font("Segoe UI", 9F);
            ck_hallusafe.Location = new Point(12, 58);
            ck_hallusafe.Name = "ck_hallusafe";
            ck_hallusafe.Size = new Size(756, 26);
            ck_hallusafe.TabIndex = 37;
            ck_hallusafe.Text = "System Prompt patch to reduce memory-related hallucinations";
            ck_hallusafe.UseVisualStyleBackColor = true;
            // 
            // ck_sysrag
            // 
            ck_sysrag.Dock = DockStyle.Top;
            ck_sysrag.Font = new Font("Segoe UI", 9F);
            ck_sysrag.Location = new Point(12, 32);
            ck_sysrag.Name = "ck_sysrag";
            ck_sysrag.Size = new Size(756, 26);
            ck_sysrag.TabIndex = 36;
            ck_sysrag.Text = "Move all memory inserts to the system prompt ";
            ck_sysrag.UseVisualStyleBackColor = true;
            // 
            // tabMemory
            // 
            tabMemory.BackColor = Color.FromArgb(37, 37, 37);
            tabMemory.Controls.Add(collapsibleGroupBox9);
            tabMemory.Controls.Add(collapsibleGroupBox5);
            tabMemory.Controls.Add(collapsibleGroupBox6);
            tabMemory.Font = new Font("Segoe UI", 9F);
            tabMemory.ForeColor = Color.FromArgb(230, 230, 230);
            tabMemory.Location = new Point(0, 0);
            tabMemory.Name = "tabMemory";
            tabMemory.Size = new Size(798, 524);
            tabMemory.TabIndex = 2;
            tabMemory.Text = "Memory Systems";
            // 
            // collapsibleGroupBox9
            // 
            collapsibleGroupBox9.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox9.CanCollapse = false;
            collapsibleGroupBox9.Controls.Add(ckFactRoleplay);
            collapsibleGroupBox9.Controls.Add(panel13);
            collapsibleGroupBox9.Controls.Add(panel15);
            collapsibleGroupBox9.Controls.Add(panel16);
            collapsibleGroupBox9.Controls.Add(panel17);
            collapsibleGroupBox9.Controls.Add(ckFactRetrieval);
            collapsibleGroupBox9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox9.Location = new Point(410, 6);
            collapsibleGroupBox9.Name = "collapsibleGroupBox9";
            collapsibleGroupBox9.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox9.Size = new Size(376, 235);
            collapsibleGroupBox9.TabIndex = 38;
            collapsibleGroupBox9.Text = "Fact-Based Retrieval";
            // 
            // ckFactRoleplay
            // 
            ckFactRoleplay.Dock = DockStyle.Top;
            ckFactRoleplay.Font = new Font("Segoe UI", 9F);
            ckFactRoleplay.Location = new Point(12, 199);
            ckFactRoleplay.Name = "ckFactRoleplay";
            ckFactRoleplay.Size = new Size(352, 26);
            ckFactRoleplay.TabIndex = 62;
            ckFactRoleplay.Text = "Allow Fact Retrieval for roleplay sessions";
            ckFactRoleplay.UseVisualStyleBackColor = true;
            // 
            // panel13
            // 
            panel13.Controls.Add(numFactSuper);
            panel13.Controls.Add(label17);
            panel13.Dock = DockStyle.Top;
            panel13.Location = new Point(12, 164);
            panel13.Margin = new Padding(8);
            panel13.Name = "panel13";
            panel13.Padding = new Padding(8);
            panel13.Size = new Size(352, 35);
            panel13.TabIndex = 61;
            // 
            // numFactSuper
            // 
            numFactSuper.AccessibleDescription = "";
            numFactSuper.BackColor = Color.FromArgb(64, 64, 64);
            numFactSuper.DecimalPlaces = 3;
            numFactSuper.Font = new Font("Segoe UI", 9F);
            numFactSuper.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactSuper.Location = new Point(11, 6);
            numFactSuper.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            numFactSuper.Minimum = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactSuper.Name = "numFactSuper";
            numFactSuper.Padding = new Padding(1);
            numFactSuper.Size = new Size(117, 23);
            numFactSuper.TabIndex = 59;
            numFactSuper.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F);
            label17.Location = new Point(142, 8);
            label17.Name = "label17";
            label17.Size = new Size(131, 15);
            label17.TabIndex = 60;
            label17.Text = "Supersession Threshold";
            // 
            // panel15
            // 
            panel15.Controls.Add(numFactRetrieval);
            panel15.Controls.Add(label16);
            panel15.Dock = DockStyle.Top;
            panel15.Location = new Point(12, 129);
            panel15.Margin = new Padding(8);
            panel15.Name = "panel15";
            panel15.Padding = new Padding(8);
            panel15.Size = new Size(352, 35);
            panel15.TabIndex = 60;
            // 
            // numFactRetrieval
            // 
            numFactRetrieval.AccessibleDescription = "";
            numFactRetrieval.BackColor = Color.FromArgb(64, 64, 64);
            numFactRetrieval.DecimalPlaces = 3;
            numFactRetrieval.Font = new Font("Segoe UI", 9F);
            numFactRetrieval.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactRetrieval.Location = new Point(11, 6);
            numFactRetrieval.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            numFactRetrieval.Minimum = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactRetrieval.Name = "numFactRetrieval";
            numFactRetrieval.Padding = new Padding(1);
            numFactRetrieval.Size = new Size(117, 23);
            numFactRetrieval.TabIndex = 59;
            numFactRetrieval.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9F);
            label16.Location = new Point(142, 8);
            label16.Name = "label16";
            label16.Size = new Size(108, 15);
            label16.TabIndex = 60;
            label16.Text = "Retrieval Threshold";
            // 
            // panel16
            // 
            panel16.Controls.Add(numFactDedup);
            panel16.Controls.Add(label20);
            panel16.Dock = DockStyle.Top;
            panel16.Location = new Point(12, 94);
            panel16.Margin = new Padding(8);
            panel16.Name = "panel16";
            panel16.Padding = new Padding(8);
            panel16.Size = new Size(352, 35);
            panel16.TabIndex = 59;
            // 
            // numFactDedup
            // 
            numFactDedup.AccessibleDescription = "";
            numFactDedup.BackColor = Color.FromArgb(64, 64, 64);
            numFactDedup.DecimalPlaces = 3;
            numFactDedup.Font = new Font("Segoe UI", 9F);
            numFactDedup.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactDedup.Location = new Point(11, 6);
            numFactDedup.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            numFactDedup.Minimum = new decimal(new int[] { 5, 0, 0, 196608 });
            numFactDedup.Name = "numFactDedup";
            numFactDedup.Padding = new Padding(1);
            numFactDedup.Size = new Size(117, 23);
            numFactDedup.TabIndex = 59;
            numFactDedup.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F);
            label20.Location = new Point(142, 8);
            label20.Name = "label20";
            label20.Size = new Size(137, 15);
            label20.TabIndex = 60;
            label20.Text = "Deduplication Threshold";
            // 
            // panel17
            // 
            panel17.Controls.Add(numFactTokens);
            panel17.Controls.Add(label21);
            panel17.Dock = DockStyle.Top;
            panel17.Location = new Point(12, 58);
            panel17.Margin = new Padding(8);
            panel17.Name = "panel17";
            panel17.Padding = new Padding(8);
            panel17.Size = new Size(352, 36);
            panel17.TabIndex = 56;
            // 
            // numFactTokens
            // 
            numFactTokens.BackColor = Color.FromArgb(64, 64, 64);
            numFactTokens.Font = new Font("Segoe UI", 9F);
            numFactTokens.Increment = new decimal(new int[] { 256, 0, 0, 0 });
            numFactTokens.Location = new Point(11, 6);
            numFactTokens.Maximum = new decimal(new int[] { 128000, 0, 0, 0 });
            numFactTokens.Minimum = new decimal(new int[] { 256, 0, 0, 0 });
            numFactTokens.Name = "numFactTokens";
            numFactTokens.Padding = new Padding(1);
            numFactTokens.Size = new Size(117, 23);
            numFactTokens.TabIndex = 27;
            numFactTokens.Value = new decimal(new int[] { 2048, 0, 0, 0 });
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9F);
            label21.Location = new Point(142, 8);
            label21.Name = "label21";
            label21.Size = new Size(126, 15);
            label21.TabIndex = 28;
            label21.Text = "Fact Tokens (0 disable)";
            // 
            // ckFactRetrieval
            // 
            ckFactRetrieval.Dock = DockStyle.Top;
            ckFactRetrieval.Font = new Font("Segoe UI", 9F);
            ckFactRetrieval.Location = new Point(12, 32);
            ckFactRetrieval.Name = "ckFactRetrieval";
            ckFactRetrieval.Size = new Size(352, 26);
            ckFactRetrieval.TabIndex = 24;
            ckFactRetrieval.Text = "Fact Retrieval Enabled";
            ckFactRetrieval.UseVisualStyleBackColor = true;
            // 
            // collapsibleGroupBox5
            // 
            collapsibleGroupBox5.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox5.CanCollapse = false;
            collapsibleGroupBox5.Controls.Add(numWIEntries);
            collapsibleGroupBox5.Controls.Add(label22);
            collapsibleGroupBox5.Controls.Add(ckThirdPerson);
            collapsibleGroupBox5.Controls.Add(label23);
            collapsibleGroupBox5.Controls.Add(num_ragM);
            collapsibleGroupBox5.Controls.Add(cb_ragheuristic);
            collapsibleGroupBox5.Controls.Add(label24);
            collapsibleGroupBox5.Controls.Add(num_ragcutoff);
            collapsibleGroupBox5.Controls.Add(label25);
            collapsibleGroupBox5.Controls.Add(label26);
            collapsibleGroupBox5.Controls.Add(num_ragindex);
            collapsibleGroupBox5.Controls.Add(num_ragmaxretrieve);
            collapsibleGroupBox5.Controls.Add(label27);
            collapsibleGroupBox5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox5.Location = new Point(6, 249);
            collapsibleGroupBox5.Name = "collapsibleGroupBox5";
            collapsibleGroupBox5.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox5.Size = new Size(398, 207);
            collapsibleGroupBox5.TabIndex = 37;
            collapsibleGroupBox5.Text = "Retrieval Augmented Generation";
            // 
            // numWIEntries
            // 
            numWIEntries.BackColor = Color.FromArgb(64, 64, 64);
            numWIEntries.Font = new Font("Segoe UI", 9F);
            numWIEntries.Location = new Point(169, 147);
            numWIEntries.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numWIEntries.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWIEntries.Name = "numWIEntries";
            numWIEntries.Padding = new Padding(1);
            numWIEntries.Size = new Size(137, 23);
            numWIEntries.TabIndex = 39;
            numWIEntries.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9F);
            label22.Location = new Point(169, 129);
            label22.Name = "label22";
            label22.Size = new Size(168, 15);
            label22.TabIndex = 40;
            label22.Text = "Max keyword-triggered entries";
            // 
            // ckThirdPerson
            // 
            ckThirdPerson.Dock = DockStyle.Bottom;
            ckThirdPerson.Font = new Font("Segoe UI", 9F);
            ckThirdPerson.Location = new Point(12, 171);
            ckThirdPerson.Name = "ckThirdPerson";
            ckThirdPerson.Size = new Size(374, 26);
            ckThirdPerson.TabIndex = 38;
            ckThirdPerson.Text = "Convert queries to 3rd person";
            ckThirdPerson.UseVisualStyleBackColor = true;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9F);
            label23.Location = new Point(15, 41);
            label23.Name = "label23";
            label23.Size = new Size(125, 15);
            label23.TabIndex = 4;
            label23.Text = "RAG Heuristic Method";
            // 
            // num_ragM
            // 
            num_ragM.BackColor = Color.FromArgb(64, 64, 64);
            num_ragM.Font = new Font("Segoe UI", 9F);
            num_ragM.Location = new Point(12, 147);
            num_ragM.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            num_ragM.Name = "num_ragM";
            num_ragM.Padding = new Padding(1);
            num_ragM.Size = new Size(147, 23);
            num_ragM.TabIndex = 30;
            num_ragM.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // cb_ragheuristic
            // 
            cb_ragheuristic.BackColor = Color.FromArgb(64, 64, 64);
            cb_ragheuristic.DropDownHeight = 180;
            cb_ragheuristic.Font = new Font("Segoe UI", 9F);
            cb_ragheuristic.Items.AddRange(new object[] { "Simple", "Heuristic", "Exact" });
            cb_ragheuristic.Location = new Point(12, 59);
            cb_ragheuristic.MaxDropDownItems = 10;
            cb_ragheuristic.Name = "cb_ragheuristic";
            cb_ragheuristic.Padding = new Padding(1);
            cb_ragheuristic.Size = new Size(147, 23);
            cb_ragheuristic.TabIndex = 3;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 9F);
            label24.Location = new Point(15, 129);
            label24.Name = "label24";
            label24.Size = new Size(49, 15);
            label24.TabIndex = 29;
            label24.Text = "M Value";
            // 
            // num_ragcutoff
            // 
            num_ragcutoff.BackColor = Color.FromArgb(64, 64, 64);
            num_ragcutoff.DecimalPlaces = 3;
            num_ragcutoff.Font = new Font("Segoe UI", 9F);
            num_ragcutoff.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            num_ragcutoff.Location = new Point(12, 103);
            num_ragcutoff.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            num_ragcutoff.Minimum = new decimal(new int[] { 5, 0, 0, 196608 });
            num_ragcutoff.Name = "num_ragcutoff";
            num_ragcutoff.Padding = new Padding(1);
            num_ragcutoff.Size = new Size(147, 23);
            num_ragcutoff.TabIndex = 23;
            num_ragcutoff.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 9F);
            label25.Location = new Point(169, 41);
            label25.Name = "label25";
            label25.Size = new Size(152, 15);
            label25.TabIndex = 28;
            label25.Text = "Placement Depth (sessions)";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 9F);
            label26.Location = new Point(15, 85);
            label26.Name = "label26";
            label26.Size = new Size(123, 15);
            label26.TabIndex = 24;
            label26.Text = "Distance cut-off point";
            // 
            // num_ragindex
            // 
            num_ragindex.BackColor = Color.FromArgb(64, 64, 64);
            num_ragindex.Font = new Font("Segoe UI", 9F);
            num_ragindex.Location = new Point(169, 59);
            num_ragindex.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            num_ragindex.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            num_ragindex.Name = "num_ragindex";
            num_ragindex.Padding = new Padding(1);
            num_ragindex.Size = new Size(137, 23);
            num_ragindex.TabIndex = 27;
            num_ragindex.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // num_ragmaxretrieve
            // 
            num_ragmaxretrieve.BackColor = Color.FromArgb(64, 64, 64);
            num_ragmaxretrieve.Font = new Font("Segoe UI", 9F);
            num_ragmaxretrieve.Location = new Point(169, 103);
            num_ragmaxretrieve.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            num_ragmaxretrieve.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            num_ragmaxretrieve.Name = "num_ragmaxretrieve";
            num_ragmaxretrieve.Padding = new Padding(1);
            num_ragmaxretrieve.Size = new Size(137, 23);
            num_ragmaxretrieve.TabIndex = 25;
            num_ragmaxretrieve.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9F);
            label27.Location = new Point(169, 85);
            label27.Name = "label27";
            label27.Size = new Size(103, 15);
            label27.TabIndex = 26;
            label27.Text = "Max vector entries";
            // 
            // collapsibleGroupBox6
            // 
            collapsibleGroupBox6.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox6.CanCollapse = false;
            collapsibleGroupBox6.Controls.Add(ckDetailedSum);
            collapsibleGroupBox6.Controls.Add(mck_cutmiddle);
            collapsibleGroupBox6.Controls.Add(cb_pastsession);
            collapsibleGroupBox6.Controls.Add(label65);
            collapsibleGroupBox6.Controls.Add(panel35);
            collapsibleGroupBox6.Controls.Add(panel18);
            collapsibleGroupBox6.Controls.Add(ck_sessionmemory);
            collapsibleGroupBox6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox6.Location = new Point(6, 6);
            collapsibleGroupBox6.Name = "collapsibleGroupBox6";
            collapsibleGroupBox6.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox6.Size = new Size(398, 235);
            collapsibleGroupBox6.TabIndex = 36;
            collapsibleGroupBox6.Text = "Session Memory System";
            // 
            // ckDetailedSum
            // 
            ckDetailedSum.Dock = DockStyle.Top;
            ckDetailedSum.Font = new Font("Segoe UI", 9F);
            ckDetailedSum.Location = new Point(12, 199);
            ckDetailedSum.Name = "ckDetailedSum";
            ckDetailedSum.Size = new Size(374, 26);
            ckDetailedSum.TabIndex = 57;
            ckDetailedSum.Text = "Use Detailed Summaries";
            ckDetailedSum.UseVisualStyleBackColor = true;
            // 
            // mck_cutmiddle
            // 
            mck_cutmiddle.Dock = DockStyle.Top;
            mck_cutmiddle.Font = new Font("Segoe UI", 9F);
            mck_cutmiddle.Location = new Point(12, 173);
            mck_cutmiddle.Name = "mck_cutmiddle";
            mck_cutmiddle.Size = new Size(374, 26);
            mck_cutmiddle.TabIndex = 35;
            mck_cutmiddle.Text = "Middle-cut text overflow during summarization";
            mck_cutmiddle.UseVisualStyleBackColor = true;
            // 
            // cb_pastsession
            // 
            cb_pastsession.BackColor = Color.FromArgb(64, 64, 64);
            cb_pastsession.Dock = DockStyle.Top;
            cb_pastsession.DropDownHeight = 180;
            cb_pastsession.Font = new Font("Segoe UI", 9F);
            cb_pastsession.Items.AddRange(new object[] { "Current session only", "Fit as much as possible, including previous sessions" });
            cb_pastsession.Location = new Point(12, 150);
            cb_pastsession.MaxDropDownItems = 10;
            cb_pastsession.Name = "cb_pastsession";
            cb_pastsession.Padding = new Padding(1);
            cb_pastsession.Size = new Size(374, 23);
            cb_pastsession.TabIndex = 33;
            // 
            // label65
            // 
            label65.Dock = DockStyle.Top;
            label65.Font = new Font("Segoe UI", 9F);
            label65.Location = new Point(12, 130);
            label65.Name = "label65";
            label65.Size = new Size(374, 20);
            label65.TabIndex = 34;
            label65.Text = "Handling of chat history";
            label65.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel35
            // 
            panel35.Controls.Add(num_longterm);
            panel35.Controls.Add(label54);
            panel35.Dock = DockStyle.Top;
            panel35.Location = new Point(12, 94);
            panel35.Margin = new Padding(8);
            panel35.Name = "panel35";
            panel35.Padding = new Padding(8);
            panel35.Size = new Size(374, 36);
            panel35.TabIndex = 58;
            // 
            // num_longterm
            // 
            num_longterm.BackColor = Color.FromArgb(64, 64, 64);
            num_longterm.Font = new Font("Segoe UI", 9F);
            num_longterm.Increment = new decimal(new int[] { 256, 0, 0, 0 });
            num_longterm.Location = new Point(11, 6);
            num_longterm.Maximum = new decimal(new int[] { 128000, 0, 0, 0 });
            num_longterm.Name = "num_longterm";
            num_longterm.Padding = new Padding(1);
            num_longterm.Size = new Size(117, 23);
            num_longterm.TabIndex = 27;
            num_longterm.Value = new decimal(new int[] { 2048, 0, 0, 0 });
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Font = new Font("Segoe UI", 9F);
            label54.Location = new Point(134, 10);
            label54.Name = "label54";
            label54.Size = new Size(165, 15);
            label54.TabIndex = 28;
            label54.Text = "Tokens for long term memory";
            // 
            // panel18
            // 
            panel18.Controls.Add(num_memtokens);
            panel18.Controls.Add(label32);
            panel18.Dock = DockStyle.Top;
            panel18.Location = new Point(12, 58);
            panel18.Margin = new Padding(8);
            panel18.Name = "panel18";
            panel18.Padding = new Padding(8);
            panel18.Size = new Size(374, 36);
            panel18.TabIndex = 56;
            // 
            // num_memtokens
            // 
            num_memtokens.BackColor = Color.FromArgb(64, 64, 64);
            num_memtokens.Font = new Font("Segoe UI", 9F);
            num_memtokens.Increment = new decimal(new int[] { 256, 0, 0, 0 });
            num_memtokens.Location = new Point(11, 6);
            num_memtokens.Maximum = new decimal(new int[] { 128000, 0, 0, 0 });
            num_memtokens.Minimum = new decimal(new int[] { 256, 0, 0, 0 });
            num_memtokens.Name = "num_memtokens";
            num_memtokens.Padding = new Padding(1);
            num_memtokens.Size = new Size(117, 23);
            num_memtokens.TabIndex = 27;
            num_memtokens.Value = new decimal(new int[] { 2048, 0, 0, 0 });
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 9F);
            label32.Location = new Point(134, 8);
            label32.Name = "label32";
            label32.Size = new Size(146, 15);
            label32.TabIndex = 28;
            label32.Text = "Tokens for recent chatlogs";
            // 
            // ck_sessionmemory
            // 
            ck_sessionmemory.Dock = DockStyle.Top;
            ck_sessionmemory.Font = new Font("Segoe UI", 9F);
            ck_sessionmemory.Location = new Point(12, 32);
            ck_sessionmemory.Name = "ck_sessionmemory";
            ck_sessionmemory.Size = new Size(374, 26);
            ck_sessionmemory.TabIndex = 24;
            ck_sessionmemory.Text = "Add summaries of past sessions";
            ck_sessionmemory.UseVisualStyleBackColor = true;
            // 
            // TabGroup
            // 
            TabGroup.BackColor = Color.FromArgb(37, 37, 37);
            TabGroup.Controls.Add(collapsibleGroupBox8);
            TabGroup.Font = new Font("Segoe UI", 9F);
            TabGroup.ForeColor = Color.FromArgb(230, 230, 230);
            TabGroup.Location = new Point(0, 0);
            TabGroup.Name = "TabGroup";
            TabGroup.Size = new Size(798, 524);
            TabGroup.TabIndex = 3;
            TabGroup.Text = "Group Chat";
            // 
            // collapsibleGroupBox8
            // 
            collapsibleGroupBox8.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox8.CanCollapse = false;
            collapsibleGroupBox8.Controls.Add(ckGroupThinkPrompt);
            collapsibleGroupBox8.Controls.Add(ckGroupCommit);
            collapsibleGroupBox8.Controls.Add(ckGroupAltern);
            collapsibleGroupBox8.Controls.Add(cbGroupSessionStrategy);
            collapsibleGroupBox8.Controls.Add(label28);
            collapsibleGroupBox8.Controls.Add(panel19);
            collapsibleGroupBox8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox8.Location = new Point(6, 6);
            collapsibleGroupBox8.Name = "collapsibleGroupBox8";
            collapsibleGroupBox8.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox8.Size = new Size(780, 225);
            collapsibleGroupBox8.TabIndex = 2;
            collapsibleGroupBox8.Text = "Group Chat";
            // 
            // ckGroupThinkPrompt
            // 
            ckGroupThinkPrompt.Dock = DockStyle.Top;
            ckGroupThinkPrompt.Font = new Font("Segoe UI", 9F);
            ckGroupThinkPrompt.Location = new Point(12, 183);
            ckGroupThinkPrompt.Name = "ckGroupThinkPrompt";
            ckGroupThinkPrompt.Size = new Size(756, 26);
            ckGroupThinkPrompt.TabIndex = 63;
            ckGroupThinkPrompt.Text = "Attempt to set who is talking in thinking block";
            ckGroupThinkPrompt.UseVisualStyleBackColor = true;
            // 
            // ckGroupCommit
            // 
            ckGroupCommit.Dock = DockStyle.Top;
            ckGroupCommit.Font = new Font("Segoe UI", 9F);
            ckGroupCommit.Location = new Point(12, 157);
            ckGroupCommit.Name = "ckGroupCommit";
            ckGroupCommit.Size = new Size(756, 26);
            ckGroupCommit.TabIndex = 62;
            ckGroupCommit.Text = "Save Sessions to secondary characters too";
            ckGroupCommit.UseVisualStyleBackColor = true;
            // 
            // ckGroupAltern
            // 
            ckGroupAltern.Dock = DockStyle.Top;
            ckGroupAltern.Font = new Font("Segoe UI", 9F);
            ckGroupAltern.Location = new Point(12, 131);
            ckGroupAltern.Name = "ckGroupAltern";
            ckGroupAltern.Size = new Size(756, 26);
            ckGroupAltern.TabIndex = 61;
            ckGroupAltern.Text = "Forced message role alternance";
            ckGroupAltern.UseVisualStyleBackColor = true;
            // 
            // cbGroupSessionStrategy
            // 
            cbGroupSessionStrategy.BackColor = Color.FromArgb(64, 64, 64);
            cbGroupSessionStrategy.Dock = DockStyle.Top;
            cbGroupSessionStrategy.DropDownHeight = 180;
            cbGroupSessionStrategy.Font = new Font("Segoe UI", 9F);
            cbGroupSessionStrategy.Location = new Point(12, 108);
            cbGroupSessionStrategy.MaxDropDownItems = 10;
            cbGroupSessionStrategy.Name = "cbGroupSessionStrategy";
            cbGroupSessionStrategy.Padding = new Padding(1);
            cbGroupSessionStrategy.Size = new Size(756, 23);
            cbGroupSessionStrategy.TabIndex = 59;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Dock = DockStyle.Top;
            label28.Font = new Font("Segoe UI", 9F);
            label28.Location = new Point(12, 93);
            label28.Name = "label28";
            label28.Size = new Size(117, 15);
            label28.TabIndex = 60;
            label28.Text = "Past Session Strategy";
            // 
            // panel19
            // 
            panel19.Controls.Add(numGroupQueue);
            panel19.Controls.Add(label29);
            panel19.Controls.Add(ckGroupRouting);
            panel19.Controls.Add(label30);
            panel19.Dock = DockStyle.Top;
            panel19.Location = new Point(12, 32);
            panel19.Margin = new Padding(8);
            panel19.Name = "panel19";
            panel19.Padding = new Padding(8);
            panel19.Size = new Size(756, 61);
            panel19.TabIndex = 55;
            // 
            // numGroupQueue
            // 
            numGroupQueue.BackColor = Color.FromArgb(64, 64, 64);
            numGroupQueue.Font = new Font("Segoe UI", 9F);
            numGroupQueue.Location = new Point(239, 26);
            numGroupQueue.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numGroupQueue.Name = "numGroupQueue";
            numGroupQueue.Padding = new Padding(1);
            numGroupQueue.Size = new Size(88, 23);
            numGroupQueue.TabIndex = 58;
            numGroupQueue.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 9F);
            label29.Location = new Point(239, 8);
            label29.Name = "label29";
            label29.Size = new Size(88, 15);
            label29.TabIndex = 59;
            label29.Text = "Max Bot Queue";
            // 
            // ckGroupRouting
            // 
            ckGroupRouting.BackColor = Color.FromArgb(64, 64, 64);
            ckGroupRouting.DropDownHeight = 180;
            ckGroupRouting.Font = new Font("Segoe UI", 9F);
            ckGroupRouting.Location = new Point(0, 26);
            ckGroupRouting.MaxDropDownItems = 10;
            ckGroupRouting.Name = "ckGroupRouting";
            ckGroupRouting.Padding = new Padding(1);
            ckGroupRouting.Size = new Size(219, 23);
            ckGroupRouting.TabIndex = 43;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI", 9F);
            label30.Location = new Point(0, 8);
            label30.Name = "label30";
            label30.Size = new Size(95, 15);
            label30.TabIndex = 44;
            label30.Text = "Routing Strategy";
            // 
            // tabWeb
            // 
            tabWeb.BackColor = Color.FromArgb(37, 37, 37);
            tabWeb.Controls.Add(collapsibleGroupBox19);
            tabWeb.Controls.Add(collapsibleGroupBox7);
            tabWeb.Font = new Font("Segoe UI", 9F);
            tabWeb.ForeColor = Color.FromArgb(230, 230, 230);
            tabWeb.Location = new Point(0, 0);
            tabWeb.Name = "tabWeb";
            tabWeb.Size = new Size(798, 524);
            tabWeb.TabIndex = 4;
            tabWeb.Text = "Web";
            // 
            // collapsibleGroupBox19
            // 
            collapsibleGroupBox19.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox19.CanCollapse = false;
            collapsibleGroupBox19.Controls.Add(panel34);
            collapsibleGroupBox19.Controls.Add(panel33);
            collapsibleGroupBox19.Controls.Add(label50);
            collapsibleGroupBox19.Controls.Add(panel32);
            collapsibleGroupBox19.Controls.Add(label47);
            collapsibleGroupBox19.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox19.Location = new Point(6, 284);
            collapsibleGroupBox19.Name = "collapsibleGroupBox19";
            collapsibleGroupBox19.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox19.Size = new Size(780, 186);
            collapsibleGroupBox19.TabIndex = 2;
            collapsibleGroupBox19.Text = "Deep Research";
            // 
            // panel34
            // 
            panel34.Controls.Add(numDeepSearchRuntime);
            panel34.Controls.Add(label53);
            panel34.Dock = DockStyle.Top;
            panel34.Location = new Point(12, 134);
            panel34.Margin = new Padding(8);
            panel34.Name = "panel34";
            panel34.Padding = new Padding(8);
            panel34.Size = new Size(756, 36);
            panel34.TabIndex = 62;
            // 
            // numDeepSearchRuntime
            // 
            numDeepSearchRuntime.BackColor = Color.FromArgb(64, 64, 64);
            numDeepSearchRuntime.Font = new Font("Segoe UI", 9F);
            numDeepSearchRuntime.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numDeepSearchRuntime.Location = new Point(11, 6);
            numDeepSearchRuntime.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numDeepSearchRuntime.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numDeepSearchRuntime.Name = "numDeepSearchRuntime";
            numDeepSearchRuntime.Padding = new Padding(1);
            numDeepSearchRuntime.Size = new Size(117, 23);
            numDeepSearchRuntime.TabIndex = 27;
            numDeepSearchRuntime.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label53
            // 
            label53.AutoSize = true;
            label53.Font = new Font("Segoe UI", 9F);
            label53.Location = new Point(142, 10);
            label53.Name = "label53";
            label53.Size = new Size(323, 15);
            label53.TabIndex = 28;
            label53.Text = "Maximum total runtime for a research execution in minutes.";
            // 
            // panel33
            // 
            panel33.Controls.Add(numDeepSearchSynthesis);
            panel33.Controls.Add(label52);
            panel33.Dock = DockStyle.Top;
            panel33.Location = new Point(12, 98);
            panel33.Margin = new Padding(8);
            panel33.Name = "panel33";
            panel33.Padding = new Padding(8);
            panel33.Size = new Size(756, 36);
            panel33.TabIndex = 61;
            // 
            // numDeepSearchSynthesis
            // 
            numDeepSearchSynthesis.BackColor = Color.FromArgb(64, 64, 64);
            numDeepSearchSynthesis.Font = new Font("Segoe UI", 9F);
            numDeepSearchSynthesis.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numDeepSearchSynthesis.Location = new Point(11, 6);
            numDeepSearchSynthesis.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numDeepSearchSynthesis.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            numDeepSearchSynthesis.Name = "numDeepSearchSynthesis";
            numDeepSearchSynthesis.Padding = new Padding(1);
            numDeepSearchSynthesis.Size = new Size(117, 23);
            numDeepSearchSynthesis.TabIndex = 27;
            numDeepSearchSynthesis.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // label52
            // 
            label52.AutoSize = true;
            label52.Font = new Font("Segoe UI", 9F);
            label52.Location = new Point(142, 10);
            label52.Name = "label52";
            label52.Size = new Size(512, 15);
            label52.TabIndex = 28;
            label52.Text = "Synthesis window: Maximum number of findings to send into the synthesis prompt each round.";
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Dock = DockStyle.Top;
            label50.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label50.Location = new Point(12, 83);
            label50.Name = "label50";
            label50.Size = new Size(51, 15);
            label50.TabIndex = 60;
            label50.Text = "General";
            // 
            // panel32
            // 
            panel32.Controls.Add(numDeepSearchSearchRound);
            panel32.Controls.Add(label51);
            panel32.Controls.Add(numDeepSearchMaxRound);
            panel32.Controls.Add(label49);
            panel32.Controls.Add(numDeepSearchMinRound);
            panel32.Controls.Add(label48);
            panel32.Dock = DockStyle.Top;
            panel32.Location = new Point(12, 47);
            panel32.Margin = new Padding(8);
            panel32.Name = "panel32";
            panel32.Padding = new Padding(8);
            panel32.Size = new Size(756, 36);
            panel32.TabIndex = 59;
            // 
            // numDeepSearchSearchRound
            // 
            numDeepSearchSearchRound.BackColor = Color.FromArgb(64, 64, 64);
            numDeepSearchSearchRound.Font = new Font("Segoe UI", 9F);
            numDeepSearchSearchRound.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numDeepSearchSearchRound.Location = new Point(497, 6);
            numDeepSearchSearchRound.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDeepSearchSearchRound.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDeepSearchSearchRound.Name = "numDeepSearchSearchRound";
            numDeepSearchSearchRound.Padding = new Padding(1);
            numDeepSearchSearchRound.Size = new Size(80, 23);
            numDeepSearchSearchRound.TabIndex = 31;
            numDeepSearchSearchRound.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label51
            // 
            label51.AutoSize = true;
            label51.Font = new Font("Segoe UI", 9F);
            label51.Location = new Point(583, 10);
            label51.Name = "label51";
            label51.Size = new Size(125, 15);
            label51.TabIndex = 32;
            label51.Text = "Max queries per round";
            // 
            // numDeepSearchMaxRound
            // 
            numDeepSearchMaxRound.BackColor = Color.FromArgb(64, 64, 64);
            numDeepSearchMaxRound.Font = new Font("Segoe UI", 9F);
            numDeepSearchMaxRound.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numDeepSearchMaxRound.Location = new Point(243, 6);
            numDeepSearchMaxRound.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDeepSearchMaxRound.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numDeepSearchMaxRound.Name = "numDeepSearchMaxRound";
            numDeepSearchMaxRound.Padding = new Padding(1);
            numDeepSearchMaxRound.Size = new Size(80, 23);
            numDeepSearchMaxRound.TabIndex = 29;
            numDeepSearchMaxRound.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Font = new Font("Segoe UI", 9F);
            label49.Location = new Point(329, 10);
            label49.Name = "label49";
            label49.Size = new Size(104, 15);
            label49.TabIndex = 30;
            label49.Text = "Maximum Rounds";
            // 
            // numDeepSearchMinRound
            // 
            numDeepSearchMinRound.BackColor = Color.FromArgb(64, 64, 64);
            numDeepSearchMinRound.Font = new Font("Segoe UI", 9F);
            numDeepSearchMinRound.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numDeepSearchMinRound.Location = new Point(11, 6);
            numDeepSearchMinRound.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numDeepSearchMinRound.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDeepSearchMinRound.Name = "numDeepSearchMinRound";
            numDeepSearchMinRound.Padding = new Padding(1);
            numDeepSearchMinRound.Size = new Size(80, 23);
            numDeepSearchMinRound.TabIndex = 27;
            numDeepSearchMinRound.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Font = new Font("Segoe UI", 9F);
            label48.Location = new Point(97, 10);
            label48.Name = "label48";
            label48.Size = new Size(103, 15);
            label48.TabIndex = 28;
            label48.Text = "Minimum Rounds";
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Dock = DockStyle.Top;
            label47.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label47.Location = new Point(12, 32);
            label47.Name = "label47";
            label47.Size = new Size(102, 15);
            label47.TabIndex = 38;
            label47.Text = "Research Rounds";
            // 
            // collapsibleGroupBox7
            // 
            collapsibleGroupBox7.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox7.CanCollapse = false;
            collapsibleGroupBox7.Controls.Add(ck_alwayswebsearch);
            collapsibleGroupBox7.Controls.Add(panel25);
            collapsibleGroupBox7.Controls.Add(ck_searchextract);
            collapsibleGroupBox7.Controls.Add(panel30);
            collapsibleGroupBox7.Controls.Add(panel20);
            collapsibleGroupBox7.Controls.Add(label33);
            collapsibleGroupBox7.Controls.Add(panel21);
            collapsibleGroupBox7.Controls.Add(cb_searchapi);
            collapsibleGroupBox7.Controls.Add(label34);
            collapsibleGroupBox7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox7.Location = new Point(6, 6);
            collapsibleGroupBox7.Name = "collapsibleGroupBox7";
            collapsibleGroupBox7.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox7.Size = new Size(780, 270);
            collapsibleGroupBox7.TabIndex = 1;
            collapsibleGroupBox7.Text = "Web Search API";
            // 
            // ck_alwayswebsearch
            // 
            ck_alwayswebsearch.Dock = DockStyle.Top;
            ck_alwayswebsearch.Font = new Font("Segoe UI", 9F);
            ck_alwayswebsearch.Location = new Point(12, 234);
            ck_alwayswebsearch.Name = "ck_alwayswebsearch";
            ck_alwayswebsearch.Size = new Size(756, 26);
            ck_alwayswebsearch.TabIndex = 35;
            ck_alwayswebsearch.Text = "Always attempt web search (slow)";
            ck_alwayswebsearch.UseVisualStyleBackColor = true;
            // 
            // panel25
            // 
            panel25.Controls.Add(numWebSearchDetailedMaxLength);
            panel25.Controls.Add(label39);
            panel25.Dock = DockStyle.Top;
            panel25.Location = new Point(12, 198);
            panel25.Margin = new Padding(8);
            panel25.Name = "panel25";
            panel25.Padding = new Padding(8);
            panel25.Size = new Size(756, 36);
            panel25.TabIndex = 57;
            // 
            // numWebSearchDetailedMaxLength
            // 
            numWebSearchDetailedMaxLength.BackColor = Color.FromArgb(64, 64, 64);
            numWebSearchDetailedMaxLength.Font = new Font("Segoe UI", 9F);
            numWebSearchDetailedMaxLength.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numWebSearchDetailedMaxLength.Location = new Point(11, 6);
            numWebSearchDetailedMaxLength.Maximum = new decimal(new int[] { 8192, 0, 0, 0 });
            numWebSearchDetailedMaxLength.Minimum = new decimal(new int[] { 512, 0, 0, 0 });
            numWebSearchDetailedMaxLength.Name = "numWebSearchDetailedMaxLength";
            numWebSearchDetailedMaxLength.Padding = new Padding(1);
            numWebSearchDetailedMaxLength.Size = new Size(117, 23);
            numWebSearchDetailedMaxLength.TabIndex = 27;
            numWebSearchDetailedMaxLength.Value = new decimal(new int[] { 768, 0, 0, 0 });
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Font = new Font("Segoe UI", 9F);
            label39.Location = new Point(134, 10);
            label39.Name = "label39";
            label39.Size = new Size(273, 15);
            label39.TabIndex = 28;
            label39.Text = "Limit website content to this amount of characters";
            // 
            // ck_searchextract
            // 
            ck_searchextract.Dock = DockStyle.Top;
            ck_searchextract.Font = new Font("Segoe UI", 9F);
            ck_searchextract.Location = new Point(12, 172);
            ck_searchextract.Name = "ck_searchextract";
            ck_searchextract.Size = new Size(756, 26);
            ck_searchextract.TabIndex = 40;
            ck_searchextract.Text = "Extract web results' content whenever possible.";
            ck_searchextract.UseVisualStyleBackColor = true;
            // 
            // panel30
            // 
            panel30.Controls.Add(numWebResultPerSearch);
            panel30.Controls.Add(label46);
            panel30.Dock = DockStyle.Top;
            panel30.Location = new Point(12, 136);
            panel30.Margin = new Padding(8);
            panel30.Name = "panel30";
            panel30.Padding = new Padding(8);
            panel30.Size = new Size(756, 36);
            panel30.TabIndex = 58;
            // 
            // numWebResultPerSearch
            // 
            numWebResultPerSearch.BackColor = Color.FromArgb(64, 64, 64);
            numWebResultPerSearch.Font = new Font("Segoe UI", 9F);
            numWebResultPerSearch.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numWebResultPerSearch.Location = new Point(11, 6);
            numWebResultPerSearch.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numWebResultPerSearch.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWebResultPerSearch.Name = "numWebResultPerSearch";
            numWebResultPerSearch.Padding = new Padding(1);
            numWebResultPerSearch.Size = new Size(117, 23);
            numWebResultPerSearch.TabIndex = 27;
            numWebResultPerSearch.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Font = new Font("Segoe UI", 9F);
            label46.Location = new Point(134, 10);
            label46.Name = "label46";
            label46.Size = new Size(247, 15);
            label46.TabIndex = 28;
            label46.Text = "Retrieve those first results on each web query.";
            // 
            // panel20
            // 
            panel20.Controls.Add(ed_searchkey);
            panel20.Dock = DockStyle.Top;
            panel20.Location = new Point(12, 95);
            panel20.Margin = new Padding(8);
            panel20.Name = "panel20";
            panel20.Padding = new Padding(8);
            panel20.Size = new Size(756, 41);
            panel20.TabIndex = 52;
            // 
            // ed_searchkey
            // 
            ed_searchkey.Location = new Point(11, 8);
            ed_searchkey.Name = "ed_searchkey";
            ed_searchkey.PasswordChar = '*';
            ed_searchkey.Size = new Size(734, 23);
            ed_searchkey.TabIndex = 0;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Dock = DockStyle.Top;
            label33.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label33.Location = new Point(12, 80);
            label33.Name = "label33";
            label33.Size = new Size(127, 15);
            label33.TabIndex = 39;
            label33.Text = "Brave Search API Key";
            // 
            // panel21
            // 
            panel21.Dock = DockStyle.Top;
            panel21.Location = new Point(12, 70);
            panel21.Margin = new Padding(8);
            panel21.Name = "panel21";
            panel21.Padding = new Padding(8);
            panel21.Size = new Size(756, 10);
            panel21.TabIndex = 51;
            // 
            // cb_searchapi
            // 
            cb_searchapi.BackColor = Color.FromArgb(64, 64, 64);
            cb_searchapi.Dock = DockStyle.Top;
            cb_searchapi.DropDownHeight = 180;
            cb_searchapi.Font = new Font("Segoe UI", 9F);
            cb_searchapi.Items.AddRange(new object[] { "DuckDuckGo", "Brave Search" });
            cb_searchapi.Location = new Point(12, 47);
            cb_searchapi.MaxDropDownItems = 10;
            cb_searchapi.Name = "cb_searchapi";
            cb_searchapi.Padding = new Padding(1);
            cb_searchapi.Size = new Size(756, 23);
            cb_searchapi.TabIndex = 36;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Dock = DockStyle.Top;
            label34.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label34.Location = new Point(12, 32);
            label34.Name = "label34";
            label34.Size = new Size(67, 15);
            label34.TabIndex = 37;
            label34.Text = "Search API";
            // 
            // tabOutput
            // 
            tabOutput.BackColor = Color.FromArgb(37, 37, 37);
            tabOutput.Controls.Add(collapsibleGroupBox11);
            tabOutput.Font = new Font("Segoe UI", 9F);
            tabOutput.ForeColor = Color.FromArgb(230, 230, 230);
            tabOutput.Location = new Point(0, 0);
            tabOutput.Name = "tabOutput";
            tabOutput.Size = new Size(798, 524);
            tabOutput.TabIndex = 5;
            tabOutput.Text = "Output";
            // 
            // collapsibleGroupBox11
            // 
            collapsibleGroupBox11.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox11.CanCollapse = false;
            collapsibleGroupBox11.Controls.Add(panel4);
            collapsibleGroupBox11.Controls.Add(ckEmojiRemoval);
            collapsibleGroupBox11.Controls.Add(ckParenthesizeToItalic);
            collapsibleGroupBox11.Controls.Add(ck_lastparaphfilter);
            collapsibleGroupBox11.Controls.Add(ckDelStartSlop);
            collapsibleGroupBox11.Controls.Add(ck_fixasterix);
            collapsibleGroupBox11.Controls.Add(ck_oneparagraph);
            collapsibleGroupBox11.Controls.Add(ck_remlastsentence);
            collapsibleGroupBox11.Controls.Add(ck_unbold);
            collapsibleGroupBox11.Controls.Add(ck_noquotes);
            collapsibleGroupBox11.Controls.Add(ck_fixquotes);
            collapsibleGroupBox11.Controls.Add(ck_noemphasisword);
            collapsibleGroupBox11.Controls.Add(panel22);
            collapsibleGroupBox11.Controls.Add(ck_reduceitalic);
            collapsibleGroupBox11.Controls.Add(panel23);
            collapsibleGroupBox11.Controls.Add(ck_antislop);
            collapsibleGroupBox11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox11.Location = new Point(6, 6);
            collapsibleGroupBox11.Name = "collapsibleGroupBox11";
            collapsibleGroupBox11.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox11.Size = new Size(780, 515);
            collapsibleGroupBox11.TabIndex = 1;
            collapsibleGroupBox11.Text = "Output Formatting";
            // 
            // panel4
            // 
            panel4.Controls.Add(label13);
            panel4.Controls.Add(numEmojiBaseRemoval);
            panel4.Controls.Add(label45);
            panel4.Controls.Add(numEmojiRemovalEscalation);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(12, 471);
            panel4.Margin = new Padding(8);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(8);
            panel4.Size = new Size(756, 38);
            panel4.TabIndex = 60;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F);
            label13.Location = new Point(11, 12);
            label13.Name = "label13";
            label13.Size = new Size(72, 15);
            label13.TabIndex = 36;
            label13.Text = "Base chance";
            // 
            // numEmojiBaseRemoval
            // 
            numEmojiBaseRemoval.BackColor = Color.FromArgb(64, 64, 64);
            numEmojiBaseRemoval.CausesValidation = false;
            numEmojiBaseRemoval.DecimalPlaces = 2;
            numEmojiBaseRemoval.Font = new Font("Segoe UI", 9F);
            numEmojiBaseRemoval.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numEmojiBaseRemoval.Location = new Point(113, 9);
            numEmojiBaseRemoval.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numEmojiBaseRemoval.Name = "numEmojiBaseRemoval";
            numEmojiBaseRemoval.Padding = new Padding(1);
            numEmojiBaseRemoval.Size = new Size(67, 23);
            numEmojiBaseRemoval.TabIndex = 35;
            numEmojiBaseRemoval.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Segoe UI", 9F);
            label45.Location = new Point(186, 13);
            label45.Name = "label45";
            label45.Size = new Size(60, 15);
            label45.TabIndex = 39;
            label45.Text = "Escalation";
            // 
            // numEmojiRemovalEscalation
            // 
            numEmojiRemovalEscalation.BackColor = Color.FromArgb(64, 64, 64);
            numEmojiRemovalEscalation.CausesValidation = false;
            numEmojiRemovalEscalation.DecimalPlaces = 2;
            numEmojiRemovalEscalation.Font = new Font("Segoe UI", 9F);
            numEmojiRemovalEscalation.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numEmojiRemovalEscalation.Location = new Point(257, 9);
            numEmojiRemovalEscalation.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numEmojiRemovalEscalation.Name = "numEmojiRemovalEscalation";
            numEmojiRemovalEscalation.Padding = new Padding(1);
            numEmojiRemovalEscalation.Size = new Size(67, 23);
            numEmojiRemovalEscalation.TabIndex = 40;
            numEmojiRemovalEscalation.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ckEmojiRemoval
            // 
            ckEmojiRemoval.Dock = DockStyle.Top;
            ckEmojiRemoval.Font = new Font("Segoe UI", 9F);
            ckEmojiRemoval.Location = new Point(12, 445);
            ckEmojiRemoval.Name = "ckEmojiRemoval";
            ckEmojiRemoval.Size = new Size(756, 26);
            ckEmojiRemoval.TabIndex = 59;
            ckEmojiRemoval.Text = "Remove emoji spam";
            ckEmojiRemoval.UseVisualStyleBackColor = true;
            // 
            // ckParenthesizeToItalic
            // 
            ckParenthesizeToItalic.Dock = DockStyle.Top;
            ckParenthesizeToItalic.Font = new Font("Segoe UI", 9F);
            ckParenthesizeToItalic.Location = new Point(12, 419);
            ckParenthesizeToItalic.Name = "ckParenthesizeToItalic";
            ckParenthesizeToItalic.Size = new Size(756, 26);
            ckParenthesizeToItalic.TabIndex = 58;
            ckParenthesizeToItalic.Text = "Turn parenthesizes into italic text";
            ckParenthesizeToItalic.UseVisualStyleBackColor = true;
            // 
            // ck_lastparaphfilter
            // 
            ck_lastparaphfilter.Dock = DockStyle.Top;
            ck_lastparaphfilter.Font = new Font("Segoe UI", 9F);
            ck_lastparaphfilter.Location = new Point(12, 393);
            ck_lastparaphfilter.Name = "ck_lastparaphfilter";
            ck_lastparaphfilter.Size = new Size(756, 26);
            ck_lastparaphfilter.TabIndex = 41;
            ck_lastparaphfilter.Text = "Delete meaningless last paragraph when it doesn't feel useful";
            ck_lastparaphfilter.UseVisualStyleBackColor = true;
            // 
            // ckDelStartSlop
            // 
            ckDelStartSlop.Dock = DockStyle.Top;
            ckDelStartSlop.Font = new Font("Segoe UI", 9F);
            ckDelStartSlop.Location = new Point(12, 367);
            ckDelStartSlop.Name = "ckDelStartSlop";
            ckDelStartSlop.Size = new Size(756, 26);
            ckDelStartSlop.TabIndex = 57;
            ckDelStartSlop.Text = "Delete starting slop (Removes \"Oh, X\" pattern and extremely short *italic* text at the start)";
            ckDelStartSlop.UseVisualStyleBackColor = true;
            // 
            // ck_fixasterix
            // 
            ck_fixasterix.Dock = DockStyle.Top;
            ck_fixasterix.Font = new Font("Segoe UI", 9F);
            ck_fixasterix.Location = new Point(12, 341);
            ck_fixasterix.Name = "ck_fixasterix";
            ck_fixasterix.Size = new Size(756, 26);
            ck_fixasterix.TabIndex = 0;
            ck_fixasterix.Text = "Attempt to fix missing asterisks (don't use unless your model has issues with asterisks)";
            ck_fixasterix.UseVisualStyleBackColor = true;
            // 
            // ck_oneparagraph
            // 
            ck_oneparagraph.Dock = DockStyle.Top;
            ck_oneparagraph.Font = new Font("Segoe UI", 9F);
            ck_oneparagraph.Location = new Point(12, 315);
            ck_oneparagraph.Name = "ck_oneparagraph";
            ck_oneparagraph.Size = new Size(756, 26);
            ck_oneparagraph.TabIndex = 38;
            ck_oneparagraph.Text = "Stop generation at first paragraph";
            ck_oneparagraph.UseVisualStyleBackColor = true;
            // 
            // ck_remlastsentence
            // 
            ck_remlastsentence.Dock = DockStyle.Top;
            ck_remlastsentence.Font = new Font("Segoe UI", 9F);
            ck_remlastsentence.Location = new Point(12, 289);
            ck_remlastsentence.Name = "ck_remlastsentence";
            ck_remlastsentence.Size = new Size(756, 26);
            ck_remlastsentence.TabIndex = 37;
            ck_remlastsentence.Text = "If output > length, remove unfinished sentence";
            ck_remlastsentence.UseVisualStyleBackColor = true;
            // 
            // ck_unbold
            // 
            ck_unbold.Dock = DockStyle.Top;
            ck_unbold.Font = new Font("Segoe UI", 9F);
            ck_unbold.Location = new Point(12, 263);
            ck_unbold.Name = "ck_unbold";
            ck_unbold.Size = new Size(756, 26);
            ck_unbold.TabIndex = 30;
            ck_unbold.Text = "Don't bold text (any text in bold turned back to regular)";
            ck_unbold.UseVisualStyleBackColor = true;
            // 
            // ck_noquotes
            // 
            ck_noquotes.Dock = DockStyle.Top;
            ck_noquotes.Font = new Font("Segoe UI", 9F);
            ck_noquotes.Location = new Point(12, 237);
            ck_noquotes.Name = "ck_noquotes";
            ck_noquotes.Size = new Size(756, 26);
            ck_noquotes.TabIndex = 31;
            ck_noquotes.Text = "Don't use quotes (quotation marks will be removed)";
            ck_noquotes.UseVisualStyleBackColor = true;
            // 
            // ck_fixquotes
            // 
            ck_fixquotes.Dock = DockStyle.Top;
            ck_fixquotes.Font = new Font("Segoe UI", 9F);
            ck_fixquotes.Location = new Point(12, 211);
            ck_fixquotes.Name = "ck_fixquotes";
            ck_fixquotes.Size = new Size(756, 26);
            ck_fixquotes.TabIndex = 32;
            ck_fixquotes.Text = "Fix quoted text (useful for QwQ / R1 models)";
            ck_fixquotes.UseVisualStyleBackColor = true;
            // 
            // ck_noemphasisword
            // 
            ck_noemphasisword.Dock = DockStyle.Top;
            ck_noemphasisword.Font = new Font("Segoe UI", 9F);
            ck_noemphasisword.Location = new Point(12, 185);
            ck_noemphasisword.Name = "ck_noemphasisword";
            ck_noemphasisword.Size = new Size(756, 26);
            ck_noemphasisword.TabIndex = 33;
            ck_noemphasisword.Text = "Don't emphasis single words (useful for R1 models)";
            ck_noemphasisword.UseVisualStyleBackColor = true;
            // 
            // panel22
            // 
            panel22.Controls.Add(label62);
            panel22.Controls.Add(num_italicratio);
            panel22.Controls.Add(label63);
            panel22.Controls.Add(num_removeitalicmaxword);
            panel22.Dock = DockStyle.Top;
            panel22.Location = new Point(12, 145);
            panel22.Margin = new Padding(8);
            panel22.Name = "panel22";
            panel22.Padding = new Padding(8);
            panel22.Size = new Size(756, 40);
            panel22.TabIndex = 56;
            // 
            // label62
            // 
            label62.AutoSize = true;
            label62.Font = new Font("Segoe UI", 9F);
            label62.Location = new Point(11, 13);
            label62.Name = "label62";
            label62.Size = new Size(96, 15);
            label62.TabIndex = 36;
            label62.Text = "Removal Chance";
            // 
            // num_italicratio
            // 
            num_italicratio.BackColor = Color.FromArgb(64, 64, 64);
            num_italicratio.CausesValidation = false;
            num_italicratio.DecimalPlaces = 2;
            num_italicratio.Font = new Font("Segoe UI", 9F);
            num_italicratio.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            num_italicratio.Location = new Point(113, 9);
            num_italicratio.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            num_italicratio.Name = "num_italicratio";
            num_italicratio.Padding = new Padding(1);
            num_italicratio.Size = new Size(67, 23);
            num_italicratio.TabIndex = 35;
            num_italicratio.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label63
            // 
            label63.AutoSize = true;
            label63.Font = new Font("Segoe UI", 9F);
            label63.Location = new Point(185, 13);
            label63.Name = "label63";
            label63.Size = new Size(66, 15);
            label63.TabIndex = 39;
            label63.Text = "Max Words";
            // 
            // num_removeitalicmaxword
            // 
            num_removeitalicmaxword.BackColor = Color.FromArgb(64, 64, 64);
            num_removeitalicmaxword.CausesValidation = false;
            num_removeitalicmaxword.Font = new Font("Segoe UI", 9F);
            num_removeitalicmaxword.Location = new Point(257, 9);
            num_removeitalicmaxword.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            num_removeitalicmaxword.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            num_removeitalicmaxword.Name = "num_removeitalicmaxword";
            num_removeitalicmaxword.Padding = new Padding(1);
            num_removeitalicmaxword.Size = new Size(67, 23);
            num_removeitalicmaxword.TabIndex = 40;
            num_removeitalicmaxword.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ck_reduceitalic
            // 
            ck_reduceitalic.Dock = DockStyle.Top;
            ck_reduceitalic.Font = new Font("Segoe UI", 9F);
            ck_reduceitalic.Location = new Point(12, 119);
            ck_reduceitalic.Name = "ck_reduceitalic";
            ck_reduceitalic.Size = new Size(756, 26);
            ck_reduceitalic.TabIndex = 34;
            ck_reduceitalic.Text = "Remove a ratio of italic sentences from output";
            ck_reduceitalic.UseVisualStyleBackColor = true;
            // 
            // panel23
            // 
            panel23.Controls.Add(ed_sloplist);
            panel23.Controls.Add(label61);
            panel23.Controls.Add(num_antislopchance);
            panel23.Dock = DockStyle.Top;
            panel23.Location = new Point(12, 58);
            panel23.Margin = new Padding(8);
            panel23.Name = "panel23";
            panel23.Padding = new Padding(8);
            panel23.Size = new Size(756, 61);
            panel23.TabIndex = 55;
            // 
            // ed_sloplist
            // 
            ed_sloplist.Location = new Point(11, 6);
            ed_sloplist.Name = "ed_sloplist";
            ed_sloplist.PlaceholderText = "comma separated list of words to filter out";
            ed_sloplist.Size = new Size(734, 23);
            ed_sloplist.TabIndex = 2;
            // 
            // label61
            // 
            label61.AutoSize = true;
            label61.Font = new Font("Segoe UI", 9F);
            label61.Location = new Point(11, 40);
            label61.Name = "label61";
            label61.Size = new Size(96, 15);
            label61.TabIndex = 29;
            label61.Text = "Removal Chance";
            // 
            // num_antislopchance
            // 
            num_antislopchance.BackColor = Color.FromArgb(64, 64, 64);
            num_antislopchance.CausesValidation = false;
            num_antislopchance.DecimalPlaces = 2;
            num_antislopchance.Font = new Font("Segoe UI", 9F);
            num_antislopchance.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            num_antislopchance.Location = new Point(113, 35);
            num_antislopchance.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            num_antislopchance.Name = "num_antislopchance";
            num_antislopchance.Padding = new Padding(1);
            num_antislopchance.Size = new Size(67, 23);
            num_antislopchance.TabIndex = 28;
            num_antislopchance.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ck_antislop
            // 
            ck_antislop.Dock = DockStyle.Top;
            ck_antislop.Font = new Font("Segoe UI", 9F);
            ck_antislop.Location = new Point(12, 32);
            ck_antislop.Name = "ck_antislop";
            ck_antislop.Size = new Size(756, 26);
            ck_antislop.TabIndex = 1;
            ck_antislop.Text = "Remove words from list (ad-hoc anti slop)";
            ck_antislop.UseVisualStyleBackColor = true;
            // 
            // tabAudio
            // 
            tabAudio.BackColor = Color.FromArgb(37, 37, 37);
            tabAudio.Controls.Add(collapsibleGroupBox18);
            tabAudio.Controls.Add(collapsibleGroupBox17);
            tabAudio.Font = new Font("Segoe UI", 9F);
            tabAudio.ForeColor = Color.FromArgb(230, 230, 230);
            tabAudio.Location = new Point(0, 0);
            tabAudio.Name = "tabAudio";
            tabAudio.Size = new Size(798, 524);
            tabAudio.TabIndex = 8;
            tabAudio.Text = "Audio";
            // 
            // collapsibleGroupBox18
            // 
            collapsibleGroupBox18.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox18.Controls.Add(num_audiotimeout);
            collapsibleGroupBox18.Controls.Add(label44);
            collapsibleGroupBox18.Controls.Add(num_audioSilenceThreshold);
            collapsibleGroupBox18.Controls.Add(label38);
            collapsibleGroupBox18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox18.Location = new Point(418, 6);
            collapsibleGroupBox18.Name = "collapsibleGroupBox18";
            collapsibleGroupBox18.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox18.Size = new Size(368, 222);
            collapsibleGroupBox18.TabIndex = 2;
            collapsibleGroupBox18.Text = "Audio Settings";
            // 
            // num_audiotimeout
            // 
            num_audiotimeout.BackColor = Color.FromArgb(64, 64, 64);
            num_audiotimeout.DecimalPlaces = 1;
            num_audiotimeout.Font = new Font("Segoe UI", 9F);
            num_audiotimeout.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            num_audiotimeout.Location = new Point(15, 98);
            num_audiotimeout.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            num_audiotimeout.Name = "num_audiotimeout";
            num_audiotimeout.Padding = new Padding(1);
            num_audiotimeout.Size = new Size(127, 24);
            num_audiotimeout.TabIndex = 7;
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 9F);
            label44.Location = new Point(15, 80);
            label44.Name = "label44";
            label44.Size = new Size(212, 15);
            label44.TabIndex = 6;
            label44.Text = "Silence Timeout (seconds, 0 to disable)";
            // 
            // num_audioSilenceThreshold
            // 
            num_audioSilenceThreshold.BackColor = Color.FromArgb(64, 64, 64);
            num_audioSilenceThreshold.DecimalPlaces = 3;
            num_audioSilenceThreshold.Font = new Font("Segoe UI", 9F);
            num_audioSilenceThreshold.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            num_audioSilenceThreshold.Location = new Point(15, 53);
            num_audioSilenceThreshold.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            num_audioSilenceThreshold.Name = "num_audioSilenceThreshold";
            num_audioSilenceThreshold.Padding = new Padding(1);
            num_audioSilenceThreshold.Size = new Size(127, 24);
            num_audioSilenceThreshold.TabIndex = 5;
            num_audioSilenceThreshold.Value = new decimal(new int[] { 15, 0, 0, 196608 });
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Font = new Font("Segoe UI", 9F);
            label38.Location = new Point(15, 35);
            label38.Name = "label38";
            label38.Size = new Size(307, 15);
            label38.TabIndex = 2;
            label38.Text = "Silence Threshold (sounds below value considered noise)";
            // 
            // collapsibleGroupBox17
            // 
            collapsibleGroupBox17.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox17.Controls.Add(cb_audiomodel);
            collapsibleGroupBox17.Controls.Add(label12);
            collapsibleGroupBox17.Controls.Add(cb_audiolanguage);
            collapsibleGroupBox17.Controls.Add(label11);
            collapsibleGroupBox17.Controls.Add(ck_audiodynamic);
            collapsibleGroupBox17.Controls.Add(ck_audioenabled);
            collapsibleGroupBox17.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox17.Location = new Point(6, 6);
            collapsibleGroupBox17.Name = "collapsibleGroupBox17";
            collapsibleGroupBox17.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox17.Size = new Size(406, 222);
            collapsibleGroupBox17.TabIndex = 1;
            collapsibleGroupBox17.Text = "Whisper Settings";
            // 
            // cb_audiomodel
            // 
            cb_audiomodel.BackColor = Color.FromArgb(64, 64, 64);
            cb_audiomodel.DropDownHeight = 180;
            cb_audiomodel.Font = new Font("Segoe UI", 9F);
            cb_audiomodel.Location = new Point(15, 176);
            cb_audiomodel.MaxDropDownItems = 10;
            cb_audiomodel.Name = "cb_audiomodel";
            cb_audiomodel.Padding = new Padding(1);
            cb_audiomodel.Size = new Size(376, 24);
            cb_audiomodel.TabIndex = 5;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F);
            label12.Location = new Point(15, 158);
            label12.Name = "label12";
            label12.Size = new Size(41, 15);
            label12.TabIndex = 4;
            label12.Text = "Model";
            // 
            // cb_audiolanguage
            // 
            cb_audiolanguage.BackColor = Color.FromArgb(64, 64, 64);
            cb_audiolanguage.DropDownHeight = 180;
            cb_audiolanguage.Font = new Font("Segoe UI", 9F);
            cb_audiolanguage.Location = new Point(15, 121);
            cb_audiolanguage.MaxDropDownItems = 10;
            cb_audiolanguage.Name = "cb_audiolanguage";
            cb_audiolanguage.Padding = new Padding(1);
            cb_audiolanguage.Size = new Size(376, 24);
            cb_audiolanguage.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F);
            label11.Location = new Point(15, 103);
            label11.Name = "label11";
            label11.Size = new Size(59, 15);
            label11.TabIndex = 2;
            label11.Text = "Language";
            // 
            // ck_audiodynamic
            // 
            ck_audiodynamic.Font = new Font("Segoe UI", 9F);
            ck_audiodynamic.Location = new Point(15, 67);
            ck_audiodynamic.Name = "ck_audiodynamic";
            ck_audiodynamic.Size = new Size(262, 26);
            ck_audiodynamic.TabIndex = 1;
            ck_audiodynamic.Text = "Dynamically load and unload model";
            ck_audiodynamic.UseVisualStyleBackColor = true;
            // 
            // ck_audioenabled
            // 
            ck_audioenabled.Font = new Font("Segoe UI", 9F);
            ck_audioenabled.Location = new Point(15, 35);
            ck_audioenabled.Name = "ck_audioenabled";
            ck_audioenabled.Size = new Size(262, 26);
            ck_audioenabled.TabIndex = 0;
            ck_audioenabled.Text = "Use Whisper for speech recognition";
            ck_audioenabled.UseVisualStyleBackColor = true;
            // 
            // tabTools
            // 
            tabTools.BackColor = Color.FromArgb(37, 37, 37);
            tabTools.Controls.Add(edToolinfo);
            tabTools.Controls.Add(collapsibleGroupBox15);
            tabTools.Controls.Add(collapsibleGroupBox14);
            tabTools.Font = new Font("Segoe UI", 9F);
            tabTools.ForeColor = Color.FromArgb(230, 230, 230);
            tabTools.Location = new Point(0, 0);
            tabTools.Name = "tabTools";
            tabTools.Size = new Size(798, 524);
            tabTools.TabIndex = 7;
            tabTools.Text = "Tools";
            // 
            // edToolinfo
            // 
            edToolinfo.BackColor = SystemColors.GrayText;
            edToolinfo.BorderStyle = BorderStyle.FixedSingle;
            edToolinfo.Location = new Point(339, 284);
            edToolinfo.Multiline = true;
            edToolinfo.Name = "edToolinfo";
            edToolinfo.ReadOnly = true;
            edToolinfo.ScrollBars = ScrollBars.Vertical;
            edToolinfo.Size = new Size(447, 228);
            edToolinfo.TabIndex = 44;
            // 
            // collapsibleGroupBox15
            // 
            collapsibleGroupBox15.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox15.CanCollapse = false;
            collapsibleGroupBox15.Controls.Add(edToolInstruct);
            collapsibleGroupBox15.Controls.Add(label56);
            collapsibleGroupBox15.Controls.Add(panel27);
            collapsibleGroupBox15.Controls.Add(panel26);
            collapsibleGroupBox15.Controls.Add(ckToolAlwaysAsk);
            collapsibleGroupBox15.Controls.Add(ckAllowtools);
            collapsibleGroupBox15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox15.Location = new Point(339, 6);
            collapsibleGroupBox15.Name = "collapsibleGroupBox15";
            collapsibleGroupBox15.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox15.Size = new Size(447, 270);
            collapsibleGroupBox15.TabIndex = 43;
            collapsibleGroupBox15.Text = "Tool-Calling Settings";
            // 
            // edToolInstruct
            // 
            edToolInstruct.Dock = DockStyle.Top;
            edToolInstruct.Font = new Font("Segoe UI", 9F);
            edToolInstruct.Location = new Point(12, 174);
            edToolInstruct.Multiline = true;
            edToolInstruct.Name = "edToolInstruct";
            edToolInstruct.ScrollBars = ScrollBars.Vertical;
            edToolInstruct.Size = new Size(423, 83);
            edToolInstruct.TabIndex = 60;
            // 
            // label56
            // 
            label56.Dock = DockStyle.Top;
            label56.Location = new Point(12, 156);
            label56.Name = "label56";
            label56.Size = new Size(423, 18);
            label56.TabIndex = 59;
            label56.Text = "System Instructions when toolcalls are enabled";
            // 
            // panel27
            // 
            panel27.Controls.Add(numToolMemory);
            panel27.Controls.Add(label43);
            panel27.Dock = DockStyle.Top;
            panel27.Location = new Point(12, 120);
            panel27.Margin = new Padding(8);
            panel27.Name = "panel27";
            panel27.Padding = new Padding(8);
            panel27.Size = new Size(423, 36);
            panel27.TabIndex = 56;
            // 
            // numToolMemory
            // 
            numToolMemory.BackColor = Color.FromArgb(64, 64, 64);
            numToolMemory.Font = new Font("Segoe UI", 9F);
            numToolMemory.Location = new Point(11, 6);
            numToolMemory.Maximum = new decimal(new int[] { 16384, 0, 0, 0 });
            numToolMemory.Name = "numToolMemory";
            numToolMemory.Padding = new Padding(1);
            numToolMemory.Size = new Size(117, 23);
            numToolMemory.TabIndex = 27;
            numToolMemory.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Segoe UI", 9F);
            label43.Location = new Point(142, 10);
            label43.Name = "label43";
            label43.Size = new Size(206, 15);
            label43.TabIndex = 28;
            label43.Text = "Tool-call memory count (0 = keep all)";
            // 
            // panel26
            // 
            panel26.Controls.Add(numToolLimit);
            panel26.Controls.Add(label42);
            panel26.Dock = DockStyle.Top;
            panel26.Location = new Point(12, 84);
            panel26.Margin = new Padding(8);
            panel26.Name = "panel26";
            panel26.Padding = new Padding(8);
            panel26.Size = new Size(423, 36);
            panel26.TabIndex = 57;
            // 
            // numToolLimit
            // 
            numToolLimit.BackColor = Color.FromArgb(64, 64, 64);
            numToolLimit.Font = new Font("Segoe UI", 9F);
            numToolLimit.Location = new Point(11, 6);
            numToolLimit.Maximum = new decimal(new int[] { 16384, 0, 0, 0 });
            numToolLimit.Name = "numToolLimit";
            numToolLimit.Padding = new Padding(1);
            numToolLimit.Size = new Size(117, 23);
            numToolLimit.TabIndex = 27;
            numToolLimit.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Font = new Font("Segoe UI", 9F);
            label42.Location = new Point(142, 11);
            label42.Name = "label42";
            label42.Size = new Size(232, 15);
            label42.TabIndex = 28;
            label42.Text = "Tool-call limit in single query (0 = no limit)";
            // 
            // ckToolAlwaysAsk
            // 
            ckToolAlwaysAsk.Dock = DockStyle.Top;
            ckToolAlwaysAsk.Font = new Font("Segoe UI", 9F);
            ckToolAlwaysAsk.Location = new Point(12, 58);
            ckToolAlwaysAsk.Name = "ckToolAlwaysAsk";
            ckToolAlwaysAsk.Size = new Size(423, 26);
            ckToolAlwaysAsk.TabIndex = 58;
            ckToolAlwaysAsk.Text = "Always ask for confirmation before running tools";
            ckToolAlwaysAsk.UseVisualStyleBackColor = true;
            // 
            // ckAllowtools
            // 
            ckAllowtools.Dock = DockStyle.Top;
            ckAllowtools.Font = new Font("Segoe UI", 9F);
            ckAllowtools.Location = new Point(12, 32);
            ckAllowtools.Name = "ckAllowtools";
            ckAllowtools.Size = new Size(423, 26);
            ckAllowtools.TabIndex = 2;
            ckAllowtools.Text = "Allow tool-call (if the model and backend are compatible)";
            ckAllowtools.UseVisualStyleBackColor = true;
            // 
            // collapsibleGroupBox14
            // 
            collapsibleGroupBox14.BackColor = Color.FromArgb(37, 37, 37);
            collapsibleGroupBox14.Controls.Add(btToolSettings);
            collapsibleGroupBox14.Controls.Add(cklToolsets);
            collapsibleGroupBox14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox14.Location = new Point(6, 6);
            collapsibleGroupBox14.Name = "collapsibleGroupBox14";
            collapsibleGroupBox14.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox14.Size = new Size(327, 506);
            collapsibleGroupBox14.TabIndex = 0;
            collapsibleGroupBox14.Text = "Available Toolsets";
            // 
            // btToolSettings
            // 
            btToolSettings.Enabled = false;
            btToolSettings.FlatStyle = FlatStyle.Flat;
            btToolSettings.Font = new Font("Segoe UI", 9F);
            btToolSettings.Location = new Point(15, 466);
            btToolSettings.Name = "btToolSettings";
            btToolSettings.Size = new Size(300, 27);
            btToolSettings.TabIndex = 45;
            btToolSettings.Text = "Configure...";
            btToolSettings.UseVisualStyleBackColor = true;
            btToolSettings.Click += btToolSettings_Click;
            // 
            // cklToolsets
            // 
            cklToolsets.BackColor = Color.FromArgb(64, 64, 64);
            cklToolsets.Font = new Font("Segoe UI", 9F);
            cklToolsets.Location = new Point(15, 35);
            cklToolsets.Name = "cklToolsets";
            cklToolsets.Padding = new Padding(1);
            cklToolsets.Size = new Size(300, 418);
            cklToolsets.TabIndex = 0;
            cklToolsets.SelectedIndexChanged += cklToolsets_SelectedIndexChanged;
            // 
            // tabApp
            // 
            tabApp.BackColor = Color.FromArgb(37, 37, 37);
            tabApp.Controls.Add(collapsibleGroupBox13);
            tabApp.Controls.Add(collapsibleGroupBox12);
            tabApp.Font = new Font("Segoe UI", 9F);
            tabApp.ForeColor = Color.FromArgb(230, 230, 230);
            tabApp.Location = new Point(0, 0);
            tabApp.Name = "tabApp";
            tabApp.Size = new Size(798, 524);
            tabApp.TabIndex = 6;
            tabApp.Text = "App";
            // 
            // collapsibleGroupBox13
            // 
            collapsibleGroupBox13.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox13.CanCollapse = false;
            collapsibleGroupBox13.Controls.Add(bt_chattosessions);
            collapsibleGroupBox13.Controls.Add(bt_ImportSTChat);
            collapsibleGroupBox13.Controls.Add(bt_importworld);
            collapsibleGroupBox13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox13.Location = new Point(545, 6);
            collapsibleGroupBox13.Name = "collapsibleGroupBox13";
            collapsibleGroupBox13.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox13.Size = new Size(241, 136);
            collapsibleGroupBox13.TabIndex = 3;
            collapsibleGroupBox13.Text = "Import Files";
            // 
            // bt_chattosessions
            // 
            bt_chattosessions.BackColor = Color.Silver;
            bt_chattosessions.FlatStyle = FlatStyle.Flat;
            bt_chattosessions.Font = new Font("Segoe UI", 9F);
            bt_chattosessions.ForeColor = Color.Red;
            bt_chattosessions.Location = new Point(15, 95);
            bt_chattosessions.Name = "bt_chattosessions";
            bt_chattosessions.Size = new Size(209, 23);
            bt_chattosessions.TabIndex = 22;
            bt_chattosessions.Tag = "no-theme";
            bt_chattosessions.Text = "Raw chat to session list";
            bt_chattosessions.UseVisualStyleBackColor = false;
            bt_chattosessions.Click += ConvertChatToSessionList;
            // 
            // bt_ImportSTChat
            // 
            bt_ImportSTChat.BackColor = Color.Silver;
            bt_ImportSTChat.FlatStyle = FlatStyle.Flat;
            bt_ImportSTChat.Font = new Font("Segoe UI", 9F);
            bt_ImportSTChat.ForeColor = Color.Black;
            bt_ImportSTChat.Location = new Point(15, 35);
            bt_ImportSTChat.Name = "bt_ImportSTChat";
            bt_ImportSTChat.Size = new Size(209, 23);
            bt_ImportSTChat.TabIndex = 1;
            bt_ImportSTChat.Tag = "no-theme";
            bt_ImportSTChat.Text = "Import ST Chat";
            bt_ImportSTChat.UseVisualStyleBackColor = false;
            bt_ImportSTChat.Click += bt_ImportSTChat_Click;
            // 
            // bt_importworld
            // 
            bt_importworld.BackColor = Color.Silver;
            bt_importworld.FlatStyle = FlatStyle.Flat;
            bt_importworld.Font = new Font("Segoe UI", 9F);
            bt_importworld.ForeColor = Color.Black;
            bt_importworld.Location = new Point(15, 64);
            bt_importworld.Name = "bt_importworld";
            bt_importworld.Size = new Size(209, 23);
            bt_importworld.TabIndex = 2;
            bt_importworld.Tag = "no-theme";
            bt_importworld.Text = "Import ST WorldInfo";
            bt_importworld.UseVisualStyleBackColor = false;
            bt_importworld.Click += bt_importworld_Click;
            // 
            // collapsibleGroupBox12
            // 
            collapsibleGroupBox12.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox12.CanCollapse = false;
            collapsibleGroupBox12.Controls.Add(mcbSkin);
            collapsibleGroupBox12.Controls.Add(ck_forcePW);
            collapsibleGroupBox12.Controls.Add(ckShowHidden);
            collapsibleGroupBox12.Controls.Add(num_msgcount);
            collapsibleGroupBox12.Controls.Add(label31);
            collapsibleGroupBox12.Controls.Add(label35);
            collapsibleGroupBox12.Controls.Add(num_fontsize);
            collapsibleGroupBox12.Controls.Add(label36);
            collapsibleGroupBox12.Controls.Add(panel24);
            collapsibleGroupBox12.Controls.Add(cb_background);
            collapsibleGroupBox12.Controls.Add(label37);
            collapsibleGroupBox12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox12.Location = new Point(6, 6);
            collapsibleGroupBox12.Name = "collapsibleGroupBox12";
            collapsibleGroupBox12.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox12.Size = new Size(533, 230);
            collapsibleGroupBox12.TabIndex = 2;
            collapsibleGroupBox12.Text = "User Interface";
            // 
            // mcbSkin
            // 
            mcbSkin.BackColor = Color.FromArgb(64, 64, 64);
            mcbSkin.Dock = DockStyle.Top;
            mcbSkin.DropDownHeight = 180;
            mcbSkin.Font = new Font("Segoe UI", 9F);
            mcbSkin.Items.AddRange(new object[] { "Light", "Dark" });
            mcbSkin.Location = new Point(12, 95);
            mcbSkin.MaxDropDownItems = 10;
            mcbSkin.Name = "mcbSkin";
            mcbSkin.Padding = new Padding(1);
            mcbSkin.Size = new Size(509, 23);
            mcbSkin.TabIndex = 40;
            // 
            // ck_forcePW
            // 
            ck_forcePW.Dock = DockStyle.Bottom;
            ck_forcePW.Font = new Font("Segoe UI", 9F);
            ck_forcePW.Location = new Point(12, 168);
            ck_forcePW.Name = "ck_forcePW";
            ck_forcePW.Size = new Size(509, 26);
            ck_forcePW.TabIndex = 38;
            ck_forcePW.Text = "Force password when switching bot";
            ck_forcePW.UseVisualStyleBackColor = true;
            // 
            // ckShowHidden
            // 
            ckShowHidden.Dock = DockStyle.Bottom;
            ckShowHidden.Font = new Font("Segoe UI", 9F);
            ckShowHidden.Location = new Point(12, 194);
            ckShowHidden.Name = "ckShowHidden";
            ckShowHidden.Size = new Size(509, 26);
            ckShowHidden.TabIndex = 31;
            ckShowHidden.Text = "Show hidden system messages";
            ckShowHidden.UseVisualStyleBackColor = true;
            // 
            // num_msgcount
            // 
            num_msgcount.BackColor = Color.FromArgb(64, 64, 64);
            num_msgcount.Font = new Font("Segoe UI", 9F);
            num_msgcount.Increment = new decimal(new int[] { 20, 0, 0, 0 });
            num_msgcount.Location = new Point(115, 139);
            num_msgcount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            num_msgcount.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            num_msgcount.Name = "num_msgcount";
            num_msgcount.Padding = new Padding(1);
            num_msgcount.Size = new Size(79, 23);
            num_msgcount.TabIndex = 29;
            num_msgcount.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Segoe UI", 9F);
            label31.Location = new Point(12, 121);
            label31.Name = "label31";
            label31.Size = new Size(54, 15);
            label31.TabIndex = 28;
            label31.Text = "Font Size";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Segoe UI", 9F);
            label35.Location = new Point(115, 121);
            label35.Name = "label35";
            label35.Size = new Size(97, 15);
            label35.TabIndex = 30;
            label35.Text = "Shown Messages";
            // 
            // num_fontsize
            // 
            num_fontsize.BackColor = Color.FromArgb(64, 64, 64);
            num_fontsize.Font = new Font("Segoe UI", 9F);
            num_fontsize.Location = new Point(12, 139);
            num_fontsize.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            num_fontsize.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            num_fontsize.Name = "num_fontsize";
            num_fontsize.Padding = new Padding(1);
            num_fontsize.Size = new Size(79, 23);
            num_fontsize.TabIndex = 27;
            num_fontsize.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Dock = DockStyle.Top;
            label36.Font = new Font("Segoe UI", 9F);
            label36.Location = new Point(12, 80);
            label36.Name = "label36";
            label36.Size = new Size(43, 15);
            label36.TabIndex = 39;
            label36.Text = "UI Skin";
            // 
            // panel24
            // 
            panel24.Dock = DockStyle.Top;
            panel24.Location = new Point(12, 70);
            panel24.Margin = new Padding(8);
            panel24.Name = "panel24";
            panel24.Padding = new Padding(8);
            panel24.Size = new Size(509, 10);
            panel24.TabIndex = 54;
            // 
            // cb_background
            // 
            cb_background.BackColor = Color.FromArgb(64, 64, 64);
            cb_background.Dock = DockStyle.Top;
            cb_background.DropDownHeight = 180;
            cb_background.Font = new Font("Segoe UI", 9F);
            cb_background.Location = new Point(12, 47);
            cb_background.MaxDropDownItems = 10;
            cb_background.Name = "cb_background";
            cb_background.Padding = new Padding(1);
            cb_background.Size = new Size(509, 23);
            cb_background.TabIndex = 27;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Dock = DockStyle.Top;
            label37.Font = new Font("Segoe UI", 9F);
            label37.Location = new Point(12, 32);
            label37.Name = "label37";
            label37.Size = new Size(99, 15);
            label37.TabIndex = 26;
            label37.Text = "Chat Background";
            // 
            // tabSkills
            // 
            tabSkills.BackColor = Color.FromArgb(37, 37, 37);
            tabSkills.Controls.Add(collapsibleGroupBox23);
            tabSkills.Controls.Add(collapsibleGroupBox22);
            tabSkills.Controls.Add(collapsibleGroupBox21);
            tabSkills.Controls.Add(collapsibleGroupBox20);
            tabSkills.Font = new Font("Segoe UI", 9F);
            tabSkills.ForeColor = Color.FromArgb(230, 230, 230);
            tabSkills.Location = new Point(0, 0);
            tabSkills.Name = "tabSkills";
            tabSkills.Size = new Size(798, 524);
            tabSkills.TabIndex = 9;
            tabSkills.Text = "Skills";
            // 
            // collapsibleGroupBox23
            // 
            collapsibleGroupBox23.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox23.CanCollapse = false;
            collapsibleGroupBox23.Controls.Add(lblSkillHint);
            collapsibleGroupBox23.Controls.Add(bt_skillreload);
            collapsibleGroupBox23.Controls.Add(bt_skillfolder);
            collapsibleGroupBox23.Controls.Add(bt_skilleditor);
            collapsibleGroupBox23.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox23.Location = new Point(402, 182);
            collapsibleGroupBox23.Name = "collapsibleGroupBox23";
            collapsibleGroupBox23.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox23.Size = new Size(384, 178);
            collapsibleGroupBox23.TabIndex = 3;
            collapsibleGroupBox23.Text = "Skill Library";
            // 
            // lblSkillHint
            // 
            lblSkillHint.Font = new Font("Segoe UI", 9F);
            lblSkillHint.Location = new Point(15, 126);
            lblSkillHint.Name = "lblSkillHint";
            lblSkillHint.Size = new Size(354, 44);
            lblSkillHint.TabIndex = 3;
            lblSkillHint.Text = "To let the model load skills with tool calls, enable the 'Skills' toolset in the Tool Access page.";
            // 
            // bt_skillreload
            // 
            bt_skillreload.BackColor = Color.Silver;
            bt_skillreload.FlatStyle = FlatStyle.Flat;
            bt_skillreload.Font = new Font("Segoe UI", 9F);
            bt_skillreload.ForeColor = Color.Black;
            bt_skillreload.Location = new Point(15, 96);
            bt_skillreload.Name = "bt_skillreload";
            bt_skillreload.Size = new Size(209, 23);
            bt_skillreload.TabIndex = 2;
            bt_skillreload.Tag = "no-theme";
            bt_skillreload.Text = "Reload skills from disk";
            bt_skillreload.UseVisualStyleBackColor = false;
            bt_skillreload.Click += bt_skillreload_Click;
            // 
            // bt_skillfolder
            // 
            bt_skillfolder.BackColor = Color.Silver;
            bt_skillfolder.FlatStyle = FlatStyle.Flat;
            bt_skillfolder.Font = new Font("Segoe UI", 9F);
            bt_skillfolder.ForeColor = Color.Black;
            bt_skillfolder.Location = new Point(15, 67);
            bt_skillfolder.Name = "bt_skillfolder";
            bt_skillfolder.Size = new Size(209, 23);
            bt_skillfolder.TabIndex = 1;
            bt_skillfolder.Tag = "no-theme";
            bt_skillfolder.Text = "Open the skills folder";
            bt_skillfolder.UseVisualStyleBackColor = false;
            bt_skillfolder.Click += bt_skillfolder_Click;
            // 
            // bt_skilleditor
            // 
            bt_skilleditor.BackColor = Color.Silver;
            bt_skilleditor.FlatStyle = FlatStyle.Flat;
            bt_skilleditor.Font = new Font("Segoe UI", 9F);
            bt_skilleditor.ForeColor = Color.Black;
            bt_skilleditor.Location = new Point(15, 38);
            bt_skilleditor.Name = "bt_skilleditor";
            bt_skilleditor.Size = new Size(209, 23);
            bt_skilleditor.TabIndex = 0;
            bt_skilleditor.Tag = "no-theme";
            bt_skilleditor.Text = "Open the skill editor";
            bt_skilleditor.UseVisualStyleBackColor = false;
            bt_skilleditor.Click += bt_skilleditor_Click;
            // 
            // collapsibleGroupBox22
            // 
            collapsibleGroupBox22.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox22.CanCollapse = false;
            collapsibleGroupBox22.Controls.Add(panel52);
            collapsibleGroupBox22.Controls.Add(panel51);
            collapsibleGroupBox22.Controls.Add(ckSkillPlainDraft);
            collapsibleGroupBox22.Controls.Add(ckSkillAllowWrites);
            collapsibleGroupBox22.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox22.Location = new Point(402, 6);
            collapsibleGroupBox22.Name = "collapsibleGroupBox22";
            collapsibleGroupBox22.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox22.Size = new Size(384, 170);
            collapsibleGroupBox22.TabIndex = 2;
            collapsibleGroupBox22.Text = "Skill Creation";
            // 
            // panel52
            // 
            panel52.Controls.Add(numSkillMaxCount);
            panel52.Controls.Add(lblSkillMaxCount);
            panel52.Dock = DockStyle.Top;
            panel52.Location = new Point(12, 120);
            panel52.Margin = new Padding(8);
            panel52.Name = "panel52";
            panel52.Padding = new Padding(8);
            panel52.Size = new Size(360, 36);
            panel52.TabIndex = 2;
            // 
            // numSkillMaxCount
            // 
            numSkillMaxCount.BackColor = Color.FromArgb(64, 64, 64);
            numSkillMaxCount.Font = new Font("Segoe UI", 9F);
            numSkillMaxCount.Location = new Point(11, 6);
            numSkillMaxCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSkillMaxCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSkillMaxCount.Name = "numSkillMaxCount";
            numSkillMaxCount.Padding = new Padding(1);
            numSkillMaxCount.Size = new Size(117, 23);
            numSkillMaxCount.TabIndex = 0;
            numSkillMaxCount.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // lblSkillMaxCount
            // 
            lblSkillMaxCount.AutoSize = true;
            lblSkillMaxCount.Font = new Font("Segoe UI", 9F);
            lblSkillMaxCount.Location = new Point(142, 10);
            lblSkillMaxCount.Name = "lblSkillMaxCount";
            lblSkillMaxCount.Size = new Size(158, 15);
            lblSkillMaxCount.TabIndex = 1;
            lblSkillMaxCount.Text = "Maximum skills in the library";
            // 
            // panel51
            // 
            panel51.Controls.Add(numSkillMaxContent);
            panel51.Controls.Add(lblSkillMaxContent);
            panel51.Dock = DockStyle.Top;
            panel51.Location = new Point(12, 84);
            panel51.Margin = new Padding(8);
            panel51.Name = "panel51";
            panel51.Padding = new Padding(8);
            panel51.Size = new Size(360, 36);
            panel51.TabIndex = 1;
            // 
            // numSkillMaxContent
            // 
            numSkillMaxContent.BackColor = Color.FromArgb(64, 64, 64);
            numSkillMaxContent.Font = new Font("Segoe UI", 9F);
            numSkillMaxContent.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numSkillMaxContent.Location = new Point(11, 6);
            numSkillMaxContent.Maximum = new decimal(new int[] { 200000, 0, 0, 0 });
            numSkillMaxContent.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSkillMaxContent.Name = "numSkillMaxContent";
            numSkillMaxContent.Padding = new Padding(1);
            numSkillMaxContent.Size = new Size(117, 23);
            numSkillMaxContent.TabIndex = 0;
            numSkillMaxContent.Value = new decimal(new int[] { 24000, 0, 0, 0 });
            // 
            // lblSkillMaxContent
            // 
            lblSkillMaxContent.AutoSize = true;
            lblSkillMaxContent.Font = new Font("Segoe UI", 9F);
            lblSkillMaxContent.Location = new Point(142, 10);
            lblSkillMaxContent.Name = "lblSkillMaxContent";
            lblSkillMaxContent.Size = new Size(171, 15);
            lblSkillMaxContent.TabIndex = 1;
            lblSkillMaxContent.Text = "Maximum skill size (characters)";
            // 
            // ckSkillPlainDraft
            // 
            ckSkillPlainDraft.Dock = DockStyle.Top;
            ckSkillPlainDraft.Font = new Font("Segoe UI", 9F);
            ckSkillPlainDraft.Location = new Point(12, 58);
            ckSkillPlainDraft.Name = "ckSkillPlainDraft";
            ckSkillPlainDraft.Size = new Size(360, 26);
            ckSkillPlainDraft.TabIndex = 3;
            ckSkillPlainDraft.Text = "Write skill drafts as plain sections (not JSON)";
            ckSkillPlainDraft.UseVisualStyleBackColor = true;
            // 
            // ckSkillAllowWrites
            // 
            ckSkillAllowWrites.Dock = DockStyle.Top;
            ckSkillAllowWrites.Font = new Font("Segoe UI", 9F);
            ckSkillAllowWrites.Location = new Point(12, 32);
            ckSkillAllowWrites.Name = "ckSkillAllowWrites";
            ckSkillAllowWrites.Size = new Size(360, 26);
            ckSkillAllowWrites.TabIndex = 0;
            ckSkillAllowWrites.Text = "Let the model create and edit skills (asks first)";
            ckSkillAllowWrites.UseVisualStyleBackColor = true;
            // 
            // collapsibleGroupBox21
            // 
            collapsibleGroupBox21.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox21.CanCollapse = false;
            collapsibleGroupBox21.Controls.Add(panel56);
            collapsibleGroupBox21.Controls.Add(ckSkillEmbeddings);
            collapsibleGroupBox21.Controls.Add(panel55);
            collapsibleGroupBox21.Controls.Add(panel54);
            collapsibleGroupBox21.Controls.Add(ckSkillAutoSuggest);
            collapsibleGroupBox21.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox21.Location = new Point(6, 132);
            collapsibleGroupBox21.Name = "collapsibleGroupBox21";
            collapsibleGroupBox21.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox21.Size = new Size(390, 202);
            collapsibleGroupBox21.TabIndex = 1;
            collapsibleGroupBox21.Text = "Automatic Suggestions and Search";
            // 
            // panel56
            // 
            panel56.Controls.Add(numSkillCutoff);
            panel56.Controls.Add(lblSkillCutoff);
            panel56.Dock = DockStyle.Top;
            panel56.Location = new Point(12, 156);
            panel56.Margin = new Padding(8);
            panel56.Name = "panel56";
            panel56.Padding = new Padding(8);
            panel56.Size = new Size(366, 36);
            panel56.TabIndex = 4;
            // 
            // numSkillCutoff
            // 
            numSkillCutoff.BackColor = Color.FromArgb(64, 64, 64);
            numSkillCutoff.DecimalPlaces = 2;
            numSkillCutoff.Font = new Font("Segoe UI", 9F);
            numSkillCutoff.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numSkillCutoff.Location = new Point(11, 6);
            numSkillCutoff.Maximum = new decimal(new int[] { 15, 0, 0, 65536 });
            numSkillCutoff.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
            numSkillCutoff.Name = "numSkillCutoff";
            numSkillCutoff.Padding = new Padding(1);
            numSkillCutoff.Size = new Size(117, 23);
            numSkillCutoff.TabIndex = 0;
            numSkillCutoff.Value = new decimal(new int[] { 45, 0, 0, 131072 });
            // 
            // lblSkillCutoff
            // 
            lblSkillCutoff.AutoSize = true;
            lblSkillCutoff.Font = new Font("Segoe UI", 9F);
            lblSkillCutoff.Location = new Point(142, 10);
            lblSkillCutoff.Name = "lblSkillCutoff";
            lblSkillCutoff.Size = new Size(186, 15);
            lblSkillCutoff.TabIndex = 1;
            lblSkillCutoff.Text = "Similarity cut-off (lower = stricter)";
            // 
            // ckSkillEmbeddings
            // 
            ckSkillEmbeddings.Dock = DockStyle.Top;
            ckSkillEmbeddings.Font = new Font("Segoe UI", 9F);
            ckSkillEmbeddings.Location = new Point(12, 130);
            ckSkillEmbeddings.Name = "ckSkillEmbeddings";
            ckSkillEmbeddings.Size = new Size(366, 26);
            ckSkillEmbeddings.TabIndex = 3;
            ckSkillEmbeddings.Text = "Also match skills by embedding similarity";
            ckSkillEmbeddings.UseVisualStyleBackColor = true;
            // 
            // panel55
            // 
            panel55.Controls.Add(numSkillAutoChars);
            panel55.Controls.Add(lblSkillAutoChars);
            panel55.Dock = DockStyle.Top;
            panel55.Location = new Point(12, 94);
            panel55.Margin = new Padding(8);
            panel55.Name = "panel55";
            panel55.Padding = new Padding(8);
            panel55.Size = new Size(366, 36);
            panel55.TabIndex = 2;
            // 
            // numSkillAutoChars
            // 
            numSkillAutoChars.BackColor = Color.FromArgb(64, 64, 64);
            numSkillAutoChars.Font = new Font("Segoe UI", 9F);
            numSkillAutoChars.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numSkillAutoChars.Location = new Point(11, 6);
            numSkillAutoChars.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numSkillAutoChars.Minimum = new decimal(new int[] { 500, 0, 0, 0 });
            numSkillAutoChars.Name = "numSkillAutoChars";
            numSkillAutoChars.Padding = new Padding(1);
            numSkillAutoChars.Size = new Size(117, 23);
            numSkillAutoChars.TabIndex = 0;
            numSkillAutoChars.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            // 
            // lblSkillAutoChars
            // 
            lblSkillAutoChars.AutoSize = true;
            lblSkillAutoChars.Font = new Font("Segoe UI", 9F);
            lblSkillAutoChars.Location = new Point(142, 10);
            lblSkillAutoChars.Name = "lblSkillAutoChars";
            lblSkillAutoChars.Size = new Size(224, 15);
            lblSkillAutoChars.TabIndex = 1;
            lblSkillAutoChars.Text = "Max characters injected (no-tool models)";
            // 
            // panel54
            // 
            panel54.Controls.Add(numSkillAutoMax);
            panel54.Controls.Add(lblSkillAutoMax);
            panel54.Dock = DockStyle.Top;
            panel54.Location = new Point(12, 58);
            panel54.Margin = new Padding(8);
            panel54.Name = "panel54";
            panel54.Padding = new Padding(8);
            panel54.Size = new Size(366, 36);
            panel54.TabIndex = 1;
            // 
            // numSkillAutoMax
            // 
            numSkillAutoMax.BackColor = Color.FromArgb(64, 64, 64);
            numSkillAutoMax.Font = new Font("Segoe UI", 9F);
            numSkillAutoMax.Location = new Point(11, 6);
            numSkillAutoMax.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSkillAutoMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSkillAutoMax.Name = "numSkillAutoMax";
            numSkillAutoMax.Padding = new Padding(1);
            numSkillAutoMax.Size = new Size(117, 23);
            numSkillAutoMax.TabIndex = 0;
            numSkillAutoMax.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblSkillAutoMax
            // 
            lblSkillAutoMax.AutoSize = true;
            lblSkillAutoMax.Font = new Font("Segoe UI", 9F);
            lblSkillAutoMax.Location = new Point(142, 10);
            lblSkillAutoMax.Name = "lblSkillAutoMax";
            lblSkillAutoMax.Size = new Size(215, 15);
            lblSkillAutoMax.TabIndex = 1;
            lblSkillAutoMax.Text = "Maximum skills suggested per message";
            // 
            // ckSkillAutoSuggest
            // 
            ckSkillAutoSuggest.Dock = DockStyle.Top;
            ckSkillAutoSuggest.Font = new Font("Segoe UI", 9F);
            ckSkillAutoSuggest.Location = new Point(12, 32);
            ckSkillAutoSuggest.Name = "ckSkillAutoSuggest";
            ckSkillAutoSuggest.Size = new Size(366, 26);
            ckSkillAutoSuggest.TabIndex = 0;
            ckSkillAutoSuggest.Text = "Suggest skills matching the user's message";
            ckSkillAutoSuggest.UseVisualStyleBackColor = true;
            // 
            // collapsibleGroupBox20
            // 
            collapsibleGroupBox20.BackColor = Color.FromArgb(37, 38, 42);
            collapsibleGroupBox20.CanCollapse = false;
            collapsibleGroupBox20.Controls.Add(panel58);
            collapsibleGroupBox20.Controls.Add(panel57);
            collapsibleGroupBox20.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            collapsibleGroupBox20.Location = new Point(6, 6);
            collapsibleGroupBox20.Name = "collapsibleGroupBox20";
            collapsibleGroupBox20.Padding = new Padding(12, 32, 12, 10);
            collapsibleGroupBox20.Size = new Size(390, 118);
            collapsibleGroupBox20.TabIndex = 0;
            collapsibleGroupBox20.Text = "Skill List in the System Prompt";
            // 
            // panel58
            // 
            panel58.Controls.Add(numSkillIndexDesc);
            panel58.Controls.Add(lblSkillIndexDesc);
            panel58.Dock = DockStyle.Top;
            panel58.Location = new Point(12, 68);
            panel58.Margin = new Padding(8);
            panel58.Name = "panel58";
            panel58.Padding = new Padding(8);
            panel58.Size = new Size(366, 36);
            panel58.TabIndex = 1;
            // 
            // numSkillIndexDesc
            // 
            numSkillIndexDesc.BackColor = Color.FromArgb(64, 64, 64);
            numSkillIndexDesc.Font = new Font("Segoe UI", 9F);
            numSkillIndexDesc.Location = new Point(11, 6);
            numSkillIndexDesc.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSkillIndexDesc.Minimum = new decimal(new int[] { 40, 0, 0, 0 });
            numSkillIndexDesc.Name = "numSkillIndexDesc";
            numSkillIndexDesc.Padding = new Padding(1);
            numSkillIndexDesc.Size = new Size(117, 23);
            numSkillIndexDesc.TabIndex = 0;
            numSkillIndexDesc.Value = new decimal(new int[] { 220, 0, 0, 0 });
            // 
            // lblSkillIndexDesc
            // 
            lblSkillIndexDesc.AutoSize = true;
            lblSkillIndexDesc.Font = new Font("Segoe UI", 9F);
            lblSkillIndexDesc.Location = new Point(142, 10);
            lblSkillIndexDesc.Name = "lblSkillIndexDesc";
            lblSkillIndexDesc.Size = new Size(225, 15);
            lblSkillIndexDesc.TabIndex = 1;
            lblSkillIndexDesc.Text = "Maximum description length (characters)";
            // 
            // panel57
            // 
            panel57.Controls.Add(numSkillIndexMax);
            panel57.Controls.Add(lblSkillIndexMax);
            panel57.Dock = DockStyle.Top;
            panel57.Location = new Point(12, 32);
            panel57.Margin = new Padding(8);
            panel57.Name = "panel57";
            panel57.Padding = new Padding(8);
            panel57.Size = new Size(366, 36);
            panel57.TabIndex = 0;
            // 
            // numSkillIndexMax
            // 
            numSkillIndexMax.BackColor = Color.FromArgb(64, 64, 64);
            numSkillIndexMax.Font = new Font("Segoe UI", 9F);
            numSkillIndexMax.Location = new Point(11, 6);
            numSkillIndexMax.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numSkillIndexMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSkillIndexMax.Name = "numSkillIndexMax";
            numSkillIndexMax.Padding = new Padding(1);
            numSkillIndexMax.Size = new Size(117, 23);
            numSkillIndexMax.TabIndex = 0;
            numSkillIndexMax.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblSkillIndexMax
            // 
            lblSkillIndexMax.AutoSize = true;
            lblSkillIndexMax.Font = new Font("Segoe UI", 9F);
            lblSkillIndexMax.Location = new Point(142, 10);
            lblSkillIndexMax.Name = "lblSkillIndexMax";
            lblSkillIndexMax.Size = new Size(196, 15);
            lblSkillIndexMax.TabIndex = 1;
            lblSkillIndexMax.Text = "Maximum skills listed in the prompt";
            // 
            // MainButtonStack
            // 
            MainButtonStack.Controls.Add(btApp);
            MainButtonStack.Controls.Add(btOutput);
            MainButtonStack.Controls.Add(btAudio);
            MainButtonStack.Controls.Add(btSkills);
            MainButtonStack.Controls.Add(btTools);
            MainButtonStack.Controls.Add(btWeb);
            MainButtonStack.Controls.Add(brGroup);
            MainButtonStack.Controls.Add(btMemory);
            MainButtonStack.Controls.Add(btCore);
            MainButtonStack.Controls.Add(btBackend);
            MainButtonStack.Dock = DockStyle.Left;
            MainButtonStack.Location = new Point(0, 0);
            MainButtonStack.Name = "MainButtonStack";
            MainButtonStack.Padding = new Padding(4);
            MainButtonStack.Size = new Size(228, 524);
            MainButtonStack.TabIndex = 34;
            // 
            // btApp
            // 
            btApp.BackColor = Color.SlateGray;
            btApp.FlatAppearance.BorderColor = Color.Black;
            btApp.FlatStyle = FlatStyle.Flat;
            btApp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btApp.ForeColor = Color.WhiteSmoke;
            btApp.Location = new Point(4, 319);
            btApp.Name = "btApp";
            btApp.Size = new Size(220, 27);
            btApp.TabIndex = 7;
            btApp.Tag = "no-theme";
            btApp.Text = "Application";
            btApp.UseVisualStyleBackColor = false;
            btApp.Click += btApp_Click;
            // 
            // btOutput
            // 
            btOutput.BackColor = Color.SlateGray;
            btOutput.FlatAppearance.BorderColor = Color.Black;
            btOutput.FlatStyle = FlatStyle.Flat;
            btOutput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btOutput.ForeColor = Color.WhiteSmoke;
            btOutput.Location = new Point(4, 284);
            btOutput.Name = "btOutput";
            btOutput.Size = new Size(220, 27);
            btOutput.TabIndex = 5;
            btOutput.Tag = "no-theme";
            btOutput.Text = "Output Formatting";
            btOutput.UseVisualStyleBackColor = false;
            btOutput.Click += btOutput_Click;
            // 
            // btAudio
            // 
            btAudio.BackColor = Color.SlateGray;
            btAudio.FlatAppearance.BorderColor = Color.Black;
            btAudio.FlatStyle = FlatStyle.Flat;
            btAudio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btAudio.ForeColor = Color.WhiteSmoke;
            btAudio.Location = new Point(4, 249);
            btAudio.Name = "btAudio";
            btAudio.Size = new Size(220, 27);
            btAudio.TabIndex = 8;
            btAudio.Tag = "no-theme";
            btAudio.Text = "Audio Input";
            btAudio.UseVisualStyleBackColor = false;
            btAudio.Click += btAudio_Click;
            // 
            // btSkills
            // 
            btSkills.BackColor = Color.DarkSlateGray;
            btSkills.FlatAppearance.BorderColor = Color.Black;
            btSkills.FlatStyle = FlatStyle.Flat;
            btSkills.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btSkills.ForeColor = Color.WhiteSmoke;
            btSkills.Location = new Point(4, 214);
            btSkills.Name = "btSkills";
            btSkills.Size = new Size(220, 27);
            btSkills.TabIndex = 9;
            btSkills.Tag = "no-theme";
            btSkills.Text = "Skills";
            btSkills.UseVisualStyleBackColor = false;
            btSkills.Click += btSkills_Click;
            // 
            // btTools
            // 
            btTools.BackColor = Color.DarkSlateGray;
            btTools.FlatAppearance.BorderColor = Color.Black;
            btTools.FlatStyle = FlatStyle.Flat;
            btTools.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btTools.ForeColor = Color.WhiteSmoke;
            btTools.Location = new Point(4, 179);
            btTools.Name = "btTools";
            btTools.Size = new Size(220, 27);
            btTools.TabIndex = 6;
            btTools.Tag = "no-theme";
            btTools.Text = "Tool Access";
            btTools.UseVisualStyleBackColor = false;
            btTools.Click += btTools_Click;
            // 
            // btWeb
            // 
            btWeb.BackColor = Color.DarkSlateGray;
            btWeb.FlatAppearance.BorderColor = Color.Black;
            btWeb.FlatStyle = FlatStyle.Flat;
            btWeb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btWeb.ForeColor = Color.WhiteSmoke;
            btWeb.Location = new Point(4, 144);
            btWeb.Name = "btWeb";
            btWeb.Size = new Size(220, 27);
            btWeb.TabIndex = 4;
            btWeb.Tag = "no-theme";
            btWeb.Text = "Web Integration";
            btWeb.UseVisualStyleBackColor = false;
            btWeb.Click += btWeb_Click;
            // 
            // brGroup
            // 
            brGroup.BackColor = Color.DarkSlateGray;
            brGroup.FlatAppearance.BorderColor = Color.Black;
            brGroup.FlatStyle = FlatStyle.Flat;
            brGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            brGroup.ForeColor = Color.WhiteSmoke;
            brGroup.Location = new Point(4, 109);
            brGroup.Name = "brGroup";
            brGroup.Size = new Size(220, 27);
            brGroup.TabIndex = 3;
            brGroup.Tag = "no-theme";
            brGroup.Text = "Group Chat";
            brGroup.UseVisualStyleBackColor = false;
            brGroup.Click += brGroup_Click;
            // 
            // btMemory
            // 
            btMemory.BackColor = Color.DarkSlateGray;
            btMemory.FlatAppearance.BorderColor = Color.Black;
            btMemory.FlatStyle = FlatStyle.Flat;
            btMemory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btMemory.ForeColor = Color.WhiteSmoke;
            btMemory.Location = new Point(4, 74);
            btMemory.Name = "btMemory";
            btMemory.Size = new Size(220, 27);
            btMemory.TabIndex = 2;
            btMemory.Tag = "no-theme";
            btMemory.Text = "Memory Systems";
            btMemory.UseVisualStyleBackColor = false;
            btMemory.Click += btMemory_Click;
            // 
            // btCore
            // 
            btCore.BackColor = Color.CadetBlue;
            btCore.FlatAppearance.BorderColor = Color.Black;
            btCore.FlatStyle = FlatStyle.Flat;
            btCore.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btCore.ForeColor = Color.WhiteSmoke;
            btCore.Location = new Point(4, 39);
            btCore.Name = "btCore";
            btCore.Size = new Size(220, 27);
            btCore.TabIndex = 1;
            btCore.Tag = "no-theme";
            btCore.Text = "Core LLM Settings";
            btCore.UseVisualStyleBackColor = false;
            btCore.Click += btCore_Click;
            // 
            // btBackend
            // 
            btBackend.BackColor = Color.CadetBlue;
            btBackend.FlatAppearance.BorderColor = Color.Black;
            btBackend.FlatStyle = FlatStyle.Flat;
            btBackend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btBackend.ForeColor = Color.Gold;
            btBackend.Location = new Point(4, 4);
            btBackend.Name = "btBackend";
            btBackend.Size = new Size(220, 27);
            btBackend.TabIndex = 0;
            btBackend.Tag = "no-theme";
            btBackend.Text = "Backend Settings";
            btBackend.UseVisualStyleBackColor = false;
            btBackend.Click += btBackend_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 562);
            Controls.Add(MainTab);
            Controls.Add(MainButtonStack);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            Text = "Lethe AI Settings";
            KeyDown += NewSettingsForm_KeyDown;
            panel1.ResumeLayout(false);
            MainTab.ResumeLayout(false);
            tabBackend.ResumeLayout(false);
            collapsibleGroupBox4.ResumeLayout(false);
            verticalStackPanel3.ResumeLayout(false);
            verticalStackPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            collapsibleGroupBox3.ResumeLayout(false);
            collapsibleGroupBox3.PerformLayout();
            collapsibleGroupBox2.ResumeLayout(false);
            collapsibleGroupBox2.PerformLayout();
            tabCore.ResumeLayout(false);
            collapsibleGroupBox16.ResumeLayout(false);
            panel31.ResumeLayout(false);
            panel31.PerformLayout();
            collapsibleGroupBox10.ResumeLayout(false);
            panel28.ResumeLayout(false);
            panel28.PerformLayout();
            panel14.ResumeLayout(false);
            panel14.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            collapsibleGroupBox1.ResumeLayout(false);
            panel36.ResumeLayout(false);
            panel36.PerformLayout();
            tabMemory.ResumeLayout(false);
            collapsibleGroupBox9.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel15.ResumeLayout(false);
            panel15.PerformLayout();
            panel16.ResumeLayout(false);
            panel16.PerformLayout();
            panel17.ResumeLayout(false);
            panel17.PerformLayout();
            collapsibleGroupBox5.ResumeLayout(false);
            collapsibleGroupBox5.PerformLayout();
            collapsibleGroupBox6.ResumeLayout(false);
            panel35.ResumeLayout(false);
            panel35.PerformLayout();
            panel18.ResumeLayout(false);
            panel18.PerformLayout();
            TabGroup.ResumeLayout(false);
            collapsibleGroupBox8.ResumeLayout(false);
            collapsibleGroupBox8.PerformLayout();
            panel19.ResumeLayout(false);
            panel19.PerformLayout();
            tabWeb.ResumeLayout(false);
            collapsibleGroupBox19.ResumeLayout(false);
            collapsibleGroupBox19.PerformLayout();
            panel34.ResumeLayout(false);
            panel34.PerformLayout();
            panel33.ResumeLayout(false);
            panel33.PerformLayout();
            panel32.ResumeLayout(false);
            panel32.PerformLayout();
            collapsibleGroupBox7.ResumeLayout(false);
            collapsibleGroupBox7.PerformLayout();
            panel25.ResumeLayout(false);
            panel25.PerformLayout();
            panel30.ResumeLayout(false);
            panel30.PerformLayout();
            panel20.ResumeLayout(false);
            panel20.PerformLayout();
            tabOutput.ResumeLayout(false);
            collapsibleGroupBox11.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel22.ResumeLayout(false);
            panel22.PerformLayout();
            panel23.ResumeLayout(false);
            panel23.PerformLayout();
            tabAudio.ResumeLayout(false);
            collapsibleGroupBox18.ResumeLayout(false);
            collapsibleGroupBox18.PerformLayout();
            collapsibleGroupBox17.ResumeLayout(false);
            collapsibleGroupBox17.PerformLayout();
            tabTools.ResumeLayout(false);
            tabTools.PerformLayout();
            collapsibleGroupBox15.ResumeLayout(false);
            collapsibleGroupBox15.PerformLayout();
            panel27.ResumeLayout(false);
            panel27.PerformLayout();
            panel26.ResumeLayout(false);
            panel26.PerformLayout();
            collapsibleGroupBox14.ResumeLayout(false);
            tabApp.ResumeLayout(false);
            collapsibleGroupBox13.ResumeLayout(false);
            collapsibleGroupBox12.ResumeLayout(false);
            collapsibleGroupBox12.PerformLayout();
            tabSkills.ResumeLayout(false);
            collapsibleGroupBox23.ResumeLayout(false);
            collapsibleGroupBox22.ResumeLayout(false);
            panel52.ResumeLayout(false);
            panel52.PerformLayout();
            panel51.ResumeLayout(false);
            panel51.PerformLayout();
            collapsibleGroupBox21.ResumeLayout(false);
            panel56.ResumeLayout(false);
            panel56.PerformLayout();
            panel55.ResumeLayout(false);
            panel55.PerformLayout();
            panel54.ResumeLayout(false);
            panel54.PerformLayout();
            collapsibleGroupBox20.ResumeLayout(false);
            panel58.ResumeLayout(false);
            panel58.PerformLayout();
            panel57.ResumeLayout(false);
            panel57.PerformLayout();
            MainButtonStack.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Controls.ModernTabControl MainTab;
        private TabPage tabBackend;
        private TabPage tabCore;
        private TabPage tabMemory;
        private TabPage TabGroup;
        private TabPage tabWeb;
        private TabPage tabOutput;
        private Controls.CollapsibleGroupBox collapsibleGroupBox1;
        private Controls.ModernCheckBox ckForceInternalGram;
        private Controls.ModernCheckBox ckNoPastInserts;
        private Controls.ModernCheckBox ck_hallusafe;
        private Controls.ModernCheckBox ck_sysrag;
        private Controls.CollapsibleGroupBox collapsibleGroupBox2;
        private Label label1;
        private Label label2;
        private Controls.ModernComboBox cbParallel;
        private Controls.ModernComboBox cbChatAllowPrefill;
        private Panel panel3;
        private Controls.VerticalStackPanel MainButtonStack;
        private Button btBackend;
        private Button btWeb;
        private Button brGroup;
        private Button btMemory;
        private Button btCore;
        private Button btOutput;
        private Button btTools;
        private Button btSkills;
        private TabPage tabSkills;
        private Controls.CollapsibleGroupBox collapsibleGroupBox20;
        private Controls.CollapsibleGroupBox collapsibleGroupBox21;
        private Controls.CollapsibleGroupBox collapsibleGroupBox22;
        private Controls.CollapsibleGroupBox collapsibleGroupBox23;
        private Panel panel51;
        private Panel panel52;
        private Panel panel54;
        private Panel panel55;
        private Panel panel56;
        private Panel panel57;
        private Panel panel58;
        private Controls.ModernNumericUpDown numSkillMaxContent;
        private Controls.ModernNumericUpDown numSkillMaxCount;
        private Controls.ModernNumericUpDown numSkillAutoMax;
        private Controls.ModernNumericUpDown numSkillAutoChars;
        private Controls.ModernNumericUpDown numSkillCutoff;
        private Controls.ModernNumericUpDown numSkillIndexMax;
        private Controls.ModernNumericUpDown numSkillIndexDesc;
        private Controls.ModernCheckBox ckSkillAllowWrites;
        private Controls.ModernCheckBox ckSkillPlainDraft;
        private Controls.ModernCheckBox ckSkillAutoSuggest;
        private Controls.ModernCheckBox ckSkillEmbeddings;
        private Label lblSkillMaxContent;
        private Label lblSkillMaxCount;
        private Label lblSkillAutoMax;
        private Label lblSkillAutoChars;
        private Label lblSkillCutoff;
        private Label lblSkillIndexMax;
        private Label lblSkillIndexDesc;
        private Label lblSkillHint;
        private Button bt_skilleditor;
        private Button bt_skillfolder;
        private Button bt_skillreload;
        private TabPage tabTools;
        private TabPage tabApp;
        private Controls.CollapsibleGroupBox collapsibleGroupBox10;
        private Panel panel14;
        private Controls.ModernNumericUpDown num_ImgCount;
        private Label label18;
        private Panel panel9;
        private Controls.ModernNumericUpDown num_imgEmbed;
        private Label label19;
        private Button btApp;
        private Controls.CollapsibleGroupBox collapsibleGroupBox3;
        private TextBox edLlamaPath;
        private Label label5;
        private Controls.ModernCheckBox ckManagedLlama;
        private Button btFindLlamaExe;
        private Button btModelFolders;
        private Controls.CollapsibleGroupBox collapsibleGroupBox4;
        private Controls.VerticalStackPanel verticalStackPanel3;
        private Controls.VerticalStackPanel verticalStackPanel2;
        private Panel panel5;
        private Controls.ModernNumericUpDown numLlamaPort;
        private Label label6;
        private Panel panel6;
        private Controls.ModernNumericUpDown numLlamaThreads;
        private Label label7;
        private Panel panel10;
        private Controls.ModernNumericUpDown numLlamaReasonBudget;
        private Label label10;
        private Panel panel8;
        private Controls.ModernNumericUpDown numLlamaContext;
        private Label label9;
        private Panel panel7;
        private Controls.ModernNumericUpDown numLlamaLayers;
        private Label label8;
        private Panel panel11;
        private Label label14;
        private Controls.ModernComboBox cbLlamaFlash;
        private Panel panel12;
        private Controls.ModernComboBox cbLlamaReason;
        private Label label15;
        private Controls.ModernCheckBox ckLlamaMMap;
        private Controls.ModernCheckBox ckLlamaMLock;
        private Controls.ModernCheckBox ckLlamaKV;
        private Controls.ModernCheckBox ckLlamaProps;
        private Controls.ModernCheckBox ckLlamaMMProj;
        private Controls.ModernCheckBox ckLlamaJinja;
        private Controls.CollapsibleGroupBox collapsibleGroupBox9;
        private Panel panel13;
        private Controls.ModernNumericUpDown numFactSuper;
        private Label label17;
        private Panel panel15;
        private Controls.ModernNumericUpDown numFactRetrieval;
        private Label label16;
        private Panel panel16;
        private Controls.ModernNumericUpDown numFactDedup;
        private Label label20;
        private Panel panel17;
        private Controls.ModernNumericUpDown numFactTokens;
        private Label label21;
        private Controls.ModernCheckBox ckFactRetrieval;
        private Controls.CollapsibleGroupBox collapsibleGroupBox5;
        private Controls.ModernNumericUpDown numWIEntries;
        private Label label22;
        private Controls.ModernCheckBox ckThirdPerson;
        private Label label23;
        private Controls.ModernNumericUpDown num_ragM;
        private Controls.ModernComboBox cb_ragheuristic;
        private Label label24;
        private Controls.ModernNumericUpDown num_ragcutoff;
        private Label label25;
        private Label label26;
        private Controls.ModernNumericUpDown num_ragindex;
        private Controls.ModernNumericUpDown num_ragmaxretrieve;
        private Label label27;
        private Controls.CollapsibleGroupBox collapsibleGroupBox6;
        private Controls.ModernCheckBox ckDetailedSum;
        private Controls.ModernCheckBox mck_cutmiddle;
        private Controls.ModernComboBox cb_pastsession;
        private Label label65;
        private Panel panel18;
        private Controls.ModernNumericUpDown num_memtokens;
        private Label label32;
        private Controls.ModernCheckBox ck_sessionmemory;
        private Controls.CollapsibleGroupBox collapsibleGroupBox8;
        private Controls.ModernCheckBox ckGroupCommit;
        private Controls.ModernCheckBox ckGroupAltern;
        private Controls.ModernComboBox cbGroupSessionStrategy;
        private Label label28;
        private Panel panel19;
        private Controls.ModernNumericUpDown numGroupQueue;
        private Label label29;
        private Controls.ModernComboBox ckGroupRouting;
        private Label label30;
        private Controls.CollapsibleGroupBox collapsibleGroupBox7;
        private Panel panel20;
        private Controls.ModernCheckBox ck_alwayswebsearch;
        private Controls.ModernCheckBox ck_searchextract;
        private Label label33;
        private Panel panel21;
        private Controls.ModernComboBox cb_searchapi;
        private Label label34;
        private Controls.CollapsibleGroupBox collapsibleGroupBox11;
        private Controls.ModernCheckBox ckParenthesizeToItalic;
        private Controls.ModernCheckBox ck_lastparaphfilter;
        private Controls.ModernCheckBox ckDelStartSlop;
        private Controls.ModernCheckBox ck_fixasterix;
        private Controls.ModernCheckBox ck_oneparagraph;
        private Controls.ModernCheckBox ck_remlastsentence;
        private Controls.ModernCheckBox ck_unbold;
        private Controls.ModernCheckBox ck_noquotes;
        private Controls.ModernCheckBox ck_fixquotes;
        private Controls.ModernCheckBox ck_noemphasisword;
        private Panel panel22;
        private Label label62;
        private Controls.ModernNumericUpDown num_italicratio;
        private Label label63;
        private Controls.ModernNumericUpDown num_removeitalicmaxword;
        private Controls.ModernCheckBox ck_reduceitalic;
        private Panel panel23;
        private TextBox ed_sloplist;
        private Label label61;
        private Controls.ModernNumericUpDown num_antislopchance;
        private Controls.ModernCheckBox ck_antislop;
        private Controls.CollapsibleGroupBox collapsibleGroupBox12;
        private Controls.ModernComboBox mcbSkin;
        private Controls.ModernCheckBox ck_forcePW;
        private Controls.ModernCheckBox ckShowHidden;
        private Controls.ModernNumericUpDown num_msgcount;
        private Label label31;
        private Label label35;
        private Controls.ModernNumericUpDown num_fontsize;
        private Label label36;
        private Panel panel24;
        private Controls.ModernComboBox cb_background;
        private Label label37;
        private Controls.CollapsibleGroupBox collapsibleGroupBox13;
        private Button bt_chattosessions;
        private Button bt_ImportSTChat;
        private Button bt_importworld;
        private ToolTip HelptoolTip;
        private OpenFileDialog openFileDialog1;
        private Panel panel25;
        private Controls.ModernNumericUpDown numWebSearchDetailedMaxLength;
        private Label label39;
        private Controls.CollapsibleGroupBox collapsibleGroupBox14;
        private Controls.ModernCheckedListBox cklToolsets;
        private Controls.ModernCheckBox ckAllowtools;
        private Controls.CollapsibleGroupBox collapsibleGroupBox15;
        private Panel panel26;
        private Controls.ModernNumericUpDown numToolLimit;
        private Label label42;
        private Panel panel27;
        private Controls.ModernNumericUpDown numToolMemory;
        private Label label43;
        private TextBox edToolinfo;
        private Button btToolSettings;
        private Controls.ModernCheckBox ckToolAlwaysAsk;
        private Panel panel28;
        private Controls.ModernNumericUpDown numImageRes;
        private Label label40;
        private Panel panel29;
        private Controls.ModernComboBox cbDefaultCompletion;
        private Label label4;
        private Controls.CollapsibleGroupBox collapsibleGroupBox16;
        private Panel panel31;
        private Controls.ModernNumericUpDown numAFKDelay;
        private Label label41;
        private Controls.ModernCheckBox ckGroupThinkPrompt;
        private Controls.ModernCheckBox ckFactRoleplay;
        private Controls.ModernCheckBox ckUseIkLlama;
        private Panel panel2;
        private Controls.ModernComboBox cbLlamaKV;
        private Label label3;
        private Controls.ModernCheckBox ck_backendbostoken;
        private Button btAudio;
        private TabPage tabAudio;
        private Controls.CollapsibleGroupBox collapsibleGroupBox17;
        private Controls.ModernCheckBox ck_audioenabled;
        private Controls.ModernCheckBox ck_audiodynamic;
        private Controls.ModernComboBox cb_audiolanguage;
        private Label label11;
        private Controls.CollapsibleGroupBox collapsibleGroupBox18;
        private Label label38;
        private Controls.ModernComboBox cb_audiomodel;
        private Label label12;
        private Controls.ModernNumericUpDown num_audiotimeout;
        private Label label44;
        private Controls.ModernNumericUpDown num_audioSilenceThreshold;
        private Panel panel4;
        private Label label13;
        private Controls.ModernNumericUpDown numEmojiBaseRemoval;
        private Label label45;
        private Controls.ModernNumericUpDown numEmojiRemovalEscalation;
        private Controls.ModernCheckBox ckEmojiRemoval;
        private Panel panel30;
        private Controls.ModernNumericUpDown numWebResultPerSearch;
        private Label label46;
        private TextBox ed_searchkey;
        private Controls.CollapsibleGroupBox collapsibleGroupBox19;
        private Panel panel32;
        private Controls.ModernNumericUpDown numDeepSearchMinRound;
        private Label label48;
        private Label label47;
        private Label label50;
        private Controls.ModernNumericUpDown numDeepSearchMaxRound;
        private Label label49;
        private Controls.ModernNumericUpDown numDeepSearchSearchRound;
        private Label label51;
        private Panel panel34;
        private Controls.ModernNumericUpDown numDeepSearchRuntime;
        private Label label53;
        private Panel panel33;
        private Controls.ModernNumericUpDown numDeepSearchSynthesis;
        private Label label52;
        private Controls.ModernCheckBox ckMergeSysMessages;
        private Panel panel35;
        private Controls.ModernNumericUpDown num_longterm;
        private Label label54;
        private Panel panel36;
        private Controls.ModernNumericUpDown num_preservethinkingcount;
        private Label label55;
        private Controls.ModernCheckBox ck_preservethinking;
        private TextBox edToolInstruct;
        private Label label56;
    }
}