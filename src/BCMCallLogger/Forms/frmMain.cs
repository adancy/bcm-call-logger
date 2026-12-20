using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;
using BCMCallLogger.Forms;
using BCMCallLogger.Parsing;
using BCMCallLogger.Reports;

namespace BCMCallLogger
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            picIcon.Image = SystemIcons.Warning.ToBitmap();
        }

        public Settings appSettings;

        /// <summary>File dialog filter for call databases.</summary>
        internal const string DatabaseFileFilter = "Call Logger databases (*.sqlite;*.mdb)|*.sqlite;*.db;*.mdb|SQLite database (*.sqlite)|*.sqlite;*.db|Access database (*.mdb)|*.mdb|All files|*.*";

        /// <summary>File dialog filter used when creating a call database (SQLite is the default).</summary>
        internal const string NewDatabaseFileFilter = "SQLite database (*.sqlite)|*.sqlite|Access database (*.mdb)|*.mdb";

        #region Settings

        private bool IsDatabaseSet {
            get { return appSettings.DatabasePath != Settings.NotSet; }
        }

        private bool IsLogFolderSet {
            get { return appSettings.LogFilePath != Settings.NotSet; }
        }

        private CallDatabase OpenDatabase() {
            return CallDatabase.Open( appSettings.DatabasePath, appSettings.DatabaseType );
        }

        private bool CheckSettings() {
            if ( !IsDatabaseSet || !IsLogFolderSet )
                return false;
            if ( DatabaseTypes.IsFile( appSettings.DatabaseType ) && !File.Exists( appSettings.DatabasePath ) )
                return false;
            return Directory.Exists( appSettings.LogFilePath );
        }

        private void ShowError( string title, Exception ex ) {
            Util.StampLog( title + ": " + ex, "Error" );
            MessageBox.Show( this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error );
        }

        private static bool IsExpectedError( Exception ex ) {
            return ex is DatabaseException || ex is System.Data.Common.DbException || ex is IOException
                || ex is UnauthorizedAccessException || ex is FormatException || ex is InvalidOperationException;
        }

        #endregion

        #region Form and tabs

        private void frmMain_Load( object sender, EventArgs e ) {
            if ( !CheckSettings() )
                RunSetupWizard();
            cmbAdvancedReport.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Now.AddMonths( -1 );
            dtpTo.Value = Util.EndOfToday();
            tabPageHome_Selected();
        }

        private void tabMain_SelectedIndexChanged( object sender, EventArgs e ) {
            switch ( tabMain.SelectedIndex ) {
                case 0:
                    tabPageHome_Selected();
                    break;
                case 1:
                    tabPageReporting_Selected();
                    break;
                case 2:
                    tabPageCallData_Selected();
                    break;
                case 3:
                    tabPageSettings_Selected();
                    break;
            }
        }

        private void tabPageHome_Selected() {
            lblDBLocValue.Text = appSettings.DatabasePath;
            lblLogLocValue.Text = appSettings.LogFilePath;
            if ( !IsDatabaseSet ) {
                pnlWarning.Visible = true;
            } else {
                pnlWarning.Visible = false;
                ShowCallSummary();
            }
        }

        private void tabPageReporting_Selected() {
            grpReporting.Enabled = IsDatabaseSet;
        }

        private void tabPageCallData_Selected() {
            if ( !IsDatabaseSet ) {
                grpProcessBatch.Enabled = false;
                grpProcessIndividualFile.Enabled = false;
                return;
            }
            grpProcessIndividualFile.Enabled = true;
            grpProcessBatch.Enabled = IsLogFolderSet;
            clistFilesToProcess.Items.Clear();
            if ( IsLogFolderSet )
                PopulateFileList();
        }

        private void tabPageSettings_Selected() {
            lblDBLocationValue.Text = appSettings.DatabasePath;
            lblLogLocationValue.Text = appSettings.LogFilePath;
        }

        private void ShowCallSummary() {
            lblNumFilesValue.Text = "n/a";
            lblNumCallsValue.Text = "n/a";
            lblTotalTimeInValue.Text = "n/a";
            lblTotalTimeOutValue.Text = "n/a";
            CallSummary summary;
            try {
                using ( CallDatabase db = OpenDatabase() )
                    summary = db.GetSummary();
            } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                Util.StampLog( "Unable to read call summary: " + ex, "Error" );
                pnlWarning.Visible = true;
                lblWarning.Text = ex.Message;
                return;
            }
            lblNumFilesValue.Text = summary.FileCount.ToString( CultureInfo.CurrentCulture );
            lblNumCallsValue.Text = summary.CallCount.ToString( CultureInfo.CurrentCulture );
            lblTotalTimeInValue.Text = Util.FormatDuration( summary.IncomingSeconds );
            lblTotalTimeOutValue.Text = Util.FormatDuration( summary.OutgoingSeconds );
            if ( summary.CallCount == 0 ) {
                pnlWarning.Visible = true;
                lblWarning.Text = "There are no calls to report on. Use the 'Process Calls' tab to start processing log files";
            }
        }

        #endregion

        #region Menus

        private void exitToolStripMenuItem_Click( object sender, EventArgs e ) {
            Application.Exit();
        }

        private void mnuFileExit_Click( object sender, EventArgs e ) {
            Application.Exit();
        }

        private void mnuHelpAbout_Click( object sender, EventArgs e ) {
            using ( frmAbout frm = new frmAbout() )
                frm.ShowDialog( this );
        }

        #endregion

        #region Settings tab

        private void cmdSetLogLocation_Click( object sender, EventArgs e ) {
            if ( fldLogLocation.ShowDialog( this ) == DialogResult.OK && fldLogLocation.SelectedPath != "" ) {
                appSettings.LogFilePath = fldLogLocation.SelectedPath;
                appSettings.Save();
                lblLogLocationValue.Text = appSettings.LogFilePath;
            }
        }

        private void cmdOpenDB_Click( object sender, EventArgs e ) {
            ofdDatabase.Filter = DatabaseFileFilter;
            ofdDatabase.FileName = "";
            if ( ofdDatabase.ShowDialog( this ) == DialogResult.OK && File.Exists( ofdDatabase.FileName ) ) {
                appSettings.DatabasePath = ofdDatabase.FileName;
                appSettings.DatabaseType = DatabaseTypes.FromFileName( ofdDatabase.FileName );
                appSettings.Save();
                lblDBLocationValue.Text = appSettings.DatabasePath;
            }
        }

        private void cmdCreateDB_Click( object sender, EventArgs e ) {
            string path = CreateDatabase( this, saveDatabase );
            if ( path != null ) {
                appSettings.DatabasePath = path;
                appSettings.DatabaseType = DatabaseTypes.FromFileName( path );
                appSettings.Save();
                lblDBLocationValue.Text = path;
            }
        }

        /// <summary>Asks for a location and creates a new SQLite or Access call database there.</summary>
        /// <returns>The new database's path, or null if cancelled or it could not be created.</returns>
        internal static string CreateDatabase( IWin32Window owner, SaveFileDialog dialog ) {
            dialog.Title = "Choose location for the new call database";
            dialog.Filter = NewDatabaseFileFilter;
            dialog.FilterIndex = 1;
            dialog.DefaultExt = "sqlite";
            dialog.FileName = "call_database.sqlite";
            dialog.OverwritePrompt = false;
            if ( dialog.ShowDialog( owner ) != DialogResult.OK )
                return null;
            string path = dialog.FileName;
            try {
                if ( File.Exists( path ) ) {
                    MessageBox.Show( owner, "A file with that name already exists. To use an existing database, choose 'Open existing database' instead.", "Create Database", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                    return null;
                }
                if ( DatabaseTypes.FromFileName( path ) == DatabaseTypes.Access )
                    CallDatabase.CreateAccess( path, Path.Combine( AppDomain.CurrentDomain.BaseDirectory, "master.md_" ) );
                else
                    CallDatabase.CreateSqlite( path );
                return path;
            } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                Util.StampLog( "Unable to create database: " + ex, "Error" );
                MessageBox.Show( owner, ex.Message, "Create Database", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return null;
            }
        }

        private void cmdAdvancedDatabase_Click( object sender, EventArgs e ) {
            if ( MessageBox.Show( this, "Warning! Only change advanced database settings if you are sure you know what you are doing. You can render BCM Call Logger unusable if you are not careful.", "Change Database Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question ) != DialogResult.Yes )
                return;
            using ( frmWizardAdvanced frm = new frmWizardAdvanced() ) {
                if ( !DatabaseTypes.IsFile( appSettings.DatabaseType ) ) {
                    frm.SetConnectionString( appSettings.DatabasePath );
                    frm.SetConnectionType( appSettings.DatabaseType );
                }
                frm.ShowDialog( this );
                if ( frm._connectionString != "" ) {
                    appSettings.DatabaseType = frm._dbType;
                    appSettings.DatabasePath = frm._connectionString;
                    appSettings.Save();
                    lblDBLocationValue.Text = appSettings.DatabasePath;
                }
            }
        }

        private void cmdRunSetupWizard_Click( object sender, EventArgs e ) {
            RunSetupWizard();
            tabPageSettings_Selected();
        }

        private void RunSetupWizard() {
            using ( frmWizard frm = new frmWizard() ) {
                frm.appSettings = appSettings;
                frm.NumberOfPages = 2;
                frm.CurrentPage = 1;
                if ( IsDatabaseSet ) {
                    frm.Database = appSettings.DatabasePath;
                    frm.DatabaseType = appSettings.DatabaseType;
                }
                if ( IsLogFolderSet )
                    frm.LogPath = appSettings.LogFilePath;
                frm.ShowDialog( this );
            }
        }

        #endregion

        #region Process Calls tab

        private void PopulateFileList() {
            try {
                using ( CallDatabase db = OpenDatabase() ) {
                    foreach ( string file in new LogImporter( db ).GetFilesToProcess( appSettings.LogFilePath ) )
                        clistFilesToProcess.Items.Add( Path.GetFileName( file ), true );
                }
            } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                ShowError( "Unable to list log files", ex );
            }
        }

        /// <summary>The date format chosen on the Process Calls tab, or null for automatic detection.</summary>
        private CultureInfo SelectedDateFormat() {
            if ( radDateFormatUK.Checked )
                return CultureInfo.GetCultureInfo( "en-GB" );
            if ( radDateFormatUS.Checked )
                return CultureInfo.GetCultureInfo( "en-US" );
            return null;
        }

        /// <summary>The log format chosen for a single file, or Unknown for automatic detection.</summary>
        private LogFormat SelectedLogFormat() {
            if ( radNorstarAll.Checked )
                return LogFormat.NorstarStandard;
            if ( radNorstarRealTime.Checked )
                return LogFormat.NorstarRealTime;
            if ( radSL1.Checked )
                return LogFormat.SL1;
            if ( radAvayaIPOffice.Checked )
                return LogFormat.AvayaIPOffice;
            return LogFormat.Unknown;
        }

        private void cmdSelectFileToProcess_Click( object sender, EventArgs e ) {
            using ( OpenFileDialog dialog = new OpenFileDialog() ) {
                dialog.Title = "Choose call log file to process";
                dialog.Filter = "All files|*.*";
                bool selected = dialog.ShowDialog( this ) == DialogResult.OK && dialog.FileName != "";
                txtFileToProcess.Text = selected ? dialog.FileName : "";
                cmdProcessFile.Enabled = selected;
            }
        }

        private void cmdProcessFile_Click( object sender, EventArgs e ) {
            string fileName = txtFileToProcess.Text;
            if ( !File.Exists( fileName ) ) {
                MessageBox.Show( this, "The selected file could not be found.", "Process single log file", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }
            Cursor.Current = Cursors.WaitCursor;
            try {
                using ( CallDatabase db = OpenDatabase() ) {
                    LogImporter importer = new LogImporter( db );
                    if ( importer.IsProcessed( fileName ) &&
                         MessageBox.Show( this, "This log file appears to have already been processed. To avoid duplicate log data we do not recommend the same file is processed more than once. Are you sure you wish to continue?", "Process single log file", MessageBoxButtons.YesNo, MessageBoxIcon.Warning ) != DialogResult.Yes )
                        return;

                    progProcessing.Value = 0;
                    ParseResult result = importer.ImportFile( fileName, SelectedLogFormat(), SelectedDateFormat() );
                    progProcessing.Value = 100;
                    if ( result.Format == LogFormat.Unknown )
                        MessageBox.Show( this, "Processed file: " + fileName + ", but it is not in a recognised call log format. Did you choose the correct log file format?", "Process single log file" );
                    else if ( result.Calls.Count == 0 )
                        MessageBox.Show( this, "Processed file: " + fileName + ", but no calls were found. Did you choose the correct log file format?", "Process single log file" );
                    else
                        MessageBox.Show( this, "Processed file: " + fileName + " - " + result.ItemCount + " log entries read and " + result.Calls.Count + " calls added.", "Process single log file" );
                }
            } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                ShowError( "Unable to process " + Path.GetFileName( fileName ), ex );
            } finally {
                progProcessing.Value = 0;
                Cursor.Current = Cursors.Default;
            }
        }

        private void cmdProcessSelected_Click( object sender, EventArgs e ) {
            List<string> files = new List<string>();
            foreach ( object item in clistFilesToProcess.CheckedItems )
                files.Add( Path.Combine( appSettings.LogFilePath, item.ToString() ) );
            if ( files.Count == 0 )
                return;

            progProcessing.Value = 0;
            Cursor.Current = Cursors.WaitCursor;
            int processed = 0;
            List<string> failures = new List<string>();
            try {
                using ( CallDatabase db = OpenDatabase() ) {
                    LogImporter importer = new LogImporter( db );
                    for ( int i = 0; i < files.Count; i++ ) {
                        try {
                            ParseResult result = importer.ImportFile( files[i], LogFormat.Unknown, SelectedDateFormat() );
                            if ( result.Format == LogFormat.Unknown )
                                failures.Add( Path.GetFileName( files[i] ) + ": not a recognised call log format" );
                            else
                                processed++;
                        } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                            Util.StampLog( "Unable to process " + files[i] + ": " + ex, "Error" );
                            failures.Add( Path.GetFileName( files[i] ) + ": " + ex.Message );
                        }
                        progProcessing.Value = ( i + 1 ) * 100 / files.Count;
                        progProcessing.Update();
                        Application.DoEvents();
                    }
                }
            } catch ( Exception ex ) when ( IsExpectedError( ex ) ) {
                ShowError( "Unable to process log files", ex );
            } finally {
                Cursor.Current = Cursors.Default;
            }

            if ( failures.Count == 0 )
                MessageBox.Show( this, "All files processed! (" + processed + ")", "Process log files" );
            else
                MessageBox.Show( this, processed + " file(s) processed. These files could not be processed:\n\n" + string.Join( "\n", failures ), "Process log files", MessageBoxButtons.OK, MessageBoxIcon.Warning );
            progProcessing.Value = 0;
            tabPageCallData_Selected();
        }

        private void radNorstarRealTime_CheckedChanged( object sender, EventArgs e ) {
            if ( radNorstarRealTime.Checked ) {
                MessageBox.Show( this, "You have chosen to import a log file in Norstar Real Time format. Currently this format is only supported for incoming calls - no outgoing calls from this log file will be added to the system if you use this format.\n", "Import Log File - Norstar Real Time format", MessageBoxButtons.OK );
            }
        }

        private void radSL1_CheckedChanged( object sender, EventArgs e ) {
            if ( radSL1.Checked ) {
                MessageBox.Show( this, "Warning! SL-1 log format support is experimental and may not work properly. If you encounter any problems, please report an issue at https://github.com/adancy/bcm-call-logger/issues with the details, enclosing a sample of the relevant log file with any personal data removed. Click OK to proceed...", "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Exclamation );
            }
        }

        #endregion

        #region Reporting tab

        private void dtpFrom_ValueChanged( object sender, EventArgs e ) {
            radPeriodBetween.Select();
        }

        private void dtpTo_ValueChanged( object sender, EventArgs e ) {
            radPeriodBetween.Select();
        }

        /// <summary>The report filter chosen on the Reporting tab.</summary>
        private CallFilter SelectedFilter() {
            CallFilter filter = new CallFilter();
            if ( radPeriodMonth.Checked ) {
                filter.From = DateTime.Now.AddDays( -30 ).Date;
                filter.To = Util.EndOfToday();
            } else if ( radPeriodBetween.Checked ) {
                filter.From = dtpFrom.Value.Date;
                filter.To = Util.EndOfDay( dtpTo.Value );
            }
            if ( radCallFilterIncoming.Checked )
                filter.CallTypes = chkCallFilterIncomingTransferred.Checked ? "IT" : "I";
            else if ( radCallFilterOutgoing.Checked )
                filter.CallTypes = "O";
            return filter;
        }

        private void cmdReport_Click( object sender, EventArgs e ) {
            Cursor.Current = Cursors.WaitCursor;
            frmReport frm = new frmReport();
            frm.appSettings = appSettings;
            frm.Filter = SelectedFilter();
            frm.Show();
        }

        private void cmdAdvanced_Click( object sender, EventArgs e ) {
            switch ( cmbAdvancedReport.SelectedIndex ) {
                case 0:
                    ShowReport( ReportKind.Overview );
                    break;
                case 1:
                    ShowReport( ReportKind.ExtensionSummary );
                    break;
                case 2:
                    ShowReport( ReportKind.LineSummary );
                    break;
                default:
                    ShowReport( ReportKind.CallDetail );
                    break;
            }
        }

        private void cmdCallDetail_Click( object sender, EventArgs e ) {
            ShowReport( ReportKind.CallDetail );
        }

        private void ShowReport( ReportKind report ) {
            Cursor.Current = Cursors.WaitCursor;
            frmReportViewer frm = new frmReportViewer();
            frm.appSettings = appSettings;
            frm.Report = report;
            frm.Filter = SelectedFilter();
            frm.Show();
        }

        #endregion
    }
}
