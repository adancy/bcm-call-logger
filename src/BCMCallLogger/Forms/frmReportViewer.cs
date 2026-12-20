using System;
using System.Data;
using System.Windows.Forms;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;
using BCMCallLogger.Reports;

namespace BCMCallLogger.Forms {
    /// <summary>Shows one of the RDLC reports for the calls matching a filter.</summary>
    public partial class frmReportViewer : Form {
        public frmReportViewer() {
            InitializeComponent();
            Icon = AppIcon.Get();
        }

        public Settings appSettings;

        /// <summary>Which report to show.</summary>
        public ReportKind Report { get; set; } = ReportKind.Overview;

        /// <summary>Which calls to include.</summary>
        public CallFilter Filter { get; set; } = new CallFilter();

        private void frmReportViewer_Load( object sender, EventArgs e ) {
            Text = ReportCatalog.Title( Report ) + " - BCM Call Logger";
            DataTable calls;
            try {
                using ( CallDatabase db = CallDatabase.Open( appSettings.DatabasePath, appSettings.DatabaseType ) )
                    calls = db.GetCalls( Filter );
            } catch ( Exception ex ) when ( ex is DatabaseException || ex is System.Data.Common.DbException ) {
                Util.StampLog( "Unable to load report: " + ex, "Error" );
                MessageBox.Show( this, ex.Message, "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Error );
                Close();
                return;
            } finally {
                Cursor.Current = Cursors.Default;
            }

            ReportCatalog.Load( rptviewMain.LocalReport, Report, calls, Filter );
            rptviewMain.SetDisplayMode( Microsoft.Reporting.WinForms.DisplayMode.PrintLayout );
            rptviewMain.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            rptviewMain.RefreshReport();
        }
    }
}
