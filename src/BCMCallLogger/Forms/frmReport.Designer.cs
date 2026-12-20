namespace BCMCallLogger {
	partial class frmReport {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing ) {
			if ( disposing && ( components != null ) ) {
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager( typeof( frmReport ) );
            this.mnuReport = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findByNumberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripFindByNumberTxtNumber = new System.Windows.Forms.ToolStripTextBox();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.cmnuCallOptions = new System.Windows.Forms.ContextMenuStrip( this.components );
            this.lookupCallerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lookupCalledNumberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allCallsToThisStationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveExport = new System.Windows.Forms.SaveFileDialog();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pdocReport = new System.Drawing.Printing.PrintDocument();
            this.prnprevMain = new System.Windows.Forms.PrintPreviewDialog();
            this.mnuReport.SuspendLayout();
            ( (System.ComponentModel.ISupportInitialize)( this.gridReport ) ).BeginInit();
            this.cmnuCallOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuReport
            // 
            this.mnuReport.Items.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.reportToolStripMenuItem,
            this.searchToolStripMenuItem} );
            this.mnuReport.Location = new System.Drawing.Point( 0, 0 );
            this.mnuReport.Name = "mnuReport";
            this.mnuReport.Size = new System.Drawing.Size( 765, 24 );
            this.mnuReport.TabIndex = 0;
            this.mnuReport.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.closeToolStripMenuItem} );
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size( 37, 20 );
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F4;
            this.closeToolStripMenuItem.Size = new System.Drawing.Size( 152, 22 );
            this.closeToolStripMenuItem.Text = "&Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler( this.closeToolStripMenuItem_Click );
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.exportToolStripMenuItem,
            this.printToolStripMenuItem} );
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size( 54, 20 );
            this.reportToolStripMenuItem.Text = "&Report";
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.ShortcutKeys = ( (System.Windows.Forms.Keys)( ( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E ) ) );
            this.exportToolStripMenuItem.Size = new System.Drawing.Size( 156, 22 );
            this.exportToolStripMenuItem.Text = "&Export...";
            this.exportToolStripMenuItem.Click += new System.EventHandler( this.exportToolStripMenuItem_Click );
            // 
            // searchToolStripMenuItem
            // 
            this.searchToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.findByNumberToolStripMenuItem} );
            this.searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            this.searchToolStripMenuItem.Size = new System.Drawing.Size( 54, 20 );
            this.searchToolStripMenuItem.Text = "&Search";
            // 
            // findByNumberToolStripMenuItem
            // 
            this.findByNumberToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.toolStripFindByNumberTxtNumber} );
            this.findByNumberToolStripMenuItem.Name = "findByNumberToolStripMenuItem";
            this.findByNumberToolStripMenuItem.Size = new System.Drawing.Size( 160, 22 );
            this.findByNumberToolStripMenuItem.Text = "F&ind by Number";
            // 
            // toolStripFindByNumberTxtNumber
            // 
            this.toolStripFindByNumberTxtNumber.Name = "toolStripFindByNumberTxtNumber";
            this.toolStripFindByNumberTxtNumber.Size = new System.Drawing.Size( 100, 23 );
            this.toolStripFindByNumberTxtNumber.KeyUp += new System.Windows.Forms.KeyEventHandler( this.toolStripFindByNumberTxtNumber_KeyUp );
            // 
            // gridReport
            // 
            this.gridReport.AllowUserToAddRows = false;
            this.gridReport.AllowUserToDeleteRows = false;
            this.gridReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.gridReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReport.ContextMenuStrip = this.cmnuCallOptions;
            this.gridReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReport.Location = new System.Drawing.Point( 0, 24 );
            this.gridReport.MultiSelect = false;
            this.gridReport.Name = "gridReport";
            this.gridReport.ReadOnly = true;
            this.gridReport.RowHeadersVisible = false;
            this.gridReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridReport.Size = new System.Drawing.Size( 765, 530 );
            this.gridReport.TabIndex = 1;
            this.gridReport.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler( this.gridReport_CellFormatting );
            this.gridReport.MouseDown += new System.Windows.Forms.MouseEventHandler( this.gridReport_MouseDown );
            // 
            // cmnuCallOptions
            // 
            this.cmnuCallOptions.Items.AddRange( new System.Windows.Forms.ToolStripItem[] {
            this.lookupCallerToolStripMenuItem,
            this.lookupCalledNumberToolStripMenuItem,
            this.allCallsToThisStationToolStripMenuItem} );
            this.cmnuCallOptions.Name = "cmnuCallOptions";
            this.cmnuCallOptions.Size = new System.Drawing.Size( 224, 70 );
            // 
            // lookupCallerToolStripMenuItem
            // 
            this.lookupCallerToolStripMenuItem.Name = "lookupCallerToolStripMenuItem";
            this.lookupCallerToolStripMenuItem.Size = new System.Drawing.Size( 223, 22 );
            this.lookupCallerToolStripMenuItem.Text = "&Lookup Calling Number";
            this.lookupCallerToolStripMenuItem.Click += new System.EventHandler( this.lookupCallerToolStripMenuItem_Click );
            // 
            // lookupCalledNumberToolStripMenuItem
            // 
            this.lookupCalledNumberToolStripMenuItem.Name = "lookupCalledNumberToolStripMenuItem";
            this.lookupCalledNumberToolStripMenuItem.Size = new System.Drawing.Size( 223, 22 );
            this.lookupCalledNumberToolStripMenuItem.Text = "L&ookup Called Number";
            this.lookupCalledNumberToolStripMenuItem.Click += new System.EventHandler( this.lookupCalledNumberToolStripMenuItem_Click );
            // 
            // allCallsToThisStationToolStripMenuItem
            // 
            this.allCallsToThisStationToolStripMenuItem.Name = "allCallsToThisStationToolStripMenuItem";
            this.allCallsToThisStationToolStripMenuItem.Size = new System.Drawing.Size( 223, 22 );
            this.allCallsToThisStationToolStripMenuItem.Text = "All Calls to/from this &Station";
            this.allCallsToThisStationToolStripMenuItem.Click += new System.EventHandler( this.allCallsToThisStationToolStripMenuItem_Click );
            // 
            // saveExport
            // 
            this.saveExport.DefaultExt = "csv";
            this.saveExport.Filter = "Comma Separated (CSV) files|*.csv|All files|*.*";
            this.saveExport.Title = "Export Call Data to File";
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.ShortcutKeys = ( (System.Windows.Forms.Keys)( ( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P ) ) );
            this.printToolStripMenuItem.Size = new System.Drawing.Size( 156, 22 );
            this.printToolStripMenuItem.Text = "&Print";
            this.printToolStripMenuItem.Click += new System.EventHandler( this.printToolStripMenuItem_Click );
            // 
            // pdocReport
            // 
            this.pdocReport.DocumentName = "Call Report";
            this.pdocReport.PrintPage += new System.Drawing.Printing.PrintPageEventHandler( this.pdocReport_PrintPage );
            // 
            // prnprevMain
            // 
            this.prnprevMain.AutoScrollMargin = new System.Drawing.Size( 0, 0 );
            this.prnprevMain.AutoScrollMinSize = new System.Drawing.Size( 0, 0 );
            this.prnprevMain.ClientSize = new System.Drawing.Size( 400, 300 );
            this.prnprevMain.Document = this.pdocReport;
            this.prnprevMain.Enabled = true;
            this.prnprevMain.Name = "prnprevMain";
            this.prnprevMain.Visible = false;
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size( 765, 554 );
            this.Controls.Add( this.gridReport );
            this.Controls.Add( this.mnuReport );
            this.MainMenuStrip = this.mnuReport;
            this.Name = "frmReport";
            this.Text = "Report Results";
            this.Load += new System.EventHandler( this.frmReport_Load );
            this.mnuReport.ResumeLayout( false );
            this.mnuReport.PerformLayout();
            ( (System.ComponentModel.ISupportInitialize)( this.gridReport ) ).EndInit();
            this.cmnuCallOptions.ResumeLayout( false );
            this.ResumeLayout( false );
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip mnuReport;
		private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
		private System.Windows.Forms.DataGridView gridReport;
		private System.Windows.Forms.ContextMenuStrip cmnuCallOptions;
		private System.Windows.Forms.ToolStripMenuItem lookupCallerToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem lookupCalledNumberToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem allCallsToThisStationToolStripMenuItem;
		private System.Windows.Forms.SaveFileDialog saveExport;
        private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findByNumberToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox toolStripFindByNumberTxtNumber;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Drawing.Printing.PrintDocument pdocReport;
        private System.Windows.Forms.PrintPreviewDialog prnprevMain;
	}
}
