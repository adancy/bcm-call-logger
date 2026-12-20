namespace BCMCallLogger
{
    partial class UnhandledExceptionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager( typeof( UnhandledExceptionForm ) );
            this.cmdClose = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.cmbCopyClip = new System.Windows.Forms.Button();
            this.txtException = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // cmdClose
            // 
            this.cmdClose.Location = new System.Drawing.Point( 690, 571 );
            this.cmdClose.Margin = new System.Windows.Forms.Padding( 5, 3, 5, 3 );
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size( 101, 29 );
            this.cmdClose.TabIndex = 0;
            this.cmdClose.Text = "&Close";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler( this.cmdClose_Click );
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font( "Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)) );
            this.lblInfo.Location = new System.Drawing.Point( 10, 8 );
            this.lblInfo.Margin = new System.Windows.Forms.Padding( 5, 0, 5, 0 );
            this.lblInfo.MinimumSize = new System.Drawing.Size( 32, 40 );
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size( 772, 56 );
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Information Label";
            // 
            // cmbCopyClip
            // 
            this.cmbCopyClip.Location = new System.Drawing.Point( 15, 554 );
            this.cmbCopyClip.Margin = new System.Windows.Forms.Padding( 5, 3, 5, 3 );
            this.cmbCopyClip.Name = "cmbCopyClip";
            this.cmbCopyClip.Size = new System.Drawing.Size( 285, 29 );
            this.cmbCopyClip.TabIndex = 4;
            this.cmbCopyClip.Text = "C&opy Error Details To Clipboard";
            this.cmbCopyClip.UseVisualStyleBackColor = true;
            this.cmbCopyClip.Click += new System.EventHandler( this.cmbCopyClip_Click );
            // 
            // txtException
            // 
            this.txtException.Font = new System.Drawing.Font( "Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)) );
            this.txtException.Location = new System.Drawing.Point( 10, 67 );
            this.txtException.Multiline = true;
            this.txtException.Name = "txtException";
            this.txtException.ReadOnly = true;
            this.txtException.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtException.Size = new System.Drawing.Size( 779, 482 );
            this.txtException.TabIndex = 3;
            // 
            // UnhandledExceptionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF( 8F, 16F );
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size( 796, 605 );
            this.Controls.Add( this.cmbCopyClip );
            this.Controls.Add( this.txtException );
            this.Controls.Add( this.lblInfo );
            this.Controls.Add( this.cmdClose );
            this.Font = new System.Drawing.Font( "Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)) );
            this.Margin = new System.Windows.Forms.Padding( 5, 3, 5, 3 );
            this.Name = "UnhandledExceptionForm";
            this.Text = "BCM Call Logger Unhandled Exception Error";
            this.Load += new System.EventHandler( this.UnhandledExceptionForm_Load );
            this.ResumeLayout( false );
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Button cmbCopyClip;
        protected internal System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtException;
    }
}
