using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BCMCallLogger {
    public partial class frmWizardAdvanced : Form {
        public frmWizardAdvanced() {
            InitializeComponent();
            Icon = BCMCallLogger.Classes.AppIcon.Get();
        }

        public string _connectionString = "";
        public string _dbType = "access";

        private void cmdCancel_Click( object sender, EventArgs e ) {
            if ( MessageBox.Show( "Are you sure you wish to cancel without saving the advanced database connection settings?", "Advanced Database Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question ) == DialogResult.Yes ) {
                _connectionString = "";
                this.Close();
            }
        }

        public void SetConnectionString( string mConn ) {
            txtCustomConnection.Text = mConn;
        }

        public void SetConnectionType( string mConnType ) {
            switch ( mConnType ) {
                case "oledb":
                    radOLEDB.Checked = true;
                    break;
                case "odbc":
                    radODBC.Checked = true;
                    break;
            }
        }

        private void cmdConfirm_Click( object sender, EventArgs e ) {
            if ( IsFormValid() ) {
                if ( MessageBox.Show( "Are you sure you wish to use these custom database settings? Please make sure you have created the empty database using one of the prepared schemas before confirming and continuing.", "Advanced Database Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question ) == DialogResult.Yes ) {
                    _connectionString = txtCustomConnection.Text;
                    if ( radODBC.Checked )
                        _dbType = "odbc";
                    else if ( radOLEDB.Checked )
                        _dbType = "oledb";
                    else
                        _dbType = "access";
                    this.Close();
                }
            }
        }

        protected bool IsFormValid() {
            bool isValid = false;
            if ( txtCustomConnection.Text == "" )
                MessageBox.Show("You must enter a connection string or cancel this dialog box");
            else if ( !radODBC.Checked && !radOLEDB.Checked )
                MessageBox.Show("You must choose the connectio type or cancel this dialog box");
            else
                isValid = true;
            return isValid;
        }
    }
}
