using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

using CsvHelper;
using CsvHelper.Configuration;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;

namespace BCMCallLogger {
	public partial class frmReport : Form {
		public frmReport() {
			InitializeComponent();
			Icon = AppIcon.Get();
		}

		protected DataSet dsMain = new DataSet();
        public Settings appSettings;
        int mRowsToPrint = 0;
        int mRowsPerPage = 40;
        int mRowsPrinted = 0;

		/// <summary>Which calls to show.</summary>
		public CallFilter Filter { get; set; } = new CallFilter();

		private void closeToolStripMenuItem_Click( object sender, EventArgs e ) {
			this.Close();
		}

		private void frmReport_Load( object sender, EventArgs e ) {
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
			calls.Columns.Remove( "ID" );
			calls.TableName = "Table";
			dsMain.Tables.Add( calls );
			calls.Columns[0].ColumnName = "Date/Time";
			calls.Columns[1].ColumnName = "Line";
			calls.Columns[2].ColumnName = "Ext";
			calls.Columns[3].ColumnName = "<=>";
			calls.Columns[4].ColumnName = "Result";
			calls.Columns[5].ColumnName = "No. Called";
			calls.Columns[6].ColumnName = "Incoming No.";
			calls.Columns[7].ColumnName = "Ring Time";
			calls.Columns[8].ColumnName = "Hold Time";
			calls.Columns[9].ColumnName = "Call Time";
			gridReport.DataSource = dsMain;
			gridReport.DataMember = "Table";
			gridReport.Refresh();
			gridReport.Columns[3].ToolTipText = "In = Incoming\nOut = Outgoing\nFrmTr = From Transfer\nUnkn = Unknown";
			gridReport.Columns[4].ToolTipText = "Tran = Transferred\nAban = Abandoned\nOK = Released (success)\nNoAns = No Answer\nUnkn = Unknown";
			gridReport.Columns[5].ToolTipText = "For incoming calls this is the DDI number dialled by the caller. For outgoing calls this is the number the call was made to.";
			gridReport.Columns[6].ToolTipText = "For incoming calls this is the CallerID of the incoming number. For outgoing calls this is the DDI the call originated from.";
			gridReport.Columns[7].ToolTipText = "Time in seconds the call was ringing before pickup.";
			gridReport.Columns[8].ToolTipText = "Time in seconds the call spent on hold.";
			gridReport.Columns[9].ToolTipText = "Total duration of the call in seconds.";
            mRowsToPrint = calls.Rows.Count;
            pdocReport.DefaultPageSettings.Landscape = true;
		}

		/// <summary>Opens another report window showing the calls matching <paramref name="filter"/>.</summary>
		private void OpenReport( CallFilter filter ) {
			frmReport frm = new frmReport();
			frm.appSettings = this.appSettings;
			frm.Filter = filter;
			frm.Show();
		}

		private string SelectedCellText( string column ) {
			if ( gridReport.SelectedRows.Count == 0 )
				return "";
			object value = gridReport.SelectedRows[0].Cells[column].Value;
			return value == null ? "" : value.ToString();
		}

		private void lookupCallerToolStripMenuItem_Click( object sender, EventArgs e ) {
			string caller = SelectedCellText( "Incoming No." );
			if ( caller != "" )
				OpenReport( new CallFilter { Number = caller } );
		}

		private void gridReport_MouseDown( object sender, MouseEventArgs e ) {
			if ( e.Button == MouseButtons.Right ) {
				DataGridView.HitTestInfo hti = gridReport.HitTest( e.X, e.Y );
				if ( hti.RowIndex >= 0 )
					gridReport.Rows[hti.RowIndex].Selected = true;
			}
		}

		private void lookupCalledNumberToolStripMenuItem_Click( object sender, EventArgs e ) {
			string called = SelectedCellText( "No. Called" );
			if ( called != "" )
				OpenReport( new CallFilter { Number = called } );
		}

		private void allCallsToThisStationToolStripMenuItem_Click( object sender, EventArgs e ) {
			string station = SelectedCellText( "Ext" );
			if ( station != "" )
				OpenReport( new CallFilter { Station = station } );
		}

		private void exportToolStripMenuItem_Click( object sender, EventArgs e ) {
			saveExport.FileName = "export_" + DateTime.Now.ToString( "yyyyMMddHHmm", CultureInfo.InvariantCulture ) + ".csv";
			DialogResult res = saveExport.ShowDialog( this );
			if ( res == DialogResult.OK ) {
				try {
					ExportGrid( saveExport.FileName, gridReport );
					MessageBox.Show( this, "Export was successful", "BCM Call Logger" );
				} catch ( Exception ex ) when ( ex is IOException || ex is UnauthorizedAccessException ) {
					Util.StampLog( "Unable to export report: " + ex, "Error" );
					MessageBox.Show( this, "Unable to export the report: " + ex.Message, "BCM Call Logger", MessageBoxButtons.OK, MessageBoxIcon.Error );
				}
			}
		}

