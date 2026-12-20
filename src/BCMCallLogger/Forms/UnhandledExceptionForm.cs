using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BCMCallLogger
{
    public partial class UnhandledExceptionForm : Form
    {
        public UnhandledExceptionForm()
        {
            InitializeComponent();
            Icon = BCMCallLogger.Classes.AppIcon.Get();
        }

        public object mErrorException = null;

        private void UnhandledExceptionForm_Load(object sender, EventArgs e)
        {
            string lsError, lsErrorDetails;

            lblInfo.Text =
                "A fatal, unhandled error has occured within BCM Call Logger and the application must close. \r\n" +
                "We are very sorry this has happened. Please report this error at https://github.com/adancy/bcm-call-logger/issues and include the error details below.";
                
            if(mErrorException != null)
            {
                // Build Error String
                lsError = "FULL DETAILS OF THE ERROR ARE SHOWN BELOW:";
                lsErrorDetails = mErrorException.ToString();
            } else {
                // No Exception Details Specified
                lsError = "NO DETAILED ERROR INFORMATION IS AVAILABLE.";
                lsErrorDetails = "";
            }
            txtException.Text = lsError +"\r\n\r\n"+ lsErrorDetails;
        }

        private void cmbCopyClip_Click(object sender, EventArgs e)
        {
            string lsError = txtException.Text.Trim();
            txtException.SelectAll();
            Clipboard.SetDataObject(lsError, true);
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}