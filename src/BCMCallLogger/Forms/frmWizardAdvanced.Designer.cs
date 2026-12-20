namespace BCMCallLogger {
    partial class frmWizardAdvanced {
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblCustomConnection = new System.Windows.Forms.Label();
            this.txtCustomConnection = new System.Windows.Forms.TextBox();
            this.lblConnectionType = new System.Windows.Forms.Label();
            this.radOLEDB = new System.Windows.Forms.RadioButton();
            this.radODBC = new System.Windows.Forms.RadioButton();
            this.cmdConfirm = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point( 13, 13 );
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size( 341, 37 );
            this.label1.TabIndex = 0;
            this.label1.Text = "Warning! Only use this form if you absolutely know what you are doing. Improper u" +
                "se may stop BCM Call Logger from working properly.";
            // 
            // lblCustomConnection
            // 
            this.lblCustomConnection.AutoSize = true;
            this.lblCustomConnection.Location = new System.Drawing.Point( 13, 65 );
            this.lblCustomConnection.Name = "lblCustomConnection";
            this.lblCustomConnection.Size = new System.Drawing.Size( 156, 13 );
            this.lblCustomConnection.TabIndex = 1;
            this.lblCustomConnection.Text = "Enter custom connection string:";
            // 
            // txtCustomConnection
            // 
            this.txtCustomConnection.Location = new System.Drawing.Point( 16, 81 );
            this.txtCustomConnection.Name = "txtCustomConnection";
            this.txtCustomConnection.Size = new System.Drawing.Size( 328, 20 );
            this.txtCustomConnection.TabIndex = 2;
            // 
            // lblConnectionType
            // 
            this.lblConnectionType.AutoSize = true;
            this.lblConnectionType.Location = new System.Drawing.Point( 16, 108 );
            this.lblConnectionType.Name = "lblConnectionType";
            this.lblConnectionType.Size = new System.Drawing.Size( 91, 13 );
            this.lblConnectionType.TabIndex = 3;
            this.lblConnectionType.Text = "Connection Type:";
            // 
            // radOLEDB
            // 
            this.radOLEDB.AutoSize = true;
            this.radOLEDB.Location = new System.Drawing.Point( 16, 126 );
            this.radOLEDB.Name = "radOLEDB";
            this.radOLEDB.Size = new System.Drawing.Size( 61, 17 );
            this.radOLEDB.TabIndex = 4;
            this.radOLEDB.TabStop = true;
            this.radOLEDB.Text = "OLEDB";
            this.radOLEDB.UseVisualStyleBackColor = true;
            // 
            // radODBC
            // 
            this.radODBC.AutoSize = true;
            this.radODBC.Location = new System.Drawing.Point( 128, 126 );
            this.radODBC.Name = "radODBC";
            this.radODBC.Size = new System.Drawing.Size( 55, 17 );
            this.radODBC.TabIndex = 5;
            this.radODBC.TabStop = true;
            this.radODBC.Text = "ODBC";
            this.radODBC.UseVisualStyleBackColor = true;
            // 
            // cmdConfirm
            // 
            this.cmdConfirm.Location = new System.Drawing.Point( 48, 162 );
            this.cmdConfirm.Name = "cmdConfirm";
            this.cmdConfirm.Size = new System.Drawing.Size( 162, 23 );
            this.cmdConfirm.TabIndex = 6;
            this.cmdConfirm.Text = "&Confirm Advanced Settings";
            this.cmdConfirm.UseVisualStyleBackColor = true;
            this.cmdConfirm.Click += new System.EventHandler( this.cmdConfirm_Click );
            // 
            // cmdCancel
            // 
            this.cmdCancel.Location = new System.Drawing.Point( 240, 162 );
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size( 81, 23 );
            this.cmdCancel.TabIndex = 7;
            this.cmdCancel.Text = "C&ancel";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler( this.cmdCancel_Click );
            // 
            // frmWizardAdvanced
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size( 366, 197 );
            this.Controls.Add( this.cmdCancel );
            this.Controls.Add( this.cmdConfirm );
            this.Controls.Add( this.radODBC );
            this.Controls.Add( this.radOLEDB );
            this.Controls.Add( this.lblConnectionType );
            this.Controls.Add( this.txtCustomConnection );
            this.Controls.Add( this.lblCustomConnection );
            this.Controls.Add( this.label1 );
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmWizardAdvanced";
            this.Text = "Advanced Database Settings";
            this.ResumeLayout( false );
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCustomConnection;
        private System.Windows.Forms.TextBox txtCustomConnection;
        private System.Windows.Forms.Label lblConnectionType;
        private System.Windows.Forms.RadioButton radOLEDB;
        private System.Windows.Forms.RadioButton radODBC;
        private System.Windows.Forms.Button cmdConfirm;
        private System.Windows.Forms.Button cmdCancel;
    }
}