		/// <summary>
		/// Writes the grid to a CSV file as displayed. Values are quoted where needed, and values that a spreadsheet
		/// would treat as a formula (starting with =, @, tab or carriage return) are escaped.
		/// </summary>
		internal static void ExportGrid( string filename, DataGridView grid ) {
			CsvConfiguration config = new CsvConfiguration( CultureInfo.CurrentCulture ) {
				InjectionOptions = InjectionOptions.Escape,
				// '+' and '-' are left alone so that international phone numbers export unchanged.
				InjectionCharacters = new[] { '=', '@', '\t', '\r' }
			};
			using ( StreamWriter stream = new StreamWriter( filename, false, new UTF8Encoding( true ) ) )
			using ( CsvWriter csv = new CsvWriter( stream, config ) ) {
				foreach ( DataGridViewColumn col in grid.Columns )
					csv.WriteField( col.HeaderText );
				csv.NextRecord();
				foreach ( DataGridViewRow row in grid.Rows ) {
					if ( row.IsNewRow )
						continue;
					foreach ( DataGridViewCell cell in row.Cells )
						csv.WriteField( Convert.ToString( cell.FormattedValue, CultureInfo.CurrentCulture ) );
					csv.NextRecord();
				}
			}
		}

        private void toolStripFindByNumberTxtNumber_KeyUp( object sender, KeyEventArgs e ) {
            if ( e.KeyCode == Keys.Enter && toolStripFindByNumberTxtNumber.TextBox.Text.Trim().Length > 0 )
                OpenReport( new CallFilter { Number = toolStripFindByNumberTxtNumber.TextBox.Text.Trim() } );
        }

        private void gridReport_CellFormatting( object sender, DataGridViewCellFormattingEventArgs e ) {
            switch ( e.ColumnIndex ) {
                case 3:
                    switch ( e.Value.ToString() ) {
                        case "0":
                            e.Value = "In";
                            break;
                        case "1":
                            e.Value = "Out";
                            break;
                        case "2":
                            e.Value = "FrmTr";
                            break;
                        case "3":
                            e.Value = "Unkn";
                            break;
                    }
                    break;
                case 4:
                    switch ( e.Value.ToString() ) {
                        case "0":
                            e.Value = "Tran";
                            break;
                        case "1":
                            e.Value = "Aban";
                            break;
                        case "2":
                            e.Value = "OK";
                            break;
                        case "3":
                            e.Value = "NoAns";
                            break;
                        case "4":
                            e.Value = "Unkn";
                            break;
                    }
                    break;
            }
        }

        private void printToolStripMenuItem_Click( object sender, EventArgs e ) {
            mRowsPrinted = 0;
            prnprevMain.ShowDialog();
        }

        private void pdocReport_PrintPage( object sender, System.Drawing.Printing.PrintPageEventArgs e ) {
            int rowPos = 25;
            DrawReportHeader( e.Graphics, ref rowPos );
            rowPos += 40;

            DrawBody( e.Graphics, rowPos );
            if ( mRowsPrinted < mRowsToPrint )
                e.HasMorePages = true;
            else
                mRowsPrinted = 0;
        }

        private void DrawReportHeader( Graphics g, ref int y_value ) {
            int x_value = 50;
            Font bold = new Font( this.Font, FontStyle.Bold );

            foreach ( DataGridViewColumn col in gridReport.Columns ) {
                g.DrawString( col.HeaderText, bold, Brushes.Black,
                         (float)x_value, (float)y_value );

                if ( col.Name == "Date/Time" || col.Name == "<=>" || col.Name == "Result" )
                    x_value += col.Width + 40;
                else
                    x_value += col.Width + 10;
            }
        }

        private void DrawBody( Graphics g, int y_value ) {
            int x_value;

            int noRows = mRowsPerPage;
            int mRowsOutstanding = mRowsToPrint - mRowsPrinted;
            if ( mRowsOutstanding < noRows )
                noRows = mRowsOutstanding;

            for ( int i = 0; i < noRows; ++i ) {
                DataRow dr =
                        ( (DataTable)dsMain.Tables["Table"] ).Rows[i + mRowsPrinted];
                x_value = 50;
                // draw a solid line
                //g.DrawLine( Pens.Black, new Point( 0, y_value ),
                //        new Point( this.Width, y_value ) );
                foreach ( DataGridViewColumn dc in gridReport.Columns ) {
                    string text = dr[dc.DataPropertyName].ToString();
                    switch ( dc.Name ) {
                        case ("<=>"):
                            switch ( text ) {
                                case "0":
                                    text = "Incoming";
                                    break;
                                case "1":
                                    text = "Outgoing";
                                    break;
                                case "2":
                                    text = "From Transfer";
                                    break;
                                case "3":
                                    text = "Unknown";
                                    break;
                            }
                            break;
                        case "Result":
                            switch ( text ) {
                                case "0":
                                    text = "Transferred";
                                    break;
                                case "1":
                                    text = "Abandoned";
                                    break;
                                case "2":
                                    text = "OK";
                                    break;
                                case "3":
                                    text = "No Answer";
                                    break;
                                case "4":
                                    text = "Unknown";
                                    break;
                            }
                            break;
                    }
                    g.DrawString( text, this.Font, Brushes.Black, (float)x_value, (float)y_value + 2f );
                    if ( dc.Name == "Date/Time" || dc.Name == "<=>" || dc.Name == "Result" )
                        x_value += dc.Width + 40;
                    else
                        x_value += dc.Width + 10;
                }
                y_value += 17;
            }
            mRowsPrinted += noRows;
        }
	}
}