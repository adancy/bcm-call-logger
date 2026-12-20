namespace BCMCallLogger
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPageHome = new System.Windows.Forms.TabPage();
            this.pnlWarning = new System.Windows.Forms.Panel();
            this.lblWarning = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.grpDBOptions = new System.Windows.Forms.GroupBox();
            this.lblLogLocValue = new System.Windows.Forms.Label();
            this.lblLogLocation = new System.Windows.Forms.Label();
            this.lblDBLocValue = new System.Windows.Forms.Label();
            this.lblDBLocation = new System.Windows.Forms.Label();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblTotalTimeInValue = new System.Windows.Forms.Label();
            this.lblTotalMinsIn = new System.Windows.Forms.Label();
            this.lblTotalTimeOutValue = new System.Windows.Forms.Label();
            this.lblTotalMinsOut = new System.Windows.Forms.Label();
            this.lblNumFilesValue = new System.Windows.Forms.Label();
            this.lblNumDays = new System.Windows.Forms.Label();
            this.lblNumCallsValue = new System.Windows.Forms.Label();
            this.lblNumCalls = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabPageReporting = new System.Windows.Forms.TabPage();
            this.grpReporting = new System.Windows.Forms.GroupBox();
            this.cmdCallDetail = new System.Windows.Forms.Button();
            this.lblChooseReport = new System.Windows.Forms.Label();
            this.cmbAdvancedReport = new System.Windows.Forms.ComboBox();
            this.cmdAdvanced = new System.Windows.Forms.Button();
            this.cmdReport = new System.Windows.Forms.Button();
            this.grpReportCallTypes = new System.Windows.Forms.GroupBox();
            this.chkCallFilterIncomingTransferred = new System.Windows.Forms.CheckBox();
            this.radCallFilterOutgoing = new System.Windows.Forms.RadioButton();
            this.radCallFilterIncoming = new System.Windows.Forms.RadioButton();
            this.radCallFilterAll = new System.Windows.Forms.RadioButton();
            this.grpReportTimePeriod = new System.Windows.Forms.GroupBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblBetweenAnd = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.radPeriodBetween = new System.Windows.Forms.RadioButton();
            this.radPeriodMonth = new System.Windows.Forms.RadioButton();
            this.radPeriodAll = new System.Windows.Forms.RadioButton();
            this.tabPageCallData = new System.Windows.Forms.TabPage();
            this.grpProcessBatch = new System.Windows.Forms.GroupBox();
            this.cmdProcessSelected = new System.Windows.Forms.Button();
            this.progProcessing = new System.Windows.Forms.ProgressBar();
            this.clistFilesToProcess = new System.Windows.Forms.CheckedListBox();
            this.grpProcessIndividualFile = new System.Windows.Forms.GroupBox();
            this.pnlDateFormat = new System.Windows.Forms.Panel();
            this.radDateFormatAuto = new System.Windows.Forms.RadioButton();
            this.radDateFormatUS = new System.Windows.Forms.RadioButton();
            this.lblDateFormat = new System.Windows.Forms.Label();
            this.radDateFormatUK = new System.Windows.Forms.RadioButton();
            this.pnlIndividualProcessType = new System.Windows.Forms.Panel();
            this.radAvayaIPOffice = new System.Windows.Forms.RadioButton();
            this.radAutoFormat = new System.Windows.Forms.RadioButton();
            this.lblLogFormat = new System.Windows.Forms.Label();
            this.radSL1 = new System.Windows.Forms.RadioButton();
            this.radNorstarRealTime = new System.Windows.Forms.RadioButton();
            this.radNorstarAll = new System.Windows.Forms.RadioButton();
            this.cmdProcessFile = new System.Windows.Forms.Button();
            this.cmdSelectFileToProcess = new System.Windows.Forms.Button();
            this.txtFileToProcess = new System.Windows.Forms.TextBox();
            this.tabPageSettings = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmdRunSetupWizard = new System.Windows.Forms.Button();
            this.cmdAdvancedDatabase = new System.Windows.Forms.Button();
            this.cmdCreateDB = new System.Windows.Forms.Button();
            this.cmdSetLogLocation = new System.Windows.Forms.Button();
            this.cmdOpenDB = new System.Windows.Forms.Button();
            this.lblLogLocationValue = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDBLocationValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ofdDatabase = new System.Windows.Forms.OpenFileDialog();
            this.fldLogLocation = new System.Windows.Forms.FolderBrowserDialog();
            this.saveDatabase = new System.Windows.Forms.SaveFileDialog();
            this.mnuMain.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabPageHome.SuspendLayout();
            this.pnlWarning.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.grpDBOptions.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.tabPageReporting.SuspendLayout();
            this.grpReporting.SuspendLayout();
            this.grpReportCallTypes.SuspendLayout();
            this.grpReportTimePeriod.SuspendLayout();
            this.tabPageCallData.SuspendLayout();
            this.grpProcessBatch.SuspendLayout();
            this.grpProcessIndividualFile.SuspendLayout();
            this.pnlDateFormat.SuspendLayout();
            this.pnlIndividualProcessType.SuspendLayout();
            this.tabPageSettings.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuMain
            // 
            this.mnuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuHelp});
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.mnuMain.Size = new System.Drawing.Size(637, 28);
            this.mnuMain.TabIndex = 0;
            this.mnuMain.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(44, 24);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(108, 26);
            this.mnuFileExit.Text = "E&xit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHelpAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(53, 24);
            this.mnuHelp.Text = "&Help";
            // 
            // mnuHelpAbout
            // 
            this.mnuHelpAbout.Name = "mnuHelpAbout";
            this.mnuHelpAbout.Size = new System.Drawing.Size(125, 26);
            this.mnuHelpAbout.Text = "&About";
            this.mnuHelpAbout.Click += new System.EventHandler(this.mnuHelpAbout_Click);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(35, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(108, 26);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(125, 26);
            this.aboutToolStripMenuItem.Text = "A&bout";
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabPageHome);
            this.tabMain.Controls.Add(this.tabPageReporting);
            this.tabMain.Controls.Add(this.tabPageCallData);
            this.tabMain.Controls.Add(this.tabPageSettings);
            this.tabMain.Location = new System.Drawing.Point(0, 33);
            this.tabMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(636, 460);
            this.tabMain.TabIndex = 1;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tabPageHome
            // 
            this.tabPageHome.Controls.Add(this.pnlWarning);
            this.tabPageHome.Controls.Add(this.grpDBOptions);
            this.tabPageHome.Controls.Add(this.grpStats);
            this.tabPageHome.Controls.Add(this.lblWelcome);
            this.tabPageHome.Location = new System.Drawing.Point(4, 25);
            this.tabPageHome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageHome.Name = "tabPageHome";
            this.tabPageHome.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageHome.Size = new System.Drawing.Size(628, 431);
            this.tabPageHome.TabIndex = 0;
            this.tabPageHome.Text = "Home";
            this.tabPageHome.UseVisualStyleBackColor = true;
            // 
            // pnlWarning
            // 
            this.pnlWarning.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWarning.Controls.Add(this.lblWarning);
            this.pnlWarning.Controls.Add(this.picIcon);
            this.pnlWarning.Location = new System.Drawing.Point(13, 50);
            this.pnlWarning.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlWarning.Name = "pnlWarning";
            this.pnlWarning.Size = new System.Drawing.Size(597, 23);
            this.pnlWarning.TabIndex = 3;
            this.pnlWarning.Visible = false;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.Font = new System.Drawing.Font("Arial", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWarning.Location = new System.Drawing.Point(31, 4);
            this.lblWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(501, 15);
            this.lblWarning.TabIndex = 1;
            this.lblWarning.Text = "No database has been selected. You must choose or create a database before contin" +
    "uing.";
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picIcon
            // 
            this.picIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.picIcon.Location = new System.Drawing.Point(0, 0);
            this.picIcon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(27, 21);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIcon.TabIndex = 0;
            this.picIcon.TabStop = false;
            // 
            // grpDBOptions
            // 
            this.grpDBOptions.Controls.Add(this.lblLogLocValue);
            this.grpDBOptions.Controls.Add(this.lblLogLocation);
            this.grpDBOptions.Controls.Add(this.lblDBLocValue);
            this.grpDBOptions.Controls.Add(this.lblDBLocation);
            this.grpDBOptions.Location = new System.Drawing.Point(13, 86);
            this.grpDBOptions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDBOptions.Name = "grpDBOptions";
            this.grpDBOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDBOptions.Size = new System.Drawing.Size(597, 146);
            this.grpDBOptions.TabIndex = 2;
            this.grpDBOptions.TabStop = false;
            this.grpDBOptions.Text = "Settings";
            // 
            // lblLogLocValue
            // 
            this.lblLogLocValue.AutoSize = true;
            this.lblLogLocValue.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogLocValue.Location = new System.Drawing.Point(8, 112);
            this.lblLogLocValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogLocValue.Name = "lblLogLocValue";
            this.lblLogLocValue.Size = new System.Drawing.Size(34, 16);
            this.lblLogLocValue.TabIndex = 9;
            this.lblLogLocValue.Text = "[loc]";
            this.lblLogLocValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLogLocation
            // 
            this.lblLogLocation.AutoSize = true;
            this.lblLogLocation.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogLocation.Location = new System.Drawing.Point(8, 81);
            this.lblLogLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogLocation.Name = "lblLogLocation";
            this.lblLogLocation.Size = new System.Drawing.Size(197, 19);
            this.lblLogLocation.TabIndex = 8;
            this.lblLogLocation.Text = "BCM Log File Location :";
            // 
            // lblDBLocValue
            // 
            this.lblDBLocValue.AutoSize = true;
            this.lblDBLocValue.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBLocValue.Location = new System.Drawing.Point(8, 50);
            this.lblDBLocValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDBLocValue.Name = "lblDBLocValue";
            this.lblDBLocValue.Size = new System.Drawing.Size(34, 16);
            this.lblDBLocValue.TabIndex = 7;
            this.lblDBLocValue.Text = "[loc]";
            this.lblDBLocValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDBLocation
            // 
            this.lblDBLocation.AutoSize = true;
            this.lblDBLocation.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBLocation.Location = new System.Drawing.Point(8, 20);
            this.lblDBLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDBLocation.Name = "lblDBLocation";
            this.lblDBLocation.Size = new System.Drawing.Size(166, 19);
            this.lblDBLocation.TabIndex = 6;
            this.lblDBLocation.Text = "Database Location :";
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.lblTotalTimeInValue);
            this.grpStats.Controls.Add(this.lblTotalMinsIn);
            this.grpStats.Controls.Add(this.lblTotalTimeOutValue);
            this.grpStats.Controls.Add(this.lblTotalMinsOut);
            this.grpStats.Controls.Add(this.lblNumFilesValue);
            this.grpStats.Controls.Add(this.lblNumDays);
            this.grpStats.Controls.Add(this.lblNumCallsValue);
            this.grpStats.Controls.Add(this.lblNumCalls);
            this.grpStats.Location = new System.Drawing.Point(13, 240);
            this.grpStats.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpStats.Name = "grpStats";
            this.grpStats.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpStats.Size = new System.Drawing.Size(599, 153);
            this.grpStats.TabIndex = 1;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Quick Stats";
            // 
            // lblTotalTimeInValue
            // 
            this.lblTotalTimeInValue.AutoSize = true;
            this.lblTotalTimeInValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTimeInValue.Location = new System.Drawing.Point(348, 112);
            this.lblTotalTimeInValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalTimeInValue.Name = "lblTotalTimeInValue";
            this.lblTotalTimeInValue.Size = new System.Drawing.Size(32, 19);
            this.lblTotalTimeInValue.TabIndex = 10;
            this.lblTotalTimeInValue.Text = "n/a";
            // 
            // lblTotalMinsIn
            // 
            this.lblTotalMinsIn.AutoSize = true;
            this.lblTotalMinsIn.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMinsIn.Location = new System.Drawing.Point(67, 112);
            this.lblTotalMinsIn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalMinsIn.Name = "lblTotalMinsIn";
            this.lblTotalMinsIn.Size = new System.Drawing.Size(176, 19);
            this.lblTotalMinsIn.TabIndex = 9;
            this.lblTotalMinsIn.Text = "Total Time Incoming :";
            // 
            // lblTotalTimeOutValue
            // 
            this.lblTotalTimeOutValue.AutoSize = true;
            this.lblTotalTimeOutValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTimeOutValue.Location = new System.Drawing.Point(348, 81);
            this.lblTotalTimeOutValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalTimeOutValue.Name = "lblTotalTimeOutValue";
            this.lblTotalTimeOutValue.Size = new System.Drawing.Size(32, 19);
            this.lblTotalTimeOutValue.TabIndex = 8;
            this.lblTotalTimeOutValue.Text = "n/a";
            // 
            // lblTotalMinsOut
            // 
            this.lblTotalMinsOut.AutoSize = true;
            this.lblTotalMinsOut.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMinsOut.Location = new System.Drawing.Point(67, 81);
            this.lblTotalMinsOut.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalMinsOut.Name = "lblTotalMinsOut";
            this.lblTotalMinsOut.Size = new System.Drawing.Size(178, 19);
            this.lblTotalMinsOut.TabIndex = 7;
            this.lblTotalMinsOut.Text = "Total Time Outgoing :";
            // 
            // lblNumFilesValue
            // 
            this.lblNumFilesValue.AutoSize = true;
            this.lblNumFilesValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumFilesValue.Location = new System.Drawing.Point(348, 50);
            this.lblNumFilesValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumFilesValue.Name = "lblNumFilesValue";
            this.lblNumFilesValue.Size = new System.Drawing.Size(32, 19);
            this.lblNumFilesValue.TabIndex = 6;
            this.lblNumFilesValue.Text = "n/a";
            // 
            // lblNumDays
            // 
            this.lblNumDays.AutoSize = true;
            this.lblNumDays.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumDays.Location = new System.Drawing.Point(67, 50);
            this.lblNumDays.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumDays.Name = "lblNumDays";
            this.lblNumDays.Size = new System.Drawing.Size(246, 19);
            this.lblNumDays.TabIndex = 5;
            this.lblNumDays.Text = "Total Number of Files Parsed :";
            // 
            // lblNumCallsValue
            // 
            this.lblNumCallsValue.AutoSize = true;
            this.lblNumCallsValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumCallsValue.Location = new System.Drawing.Point(348, 20);
            this.lblNumCallsValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumCallsValue.Name = "lblNumCallsValue";
            this.lblNumCallsValue.Size = new System.Drawing.Size(32, 19);
            this.lblNumCallsValue.TabIndex = 4;
            this.lblNumCallsValue.Text = "n/a";
            // 
            // lblNumCalls
            // 
            this.lblNumCalls.AutoSize = true;
            this.lblNumCalls.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumCalls.Location = new System.Drawing.Point(67, 20);
            this.lblNumCalls.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumCalls.Name = "lblNumCalls";
            this.lblNumCalls.Size = new System.Drawing.Size(252, 19);
            this.lblNumCalls.TabIndex = 3;
            this.lblNumCalls.Text = "Total Number of Calls Logged :";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(8, 16);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(324, 32);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "BCM Call Logger";
            // 
            // tabPageReporting
            // 
            this.tabPageReporting.Controls.Add(this.grpReporting);
            this.tabPageReporting.Location = new System.Drawing.Point(4, 25);
            this.tabPageReporting.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageReporting.Name = "tabPageReporting";
            this.tabPageReporting.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageReporting.Size = new System.Drawing.Size(628, 431);
            this.tabPageReporting.TabIndex = 1;
            this.tabPageReporting.Text = "Reporting";
            this.tabPageReporting.UseVisualStyleBackColor = true;
            // 
            // grpReporting
            // 
            this.grpReporting.Controls.Add(this.cmdCallDetail);
            this.grpReporting.Controls.Add(this.lblChooseReport);
            this.grpReporting.Controls.Add(this.cmbAdvancedReport);
            this.grpReporting.Controls.Add(this.cmdAdvanced);
            this.grpReporting.Controls.Add(this.cmdReport);
            this.grpReporting.Controls.Add(this.grpReportCallTypes);
            this.grpReporting.Controls.Add(this.grpReportTimePeriod);
            this.grpReporting.Location = new System.Drawing.Point(11, 7);
            this.grpReporting.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReporting.Name = "grpReporting";
            this.grpReporting.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReporting.Size = new System.Drawing.Size(605, 385);
            this.grpReporting.TabIndex = 0;
            this.grpReporting.TabStop = false;
            this.grpReporting.Text = "Call List / Report Options";
            // 
            // cmdCallDetail
            // 
            this.cmdCallDetail.Location = new System.Drawing.Point(466, 341);
            this.cmdCallDetail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdCallDetail.Name = "cmdCallDetail";
            this.cmdCallDetail.Size = new System.Drawing.Size(127, 28);
            this.cmdCallDetail.TabIndex = 6;
            this.cmdCallDetail.Text = "&Call Detail (New)";
            this.cmdCallDetail.UseVisualStyleBackColor = true;
            this.cmdCallDetail.Visible = false;
            this.cmdCallDetail.Click += new System.EventHandler(this.cmdCallDetail_Click);
            // 
            // lblChooseReport
            // 
            this.lblChooseReport.AutoSize = true;
            this.lblChooseReport.Location = new System.Drawing.Point(12, 347);
            this.lblChooseReport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChooseReport.Name = "lblChooseReport";
            this.lblChooseReport.Size = new System.Drawing.Size(103, 17);
            this.lblChooseReport.TabIndex = 5;
            this.lblChooseReport.Text = "Choose Report";
            // 
            // cmbAdvancedReport
            // 
            this.cmbAdvancedReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdvancedReport.FormattingEnabled = true;
            this.cmbAdvancedReport.Items.AddRange(new object[] {
            "Overview Report",
            "Extension Summary Report",
            "Line Summary Report",
            "Call Detail Report"});
            this.cmbAdvancedReport.Location = new System.Drawing.Point(124, 343);
            this.cmbAdvancedReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbAdvancedReport.Name = "cmbAdvancedReport";
            this.cmbAdvancedReport.Size = new System.Drawing.Size(184, 24);
            this.cmbAdvancedReport.TabIndex = 4;
            // 
            // cmdAdvanced
            // 
            this.cmdAdvanced.Location = new System.Drawing.Point(323, 341);
            this.cmdAdvanced.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdAdvanced.Name = "cmdAdvanced";
            this.cmdAdvanced.Size = new System.Drawing.Size(127, 28);
            this.cmdAdvanced.TabIndex = 3;
            this.cmdAdvanced.Text = "&Display Report";
            this.cmdAdvanced.UseVisualStyleBackColor = true;
            this.cmdAdvanced.Click += new System.EventHandler(this.cmdAdvanced_Click);
            // 
            // cmdReport
            // 
            this.cmdReport.Location = new System.Drawing.Point(120, 298);
            this.cmdReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdReport.Name = "cmdReport";
            this.cmdReport.Size = new System.Drawing.Size(127, 28);
            this.cmdReport.TabIndex = 2;
            this.cmdReport.Text = "&Display Calls";
            this.cmdReport.UseVisualStyleBackColor = true;
            this.cmdReport.Click += new System.EventHandler(this.cmdReport_Click);
            // 
            // grpReportCallTypes
            // 
            this.grpReportCallTypes.Controls.Add(this.chkCallFilterIncomingTransferred);
            this.grpReportCallTypes.Controls.Add(this.radCallFilterOutgoing);
            this.grpReportCallTypes.Controls.Add(this.radCallFilterIncoming);
            this.grpReportCallTypes.Controls.Add(this.radCallFilterAll);
            this.grpReportCallTypes.Location = new System.Drawing.Point(8, 150);
            this.grpReportCallTypes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReportCallTypes.Name = "grpReportCallTypes";
            this.grpReportCallTypes.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReportCallTypes.Size = new System.Drawing.Size(588, 140);
            this.grpReportCallTypes.TabIndex = 1;
            this.grpReportCallTypes.TabStop = false;
            this.grpReportCallTypes.Text = "Call Types";
            // 
            // chkCallFilterIncomingTransferred
            // 
            this.chkCallFilterIncomingTransferred.AutoSize = true;
            this.chkCallFilterIncomingTransferred.Location = new System.Drawing.Point(52, 80);
            this.chkCallFilterIncomingTransferred.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCallFilterIncomingTransferred.Name = "chkCallFilterIncomingTransferred";
            this.chkCallFilterIncomingTransferred.Size = new System.Drawing.Size(473, 21);
            this.chkCallFilterIncomingTransferred.TabIndex = 3;
            this.chkCallFilterIncomingTransferred.Text = "Include incoming calls that have been transferred in by another station";
            this.chkCallFilterIncomingTransferred.UseVisualStyleBackColor = true;
            // 
            // radCallFilterOutgoing
            // 
            this.radCallFilterOutgoing.AutoSize = true;
            this.radCallFilterOutgoing.Location = new System.Drawing.Point(8, 108);
            this.radCallFilterOutgoing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radCallFilterOutgoing.Name = "radCallFilterOutgoing";
            this.radCallFilterOutgoing.Size = new System.Drawing.Size(120, 21);
            this.radCallFilterOutgoing.TabIndex = 2;
            this.radCallFilterOutgoing.Text = "Outgoing Only";
            this.radCallFilterOutgoing.UseVisualStyleBackColor = true;
            // 
            // radCallFilterIncoming
            // 
            this.radCallFilterIncoming.AutoSize = true;
            this.radCallFilterIncoming.Location = new System.Drawing.Point(8, 52);
            this.radCallFilterIncoming.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radCallFilterIncoming.Name = "radCallFilterIncoming";
            this.radCallFilterIncoming.Size = new System.Drawing.Size(118, 21);
            this.radCallFilterIncoming.TabIndex = 1;
            this.radCallFilterIncoming.Text = "Incoming Only";
            this.radCallFilterIncoming.UseVisualStyleBackColor = true;
            // 
            // radCallFilterAll
            // 
            this.radCallFilterAll.AutoSize = true;
            this.radCallFilterAll.Checked = true;
            this.radCallFilterAll.Location = new System.Drawing.Point(8, 23);
            this.radCallFilterAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radCallFilterAll.Name = "radCallFilterAll";
            this.radCallFilterAll.Size = new System.Drawing.Size(78, 21);
            this.radCallFilterAll.TabIndex = 0;
            this.radCallFilterAll.TabStop = true;
            this.radCallFilterAll.Text = "All Calls";
            this.radCallFilterAll.UseVisualStyleBackColor = true;
            // 
            // grpReportTimePeriod
            // 
            this.grpReportTimePeriod.Controls.Add(this.dtpTo);
            this.grpReportTimePeriod.Controls.Add(this.lblBetweenAnd);
            this.grpReportTimePeriod.Controls.Add(this.dtpFrom);
            this.grpReportTimePeriod.Controls.Add(this.radPeriodBetween);
            this.grpReportTimePeriod.Controls.Add(this.radPeriodMonth);
            this.grpReportTimePeriod.Controls.Add(this.radPeriodAll);
            this.grpReportTimePeriod.Location = new System.Drawing.Point(8, 23);
            this.grpReportTimePeriod.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReportTimePeriod.Name = "grpReportTimePeriod";
            this.grpReportTimePeriod.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpReportTimePeriod.Size = new System.Drawing.Size(589, 116);
            this.grpReportTimePeriod.TabIndex = 0;
            this.grpReportTimePeriod.TabStop = false;
            this.grpReportTimePeriod.Text = "Time Period";
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(327, 79);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(164, 22);
            this.dtpTo.TabIndex = 5;
            this.dtpTo.ValueChanged += new System.EventHandler(this.dtpTo_ValueChanged);
            // 
            // lblBetweenAnd
            // 
            this.lblBetweenAnd.AutoSize = true;
            this.lblBetweenAnd.Location = new System.Drawing.Point(285, 84);
            this.lblBetweenAnd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBetweenAnd.Name = "lblBetweenAnd";
            this.lblBetweenAnd.Size = new System.Drawing.Size(32, 17);
            this.lblBetweenAnd.TabIndex = 4;
            this.lblBetweenAnd.Text = "and";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(112, 79);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(164, 22);
            this.dtpFrom.TabIndex = 3;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.dtpFrom_ValueChanged);
            // 
            // radPeriodBetween
            // 
            this.radPeriodBetween.AutoSize = true;
            this.radPeriodBetween.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPeriodBetween.Location = new System.Drawing.Point(8, 80);
            this.radPeriodBetween.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radPeriodBetween.Name = "radPeriodBetween";
            this.radPeriodBetween.Size = new System.Drawing.Size(83, 21);
            this.radPeriodBetween.TabIndex = 2;
            this.radPeriodBetween.Text = "Between";
            this.radPeriodBetween.UseVisualStyleBackColor = true;
            // 
            // radPeriodMonth
            // 
            this.radPeriodMonth.AutoSize = true;
            this.radPeriodMonth.Checked = true;
            this.radPeriodMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPeriodMonth.Location = new System.Drawing.Point(8, 52);
            this.radPeriodMonth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radPeriodMonth.Name = "radPeriodMonth";
            this.radPeriodMonth.Size = new System.Drawing.Size(110, 21);
            this.radPeriodMonth.TabIndex = 1;
            this.radPeriodMonth.TabStop = true;
            this.radPeriodMonth.Text = "Last 30 days";
            this.radPeriodMonth.UseVisualStyleBackColor = true;
            // 
            // radPeriodAll
            // 
            this.radPeriodAll.AutoSize = true;
            this.radPeriodAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPeriodAll.Location = new System.Drawing.Point(8, 23);
            this.radPeriodAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radPeriodAll.Name = "radPeriodAll";
            this.radPeriodAll.Size = new System.Drawing.Size(146, 21);
            this.radPeriodAll.TabIndex = 0;
            this.radPeriodAll.Text = "All Available Dates";
            this.radPeriodAll.UseVisualStyleBackColor = true;
            // 
            // tabPageCallData
            // 
            this.tabPageCallData.Controls.Add(this.grpProcessBatch);
            this.tabPageCallData.Controls.Add(this.grpProcessIndividualFile);
            this.tabPageCallData.Location = new System.Drawing.Point(4, 25);
            this.tabPageCallData.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageCallData.Name = "tabPageCallData";
            this.tabPageCallData.Size = new System.Drawing.Size(628, 431);
            this.tabPageCallData.TabIndex = 2;
            this.tabPageCallData.Text = "Process Call Data";
            this.tabPageCallData.UseVisualStyleBackColor = true;
            // 
            // grpProcessBatch
            // 
            this.grpProcessBatch.Controls.Add(this.cmdProcessSelected);
            this.grpProcessBatch.Controls.Add(this.progProcessing);
            this.grpProcessBatch.Controls.Add(this.clistFilesToProcess);
            this.grpProcessBatch.Location = new System.Drawing.Point(11, 14);
            this.grpProcessBatch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpProcessBatch.Name = "grpProcessBatch";
            this.grpProcessBatch.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpProcessBatch.Size = new System.Drawing.Size(593, 246);
            this.grpProcessBatch.TabIndex = 1;
            this.grpProcessBatch.TabStop = false;
            this.grpProcessBatch.Text = "Process Log Files Automatically";
            // 
            // cmdProcessSelected
            // 
            this.cmdProcessSelected.Location = new System.Drawing.Point(225, 169);
            this.cmdProcessSelected.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdProcessSelected.Name = "cmdProcessSelected";
            this.cmdProcessSelected.Size = new System.Drawing.Size(153, 27);
            this.cmdProcessSelected.TabIndex = 2;
            this.cmdProcessSelected.Text = "Process &Selected";
            this.cmdProcessSelected.UseVisualStyleBackColor = true;
            this.cmdProcessSelected.Click += new System.EventHandler(this.cmdProcessSelected_Click);
            // 
            // progProcessing
            // 
            this.progProcessing.Location = new System.Drawing.Point(9, 203);
            this.progProcessing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progProcessing.Name = "progProcessing";
            this.progProcessing.Size = new System.Drawing.Size(577, 26);
            this.progProcessing.TabIndex = 1;
            // 
            // clistFilesToProcess
            // 
            this.clistFilesToProcess.FormattingEnabled = true;
            this.clistFilesToProcess.Location = new System.Drawing.Point(8, 27);
            this.clistFilesToProcess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.clistFilesToProcess.Name = "clistFilesToProcess";
            this.clistFilesToProcess.Size = new System.Drawing.Size(576, 123);
            this.clistFilesToProcess.TabIndex = 0;
            // 
            // grpProcessIndividualFile
            // 
            this.grpProcessIndividualFile.Controls.Add(this.pnlDateFormat);
            this.grpProcessIndividualFile.Controls.Add(this.pnlIndividualProcessType);
            this.grpProcessIndividualFile.Controls.Add(this.cmdProcessFile);
            this.grpProcessIndividualFile.Controls.Add(this.cmdSelectFileToProcess);
            this.grpProcessIndividualFile.Controls.Add(this.txtFileToProcess);
            this.grpProcessIndividualFile.Location = new System.Drawing.Point(11, 267);
            this.grpProcessIndividualFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpProcessIndividualFile.Name = "grpProcessIndividualFile";
            this.grpProcessIndividualFile.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpProcessIndividualFile.Size = new System.Drawing.Size(595, 158);
            this.grpProcessIndividualFile.TabIndex = 0;
            this.grpProcessIndividualFile.TabStop = false;
            this.grpProcessIndividualFile.Text = "Process Individual File";
            // 
            // pnlDateFormat
            // 
            this.pnlDateFormat.Controls.Add(this.radDateFormatAuto);
            this.pnlDateFormat.Controls.Add(this.radDateFormatUS);
            this.pnlDateFormat.Controls.Add(this.lblDateFormat);
            this.pnlDateFormat.Controls.Add(this.radDateFormatUK);
            this.pnlDateFormat.Location = new System.Drawing.Point(8, 114);
            this.pnlDateFormat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDateFormat.Name = "pnlDateFormat";
            this.pnlDateFormat.Size = new System.Drawing.Size(577, 36);
            this.pnlDateFormat.TabIndex = 4;
            // 
            // radDateFormatAuto
            // 
            this.radDateFormatAuto.AutoSize = true;
            this.radDateFormatAuto.Checked = true;
            this.radDateFormatAuto.Location = new System.Drawing.Point(117, 9);
            this.radDateFormatAuto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radDateFormatAuto.Name = "radDateFormatAuto";
            this.radDateFormatAuto.Size = new System.Drawing.Size(58, 21);
            this.radDateFormatAuto.TabIndex = 5;
            this.radDateFormatAuto.TabStop = true;
            this.radDateFormatAuto.Text = "Auto";
            this.radDateFormatAuto.UseVisualStyleBackColor = true;
            // 
            // radDateFormatUS
            // 
            this.radDateFormatUS.AutoSize = true;
            this.radDateFormatUS.Location = new System.Drawing.Point(189, 9);
            this.radDateFormatUS.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radDateFormatUS.Name = "radDateFormatUS";
            this.radDateFormatUS.Size = new System.Drawing.Size(136, 21);
            this.radDateFormatUS.TabIndex = 4;
            this.radDateFormatUS.Text = "US (mm/dd/yyyy)";
            this.radDateFormatUS.UseVisualStyleBackColor = true;
            // 
            // lblDateFormat
            // 
            this.lblDateFormat.AutoSize = true;
            this.lblDateFormat.Location = new System.Drawing.Point(4, 11);
            this.lblDateFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateFormat.Name = "lblDateFormat";
            this.lblDateFormat.Size = new System.Drawing.Size(86, 17);
            this.lblDateFormat.TabIndex = 3;
            this.lblDateFormat.Text = "Date Format";
            // 
            // radDateFormatUK
            // 
            this.radDateFormatUK.AutoSize = true;
            this.radDateFormatUK.Location = new System.Drawing.Point(341, 7);
            this.radDateFormatUK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radDateFormatUK.Name = "radDateFormatUK";
            this.radDateFormatUK.Size = new System.Drawing.Size(136, 21);
            this.radDateFormatUK.TabIndex = 0;
            this.radDateFormatUK.Text = "UK (dd/mm/yyyy)";
            this.radDateFormatUK.UseVisualStyleBackColor = true;
            // 
            // pnlIndividualProcessType
            // 
            this.pnlIndividualProcessType.Controls.Add(this.radAvayaIPOffice);
            this.pnlIndividualProcessType.Controls.Add(this.radAutoFormat);
            this.pnlIndividualProcessType.Controls.Add(this.lblLogFormat);
            this.pnlIndividualProcessType.Controls.Add(this.radSL1);
            this.pnlIndividualProcessType.Controls.Add(this.radNorstarRealTime);
            this.pnlIndividualProcessType.Controls.Add(this.radNorstarAll);
            this.pnlIndividualProcessType.Location = new System.Drawing.Point(8, 57);
            this.pnlIndividualProcessType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlIndividualProcessType.Name = "pnlIndividualProcessType";
            this.pnlIndividualProcessType.Size = new System.Drawing.Size(577, 58);
            this.pnlIndividualProcessType.TabIndex = 3;
            // 
            // radAvayaIPOffice
            // 
            this.radAvayaIPOffice.AutoSize = true;
            this.radAvayaIPOffice.Location = new System.Drawing.Point(117, 33);
            this.radAvayaIPOffice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radAvayaIPOffice.Name = "radAvayaIPOffice";
            this.radAvayaIPOffice.Size = new System.Drawing.Size(126, 21);
            this.radAvayaIPOffice.TabIndex = 5;
            this.radAvayaIPOffice.Text = "IP Office SMDR";
            this.radAvayaIPOffice.UseVisualStyleBackColor = true;
            // 
            // radAutoFormat
            // 
            this.radAutoFormat.AutoSize = true;
            this.radAutoFormat.Checked = true;
            this.radAutoFormat.Location = new System.Drawing.Point(117, 9);
            this.radAutoFormat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radAutoFormat.Name = "radAutoFormat";
            this.radAutoFormat.Size = new System.Drawing.Size(58, 21);
            this.radAutoFormat.TabIndex = 4;
            this.radAutoFormat.TabStop = true;
            this.radAutoFormat.Text = "Auto";
            this.radAutoFormat.UseVisualStyleBackColor = true;
            // 
            // lblLogFormat
            // 
            this.lblLogFormat.AutoSize = true;
            this.lblLogFormat.Location = new System.Drawing.Point(4, 11);
            this.lblLogFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogFormat.Name = "lblLogFormat";
            this.lblLogFormat.Size = new System.Drawing.Size(106, 17);
            this.lblLogFormat.TabIndex = 3;
            this.lblLogFormat.Text = "Log File Format";
            // 
            // radSL1
            // 
            this.radSL1.AutoSize = true;
            this.radSL1.Location = new System.Drawing.Point(496, 9);
            this.radSL1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radSL1.Name = "radSL1";
            this.radSL1.Size = new System.Drawing.Size(59, 21);
            this.radSL1.TabIndex = 2;
            this.radSL1.Text = "SL-1";
            this.radSL1.UseVisualStyleBackColor = true;
            this.radSL1.CheckedChanged += new System.EventHandler(this.radSL1_CheckedChanged);
            // 
            // radNorstarRealTime
            // 
            this.radNorstarRealTime.AutoSize = true;
            this.radNorstarRealTime.Location = new System.Drawing.Point(341, 9);
            this.radNorstarRealTime.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radNorstarRealTime.Name = "radNorstarRealTime";
            this.radNorstarRealTime.Size = new System.Drawing.Size(144, 21);
            this.radNorstarRealTime.TabIndex = 1;
            this.radNorstarRealTime.Text = "Norstar Real Time";
            this.radNorstarRealTime.UseVisualStyleBackColor = true;
            this.radNorstarRealTime.CheckedChanged += new System.EventHandler(this.radNorstarRealTime_CheckedChanged);
            // 
            // radNorstarAll
            // 
            this.radNorstarAll.AutoSize = true;
            this.radNorstarAll.Location = new System.Drawing.Point(189, 9);
            this.radNorstarAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radNorstarAll.Name = "radNorstarAll";
            this.radNorstarAll.Size = new System.Drawing.Size(137, 21);
            this.radNorstarAll.TabIndex = 0;
            this.radNorstarAll.Text = "Norstar All / CLID";
            this.radNorstarAll.UseVisualStyleBackColor = true;
            // 
            // cmdProcessFile
            // 
            this.cmdProcessFile.Enabled = false;
            this.cmdProcessFile.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdProcessFile.Location = new System.Drawing.Point(477, 23);
            this.cmdProcessFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdProcessFile.Name = "cmdProcessFile";
            this.cmdProcessFile.Size = new System.Drawing.Size(109, 25);
            this.cmdProcessFile.TabIndex = 2;
            this.cmdProcessFile.Text = "&Process";
            this.cmdProcessFile.UseVisualStyleBackColor = true;
            this.cmdProcessFile.Click += new System.EventHandler(this.cmdProcessFile_Click);
            // 
            // cmdSelectFileToProcess
            // 
            this.cmdSelectFileToProcess.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelectFileToProcess.Location = new System.Drawing.Point(360, 23);
            this.cmdSelectFileToProcess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdSelectFileToProcess.Name = "cmdSelectFileToProcess";
            this.cmdSelectFileToProcess.Size = new System.Drawing.Size(109, 25);
            this.cmdSelectFileToProcess.TabIndex = 1;
            this.cmdSelectFileToProcess.Text = "&Choose";
            this.cmdSelectFileToProcess.UseVisualStyleBackColor = true;
            this.cmdSelectFileToProcess.Click += new System.EventHandler(this.cmdSelectFileToProcess_Click);
            // 
            // txtFileToProcess
            // 
            this.txtFileToProcess.Location = new System.Drawing.Point(8, 23);
            this.txtFileToProcess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFileToProcess.Name = "txtFileToProcess";
            this.txtFileToProcess.Size = new System.Drawing.Size(343, 22);
            this.txtFileToProcess.TabIndex = 0;
            // 
            // tabPageSettings
            // 
            this.tabPageSettings.Controls.Add(this.groupBox1);
            this.tabPageSettings.Location = new System.Drawing.Point(4, 25);
            this.tabPageSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPageSettings.Name = "tabPageSettings";
            this.tabPageSettings.Size = new System.Drawing.Size(628, 431);
            this.tabPageSettings.TabIndex = 3;
            this.tabPageSettings.Text = "Settings";
            this.tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdRunSetupWizard);
            this.groupBox1.Controls.Add(this.cmdAdvancedDatabase);
            this.groupBox1.Controls.Add(this.cmdCreateDB);
            this.groupBox1.Controls.Add(this.cmdSetLogLocation);
            this.groupBox1.Controls.Add(this.cmdOpenDB);
            this.groupBox1.Controls.Add(this.lblLogLocationValue);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblDBLocationValue);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(11, 26);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(597, 146);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Settings";
            // 
            // cmdRunSetupWizard
            // 
            this.cmdRunSetupWizard.Location = new System.Drawing.Point(304, 76);
            this.cmdRunSetupWizard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdRunSetupWizard.Name = "cmdRunSetupWizard";
            this.cmdRunSetupWizard.Size = new System.Drawing.Size(152, 28);
            this.cmdRunSetupWizard.TabIndex = 9;
            this.cmdRunSetupWizard.Text = "Run Setup Wizard";
            this.cmdRunSetupWizard.UseVisualStyleBackColor = true;
            this.cmdRunSetupWizard.Click += new System.EventHandler(this.cmdRunSetupWizard_Click);
            // 
            // cmdAdvancedDatabase
            // 
            this.cmdAdvancedDatabase.Location = new System.Drawing.Point(464, 16);
            this.cmdAdvancedDatabase.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdAdvancedDatabase.Name = "cmdAdvancedDatabase";
            this.cmdAdvancedDatabase.Size = new System.Drawing.Size(125, 27);
            this.cmdAdvancedDatabase.TabIndex = 13;
            this.cmdAdvancedDatabase.Text = "&Advanced";
            this.cmdAdvancedDatabase.UseVisualStyleBackColor = true;
            this.cmdAdvancedDatabase.Click += new System.EventHandler(this.cmdAdvancedDatabase_Click);
            // 
            // cmdCreateDB
            // 
            this.cmdCreateDB.Location = new System.Drawing.Point(203, 16);
            this.cmdCreateDB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdCreateDB.Name = "cmdCreateDB";
            this.cmdCreateDB.Size = new System.Drawing.Size(125, 27);
            this.cmdCreateDB.TabIndex = 12;
            this.cmdCreateDB.Text = "&Create New";
            this.cmdCreateDB.UseVisualStyleBackColor = true;
            this.cmdCreateDB.Click += new System.EventHandler(this.cmdCreateDB_Click);
            // 
            // cmdSetLogLocation
            // 
            this.cmdSetLogLocation.Location = new System.Drawing.Point(464, 78);
            this.cmdSetLogLocation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdSetLogLocation.Name = "cmdSetLogLocation";
            this.cmdSetLogLocation.Size = new System.Drawing.Size(125, 27);
            this.cmdSetLogLocation.TabIndex = 11;
            this.cmdSetLogLocation.Text = "&Set";
            this.cmdSetLogLocation.UseVisualStyleBackColor = true;
            this.cmdSetLogLocation.Click += new System.EventHandler(this.cmdSetLogLocation_Click);
            // 
            // cmdOpenDB
            // 
            this.cmdOpenDB.Location = new System.Drawing.Point(333, 16);
            this.cmdOpenDB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdOpenDB.Name = "cmdOpenDB";
            this.cmdOpenDB.Size = new System.Drawing.Size(125, 27);
            this.cmdOpenDB.TabIndex = 10;
            this.cmdOpenDB.Text = "&Open Existing";
            this.cmdOpenDB.UseVisualStyleBackColor = true;
            this.cmdOpenDB.Click += new System.EventHandler(this.cmdOpenDB_Click);
            // 
            // lblLogLocationValue
            // 
            this.lblLogLocationValue.AutoSize = true;
            this.lblLogLocationValue.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogLocationValue.Location = new System.Drawing.Point(8, 112);
            this.lblLogLocationValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogLocationValue.Name = "lblLogLocationValue";
            this.lblLogLocationValue.Size = new System.Drawing.Size(34, 16);
            this.lblLogLocationValue.TabIndex = 9;
            this.lblLogLocationValue.Text = "[loc]";
            this.lblLogLocationValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 81);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(197, 19);
            this.label3.TabIndex = 8;
            this.label3.Text = "BCM Log File Location :";
            // 
            // lblDBLocationValue
            // 
            this.lblDBLocationValue.AutoSize = true;
            this.lblDBLocationValue.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBLocationValue.Location = new System.Drawing.Point(8, 50);
            this.lblDBLocationValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDBLocationValue.Name = "lblDBLocationValue";
            this.lblDBLocationValue.Size = new System.Drawing.Size(34, 16);
            this.lblDBLocationValue.TabIndex = 7;
            this.lblDBLocationValue.Text = "[loc]";
            this.lblDBLocationValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 20);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 19);
            this.label5.TabIndex = 6;
            this.label5.Text = "Database Location :";
            // 
            // ofdDatabase
            // 
            this.ofdDatabase.FileName = "call_database.mdb";
            this.ofdDatabase.Filter = "Database Files|*.mdb|All files|*.*";
            this.ofdDatabase.Title = "Choose Database to open";
            // 
            // fldLogLocation
            // 
            this.fldLogLocation.Description = "Locate the folder where the BCM logs can be found";
            // 
            // saveDatabase
            // 
            this.saveDatabase.DefaultExt = "mdb";
            this.saveDatabase.Filter = "Database files|*.mdb|All files|*.*";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 492);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.mnuMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnuMain;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMain";
            this.Text = "BCM Call Logger";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabPageHome.ResumeLayout(false);
            this.tabPageHome.PerformLayout();
            this.pnlWarning.ResumeLayout(false);
            this.pnlWarning.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.grpDBOptions.ResumeLayout(false);
            this.grpDBOptions.PerformLayout();
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.tabPageReporting.ResumeLayout(false);
            this.grpReporting.ResumeLayout(false);
            this.grpReporting.PerformLayout();
            this.grpReportCallTypes.ResumeLayout(false);
            this.grpReportCallTypes.PerformLayout();
            this.grpReportTimePeriod.ResumeLayout(false);
            this.grpReportTimePeriod.PerformLayout();
            this.tabPageCallData.ResumeLayout(false);
            this.grpProcessBatch.ResumeLayout(false);
            this.grpProcessIndividualFile.ResumeLayout(false);
            this.grpProcessIndividualFile.PerformLayout();
            this.pnlDateFormat.ResumeLayout(false);
            this.pnlDateFormat.PerformLayout();
            this.pnlIndividualProcessType.ResumeLayout(false);
            this.pnlIndividualProcessType.PerformLayout();
            this.tabPageSettings.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPageHome;
        private System.Windows.Forms.TabPage tabPageReporting;
        private System.Windows.Forms.TabPage tabPageCallData;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.GroupBox grpDBOptions;
        private System.Windows.Forms.Label lblTotalTimeInValue;
        private System.Windows.Forms.Label lblTotalMinsIn;
        private System.Windows.Forms.Label lblTotalTimeOutValue;
        private System.Windows.Forms.Label lblTotalMinsOut;
        private System.Windows.Forms.Label lblNumFilesValue;
        private System.Windows.Forms.Label lblNumDays;
        private System.Windows.Forms.Label lblNumCallsValue;
        private System.Windows.Forms.Label lblNumCalls;
        private System.Windows.Forms.Label lblLogLocValue;
        private System.Windows.Forms.Label lblLogLocation;
        private System.Windows.Forms.Label lblDBLocValue;
        private System.Windows.Forms.Label lblDBLocation;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button cmdSetLogLocation;
        private System.Windows.Forms.Button cmdOpenDB;
        private System.Windows.Forms.Label lblLogLocationValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDBLocationValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button cmdCreateDB;
        private System.Windows.Forms.OpenFileDialog ofdDatabase;
        private System.Windows.Forms.FolderBrowserDialog fldLogLocation;
        private System.Windows.Forms.Panel pnlWarning;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.PictureBox picIcon;
		private System.Windows.Forms.ToolStripMenuItem mnuFile;
		private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
		private System.Windows.Forms.ToolStripMenuItem mnuHelp;
		private System.Windows.Forms.ToolStripMenuItem mnuHelpAbout;
		private System.Windows.Forms.GroupBox grpProcessIndividualFile;
		private System.Windows.Forms.Button cmdProcessFile;
		private System.Windows.Forms.Button cmdSelectFileToProcess;
		private System.Windows.Forms.TextBox txtFileToProcess;
		private System.Windows.Forms.GroupBox grpProcessBatch;
		private System.Windows.Forms.ProgressBar progProcessing;
		private System.Windows.Forms.CheckedListBox clistFilesToProcess;
		private System.Windows.Forms.Button cmdProcessSelected;
		private System.Windows.Forms.GroupBox grpReporting;
		private System.Windows.Forms.GroupBox grpReportTimePeriod;
		private System.Windows.Forms.RadioButton radPeriodAll;
		private System.Windows.Forms.GroupBox grpReportCallTypes;
		private System.Windows.Forms.DateTimePicker dtpTo;
		private System.Windows.Forms.Label lblBetweenAnd;
		private System.Windows.Forms.DateTimePicker dtpFrom;
		private System.Windows.Forms.RadioButton radPeriodBetween;
		private System.Windows.Forms.RadioButton radPeriodMonth;
		private System.Windows.Forms.CheckBox chkCallFilterIncomingTransferred;
		private System.Windows.Forms.RadioButton radCallFilterOutgoing;
		private System.Windows.Forms.RadioButton radCallFilterIncoming;
		private System.Windows.Forms.RadioButton radCallFilterAll;
        private System.Windows.Forms.Button cmdReport;
		private System.Windows.Forms.SaveFileDialog saveDatabase;
        private System.Windows.Forms.Button cmdAdvanced;
        private System.Windows.Forms.ComboBox cmbAdvancedReport;
        private System.Windows.Forms.Panel pnlIndividualProcessType;
        private System.Windows.Forms.Label lblLogFormat;
        private System.Windows.Forms.RadioButton radSL1;
        private System.Windows.Forms.RadioButton radNorstarRealTime;
        private System.Windows.Forms.RadioButton radNorstarAll;
        private System.Windows.Forms.Label lblChooseReport;
        private System.Windows.Forms.RadioButton radAutoFormat;
        private System.Windows.Forms.Panel pnlDateFormat;
        private System.Windows.Forms.RadioButton radDateFormatUS;
        private System.Windows.Forms.Label lblDateFormat;
        private System.Windows.Forms.RadioButton radDateFormatUK;
        private System.Windows.Forms.RadioButton radDateFormatAuto;
        private System.Windows.Forms.Button cmdAdvancedDatabase;
        private System.Windows.Forms.RadioButton radAvayaIPOffice;
        private System.Windows.Forms.Button cmdCallDetail;
        private System.Windows.Forms.Button cmdRunSetupWizard;
    }
}

