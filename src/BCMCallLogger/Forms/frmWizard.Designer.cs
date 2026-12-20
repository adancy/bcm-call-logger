namespace BCMCallLogger {
	partial class frmWizard {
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
            this.picWizard = new System.Windows.Forms.PictureBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblStepTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.pnlBottomLine = new System.Windows.Forms.Panel();
            this.cmdBack = new System.Windows.Forms.Button();
            this.cmdNext = new System.Windows.Forms.Button();
            this.pnlContent1 = new System.Windows.Forms.Panel();
            this.cmdDBAdvanced = new System.Windows.Forms.Button();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.txtCurrentlySelectedDatabase = new System.Windows.Forms.TextBox();
            this.lblCurrentlySelected = new System.Windows.Forms.Label();
            this.cmdCreateNew = new System.Windows.Forms.Button();
            this.cmdSelectExisting = new System.Windows.Forms.Button();
            this.lblChooseDb = new System.Windows.Forms.Label();
            this.pnlContent2 = new System.Windows.Forms.Panel();
            this.txtCurrentlySelectedLogPath = new System.Windows.Forms.TextBox();
            this.lblSelectedDir = new System.Windows.Forms.Label();
            this.cmdChooseLogDir = new System.Windows.Forms.Button();
            this.lblFindLogPath = new System.Windows.Forms.Label();
            this.ofdDB = new System.Windows.Forms.OpenFileDialog();
            this.fldLogLocation = new System.Windows.Forms.FolderBrowserDialog();
            this.saveDatabase = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.picWizard)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlControls.SuspendLayout();
            this.pnlContent1.SuspendLayout();
            this.pnlContent2.SuspendLayout();
            this.SuspendLayout();
            // 
            // picWizard
            // 
            this.picWizard.Dock = System.Windows.Forms.DockStyle.Left;
            this.picWizard.Image = global::BCMCallLogger.Properties.Resources.directdial;
            this.picWizard.Location = new System.Drawing.Point(0, 0);
            this.picWizard.Name = "picWizard";
            this.picWizard.Size = new System.Drawing.Size(156, 255);
            this.picWizard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picWizard.TabIndex = 0;
            this.picWizard.TabStop = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlHeader.Controls.Add(this.lblStepTitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(156, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(334, 58);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblStepTitle
            // 
            this.lblStepTitle.AutoSize = true;
            this.lblStepTitle.Font = new System.Drawing.Font("Arial", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStepTitle.Location = new System.Drawing.Point(8, 35);
            this.lblStepTitle.Name = "lblStepTitle";
            this.lblStepTitle.Size = new System.Drawing.Size(179, 16);
            this.lblStepTitle.TabIndex = 1;
            this.lblStepTitle.Text = "1. Choose / Create Database";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(7, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(245, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BCM Call Logger";
            // 
            // pnlControls
            // 
            this.pnlControls.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlControls.Controls.Add(this.cmdCancel);
            this.pnlControls.Controls.Add(this.pnlBottomLine);
            this.pnlControls.Controls.Add(this.cmdBack);
            this.pnlControls.Controls.Add(this.cmdNext);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlControls.Location = new System.Drawing.Point(156, 220);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(334, 35);
            this.pnlControls.TabIndex = 2;
            // 
            // cmdCancel
            // 
            this.cmdCancel.Location = new System.Drawing.Point(239, 7);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(83, 22);
            this.cmdCancel.TabIndex = 5;
            this.cmdCancel.Text = "&Cancel";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // pnlBottomLine
            // 
            this.pnlBottomLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBottomLine.Location = new System.Drawing.Point(1, 0);
            this.pnlBottomLine.Name = "pnlBottomLine";
            this.pnlBottomLine.Size = new System.Drawing.Size(332, 1);
            this.pnlBottomLine.TabIndex = 4;
            // 
            // cmdBack
            // 
            this.cmdBack.Location = new System.Drawing.Point(30, 7);
            this.cmdBack.Name = "cmdBack";
            this.cmdBack.Size = new System.Drawing.Size(83, 22);
            this.cmdBack.TabIndex = 3;
            this.cmdBack.Text = "&Back";
            this.cmdBack.UseVisualStyleBackColor = true;
            this.cmdBack.Click += new System.EventHandler(this.cmdBack_Click);
            // 
            // cmdNext
            // 
            this.cmdNext.Location = new System.Drawing.Point(119, 7);
            this.cmdNext.Name = "cmdNext";
            this.cmdNext.Size = new System.Drawing.Size(83, 22);
            this.cmdNext.TabIndex = 0;
            this.cmdNext.Text = "&Next";
            this.cmdNext.UseVisualStyleBackColor = true;
            this.cmdNext.Click += new System.EventHandler(this.cmdNext_Click);
            // 
            // pnlContent1
            // 
            this.pnlContent1.Controls.Add(this.cmdDBAdvanced);
            this.pnlContent1.Controls.Add(this.pnlTopLine);
            this.pnlContent1.Controls.Add(this.txtCurrentlySelectedDatabase);
            this.pnlContent1.Controls.Add(this.lblCurrentlySelected);
            this.pnlContent1.Controls.Add(this.cmdCreateNew);
            this.pnlContent1.Controls.Add(this.cmdSelectExisting);
            this.pnlContent1.Controls.Add(this.lblChooseDb);
            this.pnlContent1.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlContent1.Location = new System.Drawing.Point(156, 58);
            this.pnlContent1.Name = "pnlContent1";
            this.pnlContent1.Size = new System.Drawing.Size(334, 162);
            this.pnlContent1.TabIndex = 3;
            this.pnlContent1.Visible = false;
            // 
            // cmdDBAdvanced
            // 
            this.cmdDBAdvanced.Location = new System.Drawing.Point(225, 52);
            this.cmdDBAdvanced.Name = "cmdDBAdvanced";
            this.cmdDBAdvanced.Size = new System.Drawing.Size(97, 23);
            this.cmdDBAdvanced.TabIndex = 6;
            this.cmdDBAdvanced.Text = "&Advanced";
            this.cmdDBAdvanced.UseVisualStyleBackColor = true;
            this.cmdDBAdvanced.Click += new System.EventHandler(this.cmdDBAdvanced_Click);
            // 
            // pnlTopLine
            // 
            this.pnlTopLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopLine.Location = new System.Drawing.Point(1, 1);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(332, 1);
            this.pnlTopLine.TabIndex = 5;
            // 
            // txtCurrentlySelectedDatabase
            // 
            this.txtCurrentlySelectedDatabase.Location = new System.Drawing.Point(16, 117);
            this.txtCurrentlySelectedDatabase.Name = "txtCurrentlySelectedDatabase";
            this.txtCurrentlySelectedDatabase.ReadOnly = true;
            this.txtCurrentlySelectedDatabase.Size = new System.Drawing.Size(306, 20);
            this.txtCurrentlySelectedDatabase.TabIndex = 4;
            // 
            // lblCurrentlySelected
            // 
            this.lblCurrentlySelected.AutoSize = true;
            this.lblCurrentlySelected.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentlySelected.Location = new System.Drawing.Point(13, 90);
            this.lblCurrentlySelected.Name = "lblCurrentlySelected";
            this.lblCurrentlySelected.Size = new System.Drawing.Size(166, 14);
            this.lblCurrentlySelected.TabIndex = 3;
            this.lblCurrentlySelected.Text = "Currently Selected Database:";
            // 
            // cmdCreateNew
            // 
            this.cmdCreateNew.Location = new System.Drawing.Point(122, 52);
            this.cmdCreateNew.Name = "cmdCreateNew";
            this.cmdCreateNew.Size = new System.Drawing.Size(97, 23);
            this.cmdCreateNew.TabIndex = 2;
            this.cmdCreateNew.Text = "&Create New";
            this.cmdCreateNew.UseVisualStyleBackColor = true;
            this.cmdCreateNew.Click += new System.EventHandler(this.cmdCreateNew_Click);
            // 
            // cmdSelectExisting
            // 
            this.cmdSelectExisting.Location = new System.Drawing.Point(16, 52);
            this.cmdSelectExisting.Name = "cmdSelectExisting";
            this.cmdSelectExisting.Size = new System.Drawing.Size(100, 23);
            this.cmdSelectExisting.TabIndex = 1;
            this.cmdSelectExisting.Text = "&Select Existing";
            this.cmdSelectExisting.UseVisualStyleBackColor = true;
            this.cmdSelectExisting.Click += new System.EventHandler(this.cmdSelectExisting_Click);
            // 
            // lblChooseDb
            // 
            this.lblChooseDb.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChooseDb.Location = new System.Drawing.Point(13, 9);
            this.lblChooseDb.Name = "lblChooseDb";
            this.lblChooseDb.Size = new System.Drawing.Size(309, 31);
            this.lblChooseDb.TabIndex = 0;
            this.lblChooseDb.Text = "Either choose an existing database, or click Create New to create a new, blank, d" +
    "atabase";
            // 
            // pnlContent2
            // 
            this.pnlContent2.Controls.Add(this.txtCurrentlySelectedLogPath);
            this.pnlContent2.Controls.Add(this.lblSelectedDir);
            this.pnlContent2.Controls.Add(this.cmdChooseLogDir);
            this.pnlContent2.Controls.Add(this.lblFindLogPath);
            this.pnlContent2.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlContent2.Location = new System.Drawing.Point(-176, 58);
            this.pnlContent2.Name = "pnlContent2";
            this.pnlContent2.Size = new System.Drawing.Size(332, 162);
            this.pnlContent2.TabIndex = 4;
            this.pnlContent2.Visible = false;
            // 
            // txtCurrentlySelectedLogPath
            // 
            this.txtCurrentlySelectedLogPath.Location = new System.Drawing.Point(20, 117);
            this.txtCurrentlySelectedLogPath.Name = "txtCurrentlySelectedLogPath";
            this.txtCurrentlySelectedLogPath.ReadOnly = true;
            this.txtCurrentlySelectedLogPath.Size = new System.Drawing.Size(306, 20);
            this.txtCurrentlySelectedLogPath.TabIndex = 9;
            // 
            // lblSelectedDir
            // 
            this.lblSelectedDir.AutoSize = true;
            this.lblSelectedDir.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDir.Location = new System.Drawing.Point(17, 90);
            this.lblSelectedDir.Name = "lblSelectedDir";
            this.lblSelectedDir.Size = new System.Drawing.Size(140, 14);
            this.lblSelectedDir.TabIndex = 8;
            this.lblSelectedDir.Text = "Currently Selected Path:";
            // 
            // cmdChooseLogDir
            // 
            this.cmdChooseLogDir.Location = new System.Drawing.Point(76, 52);
            this.cmdChooseLogDir.Name = "cmdChooseLogDir";
            this.cmdChooseLogDir.Size = new System.Drawing.Size(173, 23);
            this.cmdChooseLogDir.TabIndex = 6;
            this.cmdChooseLogDir.Text = "&Choose Log Directory";
            this.cmdChooseLogDir.UseVisualStyleBackColor = true;
            this.cmdChooseLogDir.Click += new System.EventHandler(this.cmdChooseLogDir_Click);
            // 
            // lblFindLogPath
            // 
            this.lblFindLogPath.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFindLogPath.Location = new System.Drawing.Point(17, 9);
            this.lblFindLogPath.Name = "lblFindLogPath";
            this.lblFindLogPath.Size = new System.Drawing.Size(309, 31);
            this.lblFindLogPath.TabIndex = 5;
            this.lblFindLogPath.Text = "Click the Choose Log Directory button below to choose the directory where the Cal" +
    "l Logs can be found";
            // 
            // ofdDB
            // 
            this.ofdDB.FileName = "call_log.mdb";
            this.ofdDB.Filter = "Database Files|*.mdb|All files|*.*";
            // 
            // saveDatabase
            // 
            this.saveDatabase.DefaultExt = "mdb";
            this.saveDatabase.Filter = "Database files|*.mdb|All files|*.*";
            // 
            // frmWizard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 255);
            this.ControlBox = false;
            this.Controls.Add(this.pnlContent2);
            this.Controls.Add(this.pnlContent1);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.picWizard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmWizard";
            this.Text = "BCM Call Logger";
            this.Load += new System.EventHandler(this.frmWizard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picWizard)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlControls.ResumeLayout(false);
            this.pnlContent1.ResumeLayout(false);
            this.pnlContent1.PerformLayout();
            this.pnlContent2.ResumeLayout(false);
            this.pnlContent2.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox picWizard;
		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.Label lblStepTitle;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Panel pnlControls;
		private System.Windows.Forms.Button cmdBack;
		private System.Windows.Forms.Button cmdNext;
		private System.Windows.Forms.Panel pnlContent1;
		private System.Windows.Forms.Label lblChooseDb;
		private System.Windows.Forms.TextBox txtCurrentlySelectedDatabase;
		private System.Windows.Forms.Label lblCurrentlySelected;
		private System.Windows.Forms.Button cmdCreateNew;
		private System.Windows.Forms.Button cmdSelectExisting;
		private System.Windows.Forms.Panel pnlContent2;
		private System.Windows.Forms.TextBox txtCurrentlySelectedLogPath;
		private System.Windows.Forms.Label lblSelectedDir;
		private System.Windows.Forms.Button cmdChooseLogDir;
		private System.Windows.Forms.Label lblFindLogPath;
		private System.Windows.Forms.OpenFileDialog ofdDB;
		private System.Windows.Forms.FolderBrowserDialog fldLogLocation;
		private System.Windows.Forms.Panel pnlBottomLine;
		private System.Windows.Forms.Panel pnlTopLine;
		private System.Windows.Forms.SaveFileDialog saveDatabase;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.Button cmdDBAdvanced;
	}
}
