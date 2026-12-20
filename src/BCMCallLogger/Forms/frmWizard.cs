using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;

namespace BCMCallLogger {
	public partial class frmWizard : Form {
		public frmWizard() {
			InitializeComponent();
            Icon = BCMCallLogger.Classes.AppIcon.Get();
		}

		protected int mNumberOfPages;
		protected int mCurrentPage;
		protected Panel mCurrentPanel;
		protected string mDatabase = "";
		protected string mLogPath = "";
        protected string mDatabaseType = DatabaseTypes.Sqlite;

        public Settings appSettings;

		public int NumberOfPages {
			get { return mNumberOfPages; }
			set { mNumberOfPages = value; }
		}

		public int CurrentPage {
			get { return mCurrentPage; }
			set { 
				mCurrentPage = value;
			}
		}

		public string Database {
			get { return mDatabase; }
			set { 
				mDatabase = value;
				txtCurrentlySelectedDatabase.Text = mDatabase;
			}
		}

        public string DatabaseType {
            get { return mDatabaseType; }
            set { mDatabaseType = value; }
        }

		public string LogPath {
			get { return mLogPath; }
			set { 
				mLogPath = value;
				txtCurrentlySelectedLogPath.Text = mLogPath;
			}
		}

		protected void changePage() {
			if ( mCurrentPage == 1 ) {
				cmdBack.Enabled = false;
                lblStepTitle.Text = "1. Choose / Create Database";
			} else {
				cmdBack.Enabled = true;
                lblStepTitle.Text = "2. Locate BCM Log File Directory";
            }
			if ( mCurrentPage == mNumberOfPages ) {
				cmdNext.Text = "&Finish";
			} else {
				cmdNext.Text = "&Next";
			}
			string key = "pnlContent" + mCurrentPage.ToString();
			mCurrentPanel.Visible = false;
			try {
				Panel p = (Panel)Controls.Find( key, true )[0];
				p.Visible = true;
				p.BringToFront();
				mCurrentPanel = p;
			} catch ( IndexOutOfRangeException ) {
			}
		}

		private void cmdBack_Click( object sender, EventArgs e ) {
			if ( validatePage() ) {
				mCurrentPage -= 1;
				changePage();
			}
		}

		private void cmdNext_Click( object sender, EventArgs e ) {
				if ( validatePage() ) {
					if ( mCurrentPage == mNumberOfPages ) {
						closeWizard();
					} else {
						mCurrentPage += 1;
						changePage();
					}
				}
		}

		protected bool validatePage() {
			bool mValid = false;
			switch ( mCurrentPage ) {
				case 1:
					if ( txtCurrentlySelectedDatabase.Text == "" ) {
						MessageBox.Show( this, "You must either choose an existing database or create a new one", "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Exclamation );
					} else if ( DatabaseTypes.IsFile( mDatabaseType ) && !File.Exists( txtCurrentlySelectedDatabase.Text ) ) {
						MessageBox.Show( this, "The selected database file could not be found. Choose an existing database or create a new one.", "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Exclamation );
					} else {
						mValid = true;
					}
					break;
				case 2:
					if ( txtCurrentlySelectedLogPath.Text == "" ) {
						MessageBox.Show( this, "You must select the folder containing the call log files", "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Exclamation );
					} else if ( !Directory.Exists( txtCurrentlySelectedLogPath.Text ) ) {
						MessageBox.Show( this, "The selected call log folder could not be found", "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Exclamation );
					} else {
						mValid = true;
					}
					break;
			}
			return mValid;
		}

		private void frmWizard_Load( object sender, EventArgs e ) {
			string key = "pnlContent" + mCurrentPage.ToString();
			Panel p = (Panel)Controls.Find( key, true )[0];
			mCurrentPanel = p;
			p.Visible = true;
			p.BringToFront();
		}

		private void cmdSelectExisting_Click( object sender, EventArgs e ) {
			ofdDB.Filter = frmMain.DatabaseFileFilter;
			ofdDB.FileName = "";
			if ( ofdDB.ShowDialog( this ) == DialogResult.OK && File.Exists( ofdDB.FileName ) ) {
				mDatabase = ofdDB.FileName;
				mDatabaseType = DatabaseTypes.FromFileName( ofdDB.FileName );
				txtCurrentlySelectedDatabase.Text = ofdDB.FileName;
			}
		}

		private void cmdChooseLogDir_Click( object sender, EventArgs e ) {
			if ( fldLogLocation.ShowDialog( this ) == DialogResult.OK && fldLogLocation.SelectedPath != "" ) {
				mLogPath = fldLogLocation.SelectedPath;
				txtCurrentlySelectedLogPath.Text = fldLogLocation.SelectedPath;
			}
		}

		private void closeWizard() {
            appSettings.LogFilePath = mLogPath;
            appSettings.DatabasePath = mDatabase;
            appSettings.DatabaseType = mDatabaseType;
            appSettings.Save();
            DialogResult = DialogResult.OK;
			this.Close();
		}

		private void cmdCreateNew_Click( object sender, EventArgs e ) {
			string path = frmMain.CreateDatabase( this, saveDatabase );
			if ( path != null ) {
				mDatabase = path;
				mDatabaseType = DatabaseTypes.FromFileName( path );
				txtCurrentlySelectedDatabase.Text = path;
			}
		}

        private void cmdCancel_Click( object sender, EventArgs e ) {
            if ( MessageBox.Show( this, "Are you sure you wish to close the wizard before it has completed? Your settings will not be changed.", "Close Wizard", MessageBoxButtons.YesNo, MessageBoxIcon.Question ) == DialogResult.Yes ) {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void cmdDBAdvanced_Click( object sender, EventArgs e ) {
            using ( frmWizardAdvanced frm = new frmWizardAdvanced() ) {
                frm.ShowDialog( this );
                if ( frm._connectionString != "" ) {
                    txtCurrentlySelectedDatabase.Text = frm._connectionString;
                    mDatabase = frm._connectionString;
                    mDatabaseType = frm._dbType;
                }
            }
        }
	}
}
