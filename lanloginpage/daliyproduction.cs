using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace lanloginpage
{
    public partial class daliyproduction : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=lan_erp;Trusted_Connection=True;Connect Timeout=30;";

        private const string FormatNo = "LAN/PROD/F-02";
        private const string RevNo = "00";
        private readonly DateTime RevDate = new DateTime(2026, 5, 19);

        private const string AbsoluteLogoPath = @"D:\lan noida\lanloginpage\lanloginpage\bin\Debug\Assets\lanlogobgre.jpg.png";

        // SMTP sender credentials are loaded from environment variables/appSettings.
        private static string SmtpEmail { get { return SecureAppConfig.SmtpEmail; } }
        private static string GmailAppPassword { get { return SecureAppConfig.SmtpPassword; } }

        private DataGridView TargetGrid => dataGridView1;

        public daliyproduction()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            try
            {
                if (File.Exists(AbsoluteLogoPath))
                    this.pictureBoxLogo.Image = System.Drawing.Image.FromFile(AbsoluteLogoPath);
            }
            catch { }

            try
            {
                EnsureDailyProductionTableExists();
                EnsureEmailSettingsTableExists();
            }
            catch
            {
                // Errors will be shown during Save/Mail if needed.
            }

            if (TargetGrid != null)
            {
                TargetGrid.RowHeadersVisible = false;
                TargetGrid.AllowUserToAddRows = true;

                InitializeGridColumns();

                TargetGrid.CellContentClick -= dataGridView1_CellContentClick_1;
                TargetGrid.CellContentClick += dataGridView1_CellContentClick_1;

                TargetGrid.RowsAdded += (s, ev) => UpdateRowSerialNumbers();
                TargetGrid.RowsRemoved += (s, ev) => UpdateRowSerialNumbers();

                TargetGrid.ColumnHeaderMouseDoubleClick -= TargetGrid_ColumnHeaderMouseDoubleClick;
                TargetGrid.ColumnHeaderMouseDoubleClick += TargetGrid_ColumnHeaderMouseDoubleClick;
            }

            btnLoad_Click(this, EventArgs.Empty);
        }

        private void InitializeGridColumns()
        {
            if (TargetGrid == null) return;

            if (TargetGrid.Columns.Count == 0)
            {
                TargetGrid.Columns.Clear();

                TargetGrid.Columns.Add("colSNo", "S.NO");
                TargetGrid.Columns.Add("CustomerMeterModel", "Customer / Meter Model");
                TargetGrid.Columns.Add("CustomerOrderQty", "Customer Order Qty.");
                TargetGrid.Columns.Add("LotReceivedForProduction", "Lot received for Production");
                TargetGrid.Columns.Add("FinalMeterPackedToday", "Final Meter Packed Today");
                TargetGrid.Columns.Add("FinalMeterPackedSerialNo", "Final Meter Packed Serial No.");
                TargetGrid.Columns.Add("ClosingWIPBalance", "Closing WIP balance");
                TargetGrid.Columns.Add("CumulativeFinalPacked", "Cumulative Final Packed");
                TargetGrid.Columns.Add("CumulativeLotReceived", "Cumulative Lot received");
                TargetGrid.Columns.Add("RemarksPendingActivity", "Remarks / Pending Activity");
            }

            if (TargetGrid.Columns.Contains("colSNo"))
            {
                TargetGrid.Columns["colSNo"].Width = 55;
                TargetGrid.Columns["colSNo"].ReadOnly = true;
                TargetGrid.Columns["colSNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            AddDeleteColumnAtEnd();
        }

        private void TargetGrid_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex != -1) return;

            Form prompt = new Form()
            {
                Width = 400,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Add Unlimited Column",
                StartPosition = FormStartPosition.CenterParent
            };

            Label textLabel = new Label()
            {
                Left = 20,
                Top = 20,
                Width = 350,
                Text = "Enter the header title for your new production matrix column:"
            };

            TextBox inputBox = new TextBox()
            {
                Left = 20,
                Top = 50,
                Width = 340,
                Text = "New Column"
            };

            Button confirmation = new Button()
            {
                Text = "OK",
                Left = 280,
                Width = 80,
                Top = 85,
                DialogResult = DialogResult.OK
            };

            confirmation.Click += (senderPrompt, ePrompt) => { prompt.Close(); };

            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            if (prompt.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(inputBox.Text))
            {
                string newHeaderName = inputBox.Text.Trim();

                RemoveDeleteColumnIfExists();

                string dynamicKeyName = "CustomCol_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                TargetGrid.Columns.Add(dynamicKeyName, newHeaderName);

                AddDeleteColumnAtEnd();

                MessageBox.Show(
                    "Column '" + newHeaderName + "' successfully attached to matrix grid canvas!",
                    "Column Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void AddDeleteColumnAtEnd()
        {
            if (TargetGrid == null) return;

            if (TargetGrid.Columns.Contains("Action")) return;

            DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn();
            deleteCol.Name = "Action";
            deleteCol.HeaderText = "Action";
            deleteCol.Text = "Delete";
            deleteCol.UseColumnTextForButtonValue = true;
            deleteCol.Width = 80;

            TargetGrid.Columns.Add(deleteCol);
        }

        private void RemoveDeleteColumnIfExists()
        {
            if (TargetGrid == null) return;

            if (TargetGrid.Columns.Contains("Action"))
                TargetGrid.Columns.Remove("Action");
        }

        private void UpdateRowSerialNumbers()
        {
            if (TargetGrid == null || TargetGrid.Columns.Count == 0) return;
            if (!TargetGrid.Columns.Contains("colSNo")) return;

            for (int i = 0; i < TargetGrid.Rows.Count; i++)
            {
                if (!TargetGrid.Rows[i].IsNewRow)
                    TargetGrid.Rows[i].Cells["colSNo"].Value = (i + 1).ToString();
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (TargetGrid == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (TargetGrid.Columns[e.ColumnIndex].Name == "Action")
            {
                if (!TargetGrid.Rows[e.RowIndex].IsNewRow)
                {
                    DialogResult dialogResult = MessageBox.Show(
                        "Are you sure you want to remove this line item row?",
                        "Confirm Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        TargetGrid.Rows.RemoveAt(e.RowIndex);
                        UpdateRowSerialNumbers();
                    }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form admindash = Application.OpenForms["admindashboard"];

            if (admindash != null)
                admindash.Show();
            else
                new admindashboard().Show();

            this.Hide();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (TargetGrid == null) return;

            try
            {
                EnsureDailyProductionTableExists();

                string sqlQuery = "SELECT * FROM dbo.DailyProductionReport";

                using (SqlConnection dbConnection = new SqlConnection(connectionString))
                using (SqlCommand dbCommand = new SqlCommand(sqlQuery, dbConnection))
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(dbCommand))
                {
                    DataTable dataTable = new DataTable();

                    dbConnection.Open();
                    dataAdapter.Fill(dataTable);

                    RemoveDeleteColumnIfExists();
                    TargetGrid.Rows.Clear();

                    if (dataTable.Rows.Count > 0)
                    {
                        int trackingCounter = 1;

                        foreach (DataRow dr in dataTable.Rows)
                        {
                            int rowIndex = TargetGrid.Rows.Add();
                            DataGridViewRow row = TargetGrid.Rows[rowIndex];

                            if (TargetGrid.Columns.Contains("colSNo"))
                                row.Cells["colSNo"].Value = trackingCounter.ToString();

                            string modelVal = SafeGetSqlValue(dr, "CustomerMeterModel", "Model");
                            string qtyVal = SafeGetSqlValue(dr, "CustomerOrderQty", "OrderQty");
                            string lotVal = SafeGetSqlValue(dr, "LotReceivedForProduction", "LotRec");
                            string packVal = SafeGetSqlValue(dr, "FinalMeterPackedToday", "Packed");
                            string serialVal = SafeGetSqlValue(dr, "FinalMeterPackedSerialNo", "SerialNo");
                            string wipVal = SafeGetSqlValue(dr, "ClosingWIPBalance", "Wip");

                            string cumPVal = SafeGetSqlValue(dr, "BronzeFinalPacked", "CumulativeFinalPacked");
                            if (string.IsNullOrEmpty(cumPVal))
                                cumPVal = SafeGetSqlValue(dr, "CumPacked", "CumulativeFinalPacked");

                            string cumLVal = SafeGetSqlValue(dr, "CumulativeLotReceived", "CumLot");
                            string remVal = SafeGetSqlValue(dr, "RemarksPendingActivity", "Remarks");

                            for (int i = 0; i < TargetGrid.Columns.Count; i++)
                            {
                                string programmaticName = TargetGrid.Columns[i].Name;
                                string headerText = TargetGrid.Columns[i].HeaderText;

                                if (programmaticName == "CustomerMeterModel" || programmaticName == "colModel" || headerText == "Customer / Meter Model")
                                    row.Cells[i].Value = modelVal;
                                else if (programmaticName == "CustomerOrderQty" || programmaticName == "colOrderQty" || headerText == "Customer Order Qty.")
                                    row.Cells[i].Value = qtyVal;
                                else if (programmaticName == "LotReceivedForProduction" || programmaticName == "colLotRec" || headerText == "Lot received for Production")
                                    row.Cells[i].Value = lotVal;
                                else if (programmaticName == "FinalMeterPackedToday" || programmaticName == "colPacked" || headerText == "Final Meter Packed Today")
                                    row.Cells[i].Value = packVal;
                                else if (programmaticName == "FinalMeterPackedSerialNo" || programmaticName == "Column1" || headerText == "Final Meter Packed Serial No.")
                                    row.Cells[i].Value = serialVal;
                                else if (programmaticName == "ClosingWIPBalance" || programmaticName == "colWip" || headerText == "Closing WIP balance")
                                    row.Cells[i].Value = wipVal;
                                else if (programmaticName == "AlternativeFinalPacked" || programmaticName == "CumulativeFinalPacked" || programmaticName == "colCumPacked" || headerText == "Cumulative Final Packed")
                                    row.Cells[i].Value = cumPVal;
                                else if (programmaticName == "CumulativeLotReceived" || programmaticName == "colCumLot" || headerText == "Cumulative Lot received")
                                    row.Cells[i].Value = cumLVal;
                                else if (programmaticName == "RemarksPendingActivity" || programmaticName == "colRemarks" || headerText == "Remarks / Pending Activity")
                                    row.Cells[i].Value = remVal;
                            }

                            trackingCounter++;
                        }
                    }

                    AddDeleteColumnAtEnd();
                    UpdateRowSerialNumbers();
                }
            }
            catch (Exception dbError)
            {
                MessageBox.Show(
                    "Database read failure: " + dbError.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string SafeGetSqlValue(DataRow dr, string primaryColumn, string fallbackColumn)
        {
            if (dr.Table.Columns.Contains(primaryColumn))
                return dr[primaryColumn] == DBNull.Value ? "" : dr[primaryColumn].ToString();

            if (dr.Table.Columns.Contains(fallbackColumn))
                return dr[fallbackColumn] == DBNull.Value ? "" : dr[fallbackColumn].ToString();

            foreach (DataColumn col in dr.Table.Columns)
            {
                if (col.ColumnName.IndexOf(fallbackColumn, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    col.ColumnName.IndexOf(primaryColumn, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return dr[col.ColumnName] == DBNull.Value ? "" : dr[col.ColumnName].ToString();
                }
            }

            return "";
        }

        public void btnSave_Click(object sender, EventArgs e)
        {
            if (TargetGrid == null) return;
            TargetGrid.EndEdit();

            try
            {
                EnsureDailyProductionTableExists();

                using (SqlConnection dbConnection = new SqlConnection(connectionString))
                {
                    dbConnection.Open();

                    using (SqlCommand delCmd = new SqlCommand("DELETE FROM dbo.DailyProductionReport", dbConnection))
                    {
                        delCmd.ExecuteNonQuery();
                    }

                    string insertQuery = @"
INSERT INTO dbo.DailyProductionReport
(
    FormatNo,
    RevNo,
    RevDate,
    CustomerMeterModel,
    CustomerOrderQty,
    LotReceivedForProduction,
    FinalMeterPackedToday,
    FinalMeterPackedSerialNo,
    ClosingWIPBalance,
    CumulativeFinalPacked,
    CumulativeLotReceived,
    RemarksPendingActivity
)
VALUES
(
    @FormatNo,
    @RevNo,
    @RevDate,
    @Model,
    @OrderQty,
    @LotRec,
    @Packed,
    @SerialNo,
    @Wip,
    @CumPacked,
    @CumLot,
    @Remarks
)";

                    int savedCount = 0;

                    foreach (DataGridViewRow row in TargetGrid.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string modelValue = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");

                        if (string.IsNullOrWhiteSpace(modelValue)) continue;

                        using (SqlCommand insCmd = new SqlCommand(insertQuery, dbConnection))
                        {
                            insCmd.Parameters.AddWithValue("@FormatNo", FormatNo);
                            insCmd.Parameters.AddWithValue("@RevNo", RevNo);
                            insCmd.Parameters.AddWithValue("@RevDate", RevDate);
                            insCmd.Parameters.AddWithValue("@Model", modelValue);
                            insCmd.Parameters.AddWithValue("@OrderQty", SafeGetCellValue(row, "CustomerOrderQty", "Customer Order Qty."));
                            insCmd.Parameters.AddWithValue("@LotRec", SafeGetCellValue(row, "LotReceivedForProduction", "Lot received for Production"));
                            insCmd.Parameters.AddWithValue("@Packed", SafeGetCellValue(row, "FinalMeterPackedToday", "Final Meter Packed Today"));
                            insCmd.Parameters.AddWithValue("@SerialNo", GetCellStringValue(row, "FinalMeterPackedSerialNo", "Final Meter Packed Serial No."));
                            insCmd.Parameters.AddWithValue("@Wip", SafeGetCellValue(row, "ClosingWIPBalance", "Closing WIP balance"));
                            insCmd.Parameters.AddWithValue("@CumPacked", SafeGetCellValue(row, "CumulativeFinalPacked", "Cumulative Final Packed"));
                            insCmd.Parameters.AddWithValue("@CumLot", SafeGetCellValue(row, "CumulativeLotReceived", "Cumulative Lot received"));
                            insCmd.Parameters.AddWithValue("@Remarks", GetCellStringValue(row, "RemarksPendingActivity", "Remarks / Pending Activity"));

                            insCmd.ExecuteNonQuery();
                            savedCount++;
                        }
                    }

                    MessageBox.Show(
                        savedCount + " records successfully committed and synced inside the database schema canvas!",
                        "Data Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database write operation failure: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EnsureDailyProductionTableExists()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string createSql = @"
IF OBJECT_ID(N'dbo.DailyProductionReport', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DailyProductionReport
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FormatNo NVARCHAR(50) NULL,
        RevNo NVARCHAR(20) NULL,
        RevDate DATE NULL,
        CustomerMeterModel NVARCHAR(200) NULL,
        CustomerOrderQty INT NULL DEFAULT(0),
        LotReceivedForProduction INT NULL DEFAULT(0),
        FinalMeterPackedToday INT NULL DEFAULT(0),
        FinalMeterPackedSerialNo NVARCHAR(500) NULL,
        ClosingWIPBalance INT NULL DEFAULT(0),
        CumulativeFinalPacked INT NULL DEFAULT(0),
        CumulativeLotReceived INT NULL DEFAULT(0),
        RemarksPendingActivity NVARCHAR(1000) NULL
    );
END;

IF COL_LENGTH('dbo.DailyProductionReport', 'FormatNo') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD FormatNo NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.DailyProductionReport', 'RevNo') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD RevNo NVARCHAR(20) NULL;

IF COL_LENGTH('dbo.DailyProductionReport', 'RevDate') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD RevDate DATE NULL;

IF COL_LENGTH('dbo.DailyProductionReport', 'CustomerMeterModel') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD CustomerMeterModel NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.DailyProductionReport', 'CustomerOrderQty') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD CustomerOrderQty INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'LotReceivedForProduction') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD LotReceivedForProduction INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'FinalMeterPackedToday') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD FinalMeterPackedToday INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'FinalMeterPackedSerialNo') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD FinalMeterPackedSerialNo NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.DailyProductionReport', 'ClosingWIPBalance') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD ClosingWIPBalance INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'CumulativeFinalPacked') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD CumulativeFinalPacked INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'CumulativeLotReceived') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD CumulativeLotReceived INT NULL DEFAULT(0);

IF COL_LENGTH('dbo.DailyProductionReport', 'RemarksPendingActivity') IS NULL
    ALTER TABLE dbo.DailyProductionReport ADD RemarksPendingActivity NVARCHAR(1000) NULL;";

                using (SqlCommand cmd = new SqlCommand(createSql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private int SafeGetCellValue(DataGridViewRow row, string columnName, string headerText)
        {
            int colIndex = GetColumnIndexByNameOrHeader(row.DataGridView, columnName, headerText);

            if (colIndex == -1) return 0;

            object value = row.Cells[colIndex].Value;

            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return 0;

            int result;
            return int.TryParse(value.ToString(), out result) ? result : 0;
        }

        private string GetCellStringValue(DataGridViewRow row, string columnName, string headerText)
        {
            int colIndex = GetColumnIndexByNameOrHeader(row.DataGridView, columnName, headerText);

            if (colIndex == -1) return "";

            return row.Cells[colIndex].Value == null ? "" : row.Cells[colIndex].Value.ToString();
        }

        private int GetColumnIndexByNameOrHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid == null) return -1;

            if (grid.Columns.Contains(columnName))
                return grid.Columns[columnName].Index;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (string.Equals(col.HeaderText, headerText, StringComparison.OrdinalIgnoreCase))
                    return col.Index;
            }

            return -1;
        }

        public void btnDownload_Click(object sender, EventArgs e)
        {
            if (TargetGrid == null) return;

            if (!HasRealRows())
            {
                MessageBox.Show(
                    "No active rows found to construct an export statement.",
                    "Export Blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|PDF Document (*.pdf)|*.pdf|Word Document (*.doc)|*.doc|CSV UTF-8 (*.csv)|*.csv";
                saveFileDialog.FileName = "Daily_Production_Report_" + DateTime.Now.ToString("yyyyMMdd");
                saveFileDialog.Title = "Save Production Report Matrix";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                    switch (extension)
                    {
                        case ".xlsx":
                            ExportToExcel(saveFileDialog.FileName);
                            break;

                        case ".pdf":
                            ExportToPdf(saveFileDialog.FileName, true);
                            break;

                        case ".doc":
                            ExportToWordDoc(saveFileDialog.FileName);
                            break;

                        case ".csv":
                            ExportToCsvFile(saveFileDialog.FileName);
                            break;
                    }
                }
            }
        }

        public void btnFinalSave_Click(object sender, EventArgs e)
        {
            if (TargetGrid == null) return;
            TargetGrid.EndEdit();

            if (!HasRealRows())
            {
                MessageBox.Show(
                    "No data available for final save.",
                    "Final Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FinalDailyProductionFiles");

                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string defaultFileName =
                    "Daily_Production_Report_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string customFileName = ShowFileNamePrompt(
                    "Rename Final Daily Production File",
                    "Enter file name before final save:",
                    defaultFileName);

                if (string.IsNullOrWhiteSpace(customFileName))
                    return;

                customFileName = SanitizeFileName(customFileName);

                if (!customFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    customFileName += ".pdf";

                string outputPath = Path.Combine(outputDirectory, customFileName);

                if (File.Exists(outputPath))
                {
                    MessageBox.Show(
                        "A file with this name already exists. Please choose a different name.",
                        "Duplicate File Name",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                ExportToPdf(outputPath, false);

                RegisterFinalFile(
                    Path.GetFileName(outputPath),
                    "Daily Production",
                    "Daily Production Report",
                    outputPath,
                    "Daily Production final save");

                MessageBox.Show(
                    "Daily Production Report final saved successfully:\n\n" + Path.GetFileName(outputPath),
                    "Final Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Final save failed: " + ex.Message,
                    "Final Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel(string filePath)
        {
            if (TargetGrid == null) return;

            try
            {
                int totalCols = GetExportColumnCount();

                ExcelPackage.License.SetNonCommercialPersonal("LAN Engineering");

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Daily Statement");
                    ws.View.ShowGridLines = true;

                    ws.Cells["C1:I1"].Merge = true;
                    ws.Cells["C1"].Value = "LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.";
                    ws.Cells["C1"].Style.Font.Name = "Arial Black";
                    ws.Cells["C1"].Style.Font.Size = 14;
                    ws.Cells["C1"].Style.Font.Bold = true;

                    ws.Cells["C2:I2"].Merge = true;
                    ws.Cells["C2"].Value = "DAILY PRODUCTION & STORE INTIMATION REPORT";
                    ws.Cells["C2"].Style.Font.Name = "Arial Black";
                    ws.Cells["C2"].Style.Font.Size = 11;
                    ws.Cells["C2"].Style.Font.Bold = true;

                    if (File.Exists(AbsoluteLogoPath))
                    {
                        FileInfo logoInfo = new FileInfo(AbsoluteLogoPath);
                        var excelImage = ws.Drawings.AddPicture("CompanyLogo", logoInfo);
                        excelImage.SetPosition(0, 5, 0, 5);
                        excelImage.SetSize(110, 48);
                    }

                    ws.Cells["C3:E3"].Merge = true;
                    ws.Cells["C3"].Value = "P-45, Sector-63, NOIDA (U.P.)";

                    ws.Cells[3, totalCols].Value = "DATE: " + DateTime.Now.ToString("dd/MM/yyyy");
                    ws.Cells[4, totalCols].Value = "Format No: " + FormatNo + "   |   Rev No: " + RevNo + "   |   Rev Date: " + RevDate.ToString("dd.MM.yyyy");

                    for (int i = 0; i < totalCols; i++)
                    {
                        var cell = ws.Cells[5, i + 1];
                        cell.Value = TargetGrid.Columns[i].HeaderText;
                        cell.Style.Font.Bold = true;
                        cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(242, 242, 242));
                    }

                    int activeCursor = 6;

                    foreach (DataGridViewRow row in TargetGrid.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string valCheck = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");
                        if (string.IsNullOrWhiteSpace(valCheck)) continue;

                        for (int colIndex = 0; colIndex < totalCols; colIndex++)
                        {
                            var cell = ws.Cells[activeCursor, colIndex + 1];
                            cell.Value = row.Cells[colIndex].Value;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        activeCursor++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    package.SaveAs(new FileInfo(filePath));

                    MessageBox.Show(
                        "Excel statement compiled and downloaded successfully!",
                        "Export Done",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel Error: " + ex.Message);
            }
        }

        private void ExportToPdf(string filePath)
        {
            ExportToPdf(filePath, true);
        }

        private void ExportToPdf(string filePath, bool showSuccessMessage)
        {
            if (TargetGrid == null) return;

            try
            {
                int totalCols = GetExportColumnCount();

                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 20, 20, 20, 20))
                {
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    PdfPTable topLayoutHeader = new PdfPTable(2);
                    topLayoutHeader.WidthPercentage = 100;
                    topLayoutHeader.SetWidths(new float[] { 15f, 85f });

                    PdfPCell logoCell = new PdfPCell();
                    logoCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    if (File.Exists(AbsoluteLogoPath))
                    {
                        iTextSharp.text.Image pdfLogo = iTextSharp.text.Image.GetInstance(AbsoluteLogoPath);
                        pdfLogo.ScaleAbsolute(110f, 48f);
                        logoCell.AddElement(pdfLogo);
                    }
                    else
                    {
                        logoCell.AddElement(new Paragraph(" "));
                    }

                    topLayoutHeader.AddCell(logoCell);

                    PdfPCell titleTextCell = new PdfPCell();
                    titleTextCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    titleTextCell.PaddingLeft = 10f;
                    titleTextCell.AddElement(new Paragraph("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.", FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD)));
                    titleTextCell.AddElement(new Paragraph("DAILY PRODUCTION & STORE INTIMATION REPORT", FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.BOLD)));

                    topLayoutHeader.AddCell(titleTextCell);
                    doc.Add(topLayoutHeader);

                    Paragraph datePara = new Paragraph("DATE: " + DateTime.Now.ToString("dd/MM/yyyy"), FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD));
                    datePara.Alignment = Element.ALIGN_RIGHT;
                    doc.Add(datePara);

                    Paragraph revPara = new Paragraph("Format No: " + FormatNo + "  |  Rev No: " + RevNo + "  |  Rev Date: " + RevDate.ToString("dd.MM.yyyy"), FontFactory.GetFont("Arial", 9));
                    revPara.Alignment = Element.ALIGN_RIGHT;
                    revPara.SpacingAfter = 15f;
                    doc.Add(revPara);

                    PdfPTable pdfTableMatrix = new PdfPTable(totalCols);
                    pdfTableMatrix.WidthPercentage = 100;

                    for (int i = 0; i < totalCols; i++)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(TargetGrid.Columns[i].HeaderText, FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD)));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Padding = 5f;
                        pdfTableMatrix.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in TargetGrid.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string valCheck = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");
                        if (string.IsNullOrWhiteSpace(valCheck)) continue;

                        for (int i = 0; i < totalCols; i++)
                        {
                            string cellText = row.Cells[i].Value == null ? "" : row.Cells[i].Value.ToString();
                            pdfTableMatrix.AddCell(new PdfPCell(new Phrase(cellText, FontFactory.GetFont("Arial", 8))));
                        }
                    }

                    doc.Add(pdfTableMatrix);
                    doc.Close();
                }

                if (showSuccessMessage)
                {
                    MessageBox.Show(
                        "PDF generated successfully!",
                        "Export Done",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Validate Error: " + ex.Message);
            }
        }

        private void ExportToWordDoc(string filePath)
        {
            if (TargetGrid == null) return;

            try
            {
                int totalCols = GetExportColumnCount();
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.");
                sb.AppendLine("DATE: " + DateTime.Now.ToString("dd/MM/yyyy"));
                sb.AppendLine("DAILY PRODUCTION & STORE INTIMATION REPORT");
                sb.AppendLine("Format No: " + FormatNo + " | Rev: " + RevNo + " | Rev Date: " + RevDate.ToString("dd/MM/yyyy"));
                sb.AppendLine();

                for (int i = 0; i < totalCols; i++)
                    sb.Append("[" + TargetGrid.Columns[i].HeaderText + "] \t");

                sb.AppendLine();

                foreach (DataGridViewRow row in TargetGrid.Rows)
                {
                    if (row.IsNewRow) continue;

                    string valCheck = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");
                    if (string.IsNullOrWhiteSpace(valCheck)) continue;

                    for (int i = 0; i < totalCols; i++)
                        sb.Append((row.Cells[i].Value == null ? "" : row.Cells[i].Value.ToString()) + "\t\t");

                    sb.AppendLine();
                }

                File.WriteAllText(filePath, sb.ToString());

                MessageBox.Show(
                    "Word Document generated successfully!",
                    "Export Done",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Word Write Error: " + ex.Message);
            }
        }

        private void ExportToCsvFile(string filePath)
        {
            if (TargetGrid == null) return;

            try
            {
                int totalCols = GetExportColumnCount();
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("\"LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.\"");
                sb.AppendLine("\"DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "\"");
                sb.AppendLine("\"DAILY PRODUCTION REPORT\",\"Format No: " + FormatNo + "\",\"Rev No: " + RevNo + "\",\"Rev Date: " + RevDate.ToString("dd/MM/yyyy") + "\"");
                sb.AppendLine();

                string[] headerRow = new string[totalCols];

                for (int i = 0; i < totalCols; i++)
                    headerRow[i] = "\"" + TargetGrid.Columns[i].HeaderText + "\"";

                sb.AppendLine(string.Join(",", headerRow));

                foreach (DataGridViewRow row in TargetGrid.Rows)
                {
                    if (row.IsNewRow) continue;

                    string valCheck = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");
                    if (string.IsNullOrWhiteSpace(valCheck)) continue;

                    string[] cells = new string[totalCols];

                    for (int i = 0; i < totalCols; i++)
                    {
                        string cellValue = row.Cells[i].Value == null ? "" : row.Cells[i].Value.ToString();
                        cells[i] = "\"" + cellValue.Replace("\"", "\"\"") + "\"";
                    }

                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show(
                    "CSV file generated successfully!",
                    "Export Done",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CSV Export Error: " + ex.Message);
            }
        }

        // --- SECURE EMAIL NOTIFICATIONS DISPATCH WITH DYNAMIC RECEIVERS ---
        public void button3_Click(object sender, EventArgs e)
        {
            if (TargetGrid == null) return;
            TargetGrid.EndEdit();

            int realCount = 0;

            foreach (DataGridViewRow r in TargetGrid.Rows)
            {
                if (r.IsNewRow) continue;

                string valCheck = GetCellStringValue(r, "CustomerMeterModel", "Customer / Meter Model");

                if (!string.IsNullOrWhiteSpace(valCheck))
                    realCount++;
            }

            if (realCount == 0)
            {
                MessageBox.Show(
                    "No data available to mail. Please add rows first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnsureEmailSettingsTableExists();

                string appPassword = GmailAppPassword;

                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(
                        SecureAppConfig.MissingSmtpMessage,
                        "SMTP Settings Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (SmtpClient smtpClient = new SmtpClient(SecureAppConfig.SmtpHost))
                {
                    smtpClient.Port = SecureAppConfig.SmtpPort;
                    smtpClient.EnableSsl = SecureAppConfig.SmtpEnableSsl;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.Timeout = 60000;
                    smtpClient.Credentials = new NetworkCredential(SmtpEmail, appPassword);

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SmtpEmail, "LAN Engineering & Technologies");
                        mail.Subject = "LAN Production Report - " + DateTime.Now.ToString("dd-MMM-yyyy");
                        mail.IsBodyHtml = true;
                        mail.BodyEncoding = Encoding.UTF8;
                        mail.SubjectEncoding = Encoding.UTF8;
                        mail.Body = GenerateHtmlContentFromGrid();

                        int activeReceiversCount = 0;

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = @"
SELECT ReceiverEmail
FROM dbo.EmailSettings
WHERE ReceiverEmail IS NOT NULL
  AND LTRIM(RTRIM(ReceiverEmail)) <> ''
  AND IsActive = 1";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                conn.Open();

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string dynamicEmail = Convert.ToString(reader["ReceiverEmail"]).Trim();

                                        if (!string.IsNullOrWhiteSpace(dynamicEmail))
                                        {
                                            try
                                            {
                                                mail.To.Add(new MailAddress(dynamicEmail));
                                                activeReceiversCount++;
                                            }
                                            catch
                                            {
                                                // Invalid receiver email skipped safely.
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (activeReceiversCount == 0)
                        {
                            MessageBox.Show(
                                "The receiver directory table in your database is empty.\nGo to the Email Admin Panel to configure receivers first.",
                                "Mailing Halted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        smtpClient.Send(mail);

                        MessageBox.Show(
                            "Production report successfully dispatched to all " +
                            activeReceiversCount +
                            " active target(s)!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (SmtpException smtpEx)
            {
                MessageBox.Show(
                    "Failed to send mail.\n\n" +
                    "SMTP Error: " + smtpEx.Message + "\n\n" +
                    "Fix:\n" +
                    "1. Create a NEW Gmail App Password.\n" +
                    "2. Set LAN_SMTP_EMAIL and LAN_SMTP_PASSWORD as Windows environment variables.\n" +
                    "3. If this is Google Workspace, admin must allow App Passwords / SMTP.",
                    "Mail Failure",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to send mail: " + ex.Message,
                    "Mail Failure",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EnsureEmailSettingsTableExists()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
IF OBJECT_ID(N'dbo.EmailSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmailSettings
    (
        EmailSettingId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ReceiverEmail NVARCHAR(255) NOT NULL,
        IsActive BIT NOT NULL DEFAULT(1),
        CreatedAt DATETIME2 NOT NULL DEFAULT(SYSDATETIME())
    );
END;

IF COL_LENGTH('dbo.EmailSettings', 'IsActive') IS NULL
BEGIN
    ALTER TABLE dbo.EmailSettings
    ADD IsActive BIT NOT NULL DEFAULT(1) WITH VALUES;
END;

IF COL_LENGTH('dbo.EmailSettings', 'CreatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.EmailSettings
    ADD CreatedAt DATETIME2 NOT NULL DEFAULT(SYSDATETIME()) WITH VALUES;
END;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private string GenerateHtmlContentFromGrid()
        {
            int totalCols = GetExportColumnCount();
            StringBuilder html = new StringBuilder();

            html.Append("<div style='font-family:Arial, sans-serif; max-width:950px; padding:10px; border:1px solid #ccc;'>");
            html.Append("<h2 style='color:#1a365d; margin:0;'>LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.</h2>");
            html.Append("<h3 style='margin:5px 0;'>DAILY PRODUCTION & STORE INTIMATION REPORT</h3>");
            html.Append("<p style='font-size:14px; font-weight:bold;'>DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "</p>");
            html.Append("<p style='font-size:11px; color:#555;'>Format No: " + FormatNo + " | Rev No: " + RevNo + " | Rev Date: " + RevDate.ToString("dd/MM/yyyy") + "</p>");
            html.Append("<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse; width:100%; font-size:12px; margin-top:15px;'>");

            html.Append("<tr style='background-color:#edf2f7; font-weight:bold;'>");

            for (int i = 0; i < totalCols; i++)
                html.AppendFormat("<th>{0}</th>", HtmlEncode(TargetGrid.Columns[i].HeaderText));

            html.Append("</tr>");

            foreach (DataGridViewRow row in TargetGrid.Rows)
            {
                if (row.IsNewRow) continue;

                string valCheck = GetCellStringValue(row, "CustomerMeterModel", "Customer / Meter Model");

                if (string.IsNullOrWhiteSpace(valCheck)) continue;

                html.Append("<tr>");

                for (int i = 0; i < totalCols; i++)
                {
                    string cellValue = row.Cells[i].Value == null ? "" : row.Cells[i].Value.ToString();
                    html.AppendFormat("<td>{0}</td>", HtmlEncode(cellValue));
                }

                html.Append("</tr>");
            }

            html.Append("</table>");
            html.Append("<br/>");
            html.Append("<p>Regards,<br/>LAN Engineering & Technologies</p>");
            html.Append("</div>");

            return html.ToString();
        }

        private int GetExportColumnCount()
        {
            if (TargetGrid == null) return 0;

            int totalCols = TargetGrid.Columns.Count;

            if (TargetGrid.Columns.Contains("Action"))
                totalCols--;

            return totalCols;
        }

        private bool HasRealRows()
        {
            if (TargetGrid == null) return false;

            foreach (DataGridViewRow r in TargetGrid.Rows)
            {
                if (r.IsNewRow) continue;

                string valCheck = GetCellStringValue(r, "CustomerMeterModel", "Customer / Meter Model");

                if (!string.IsNullOrWhiteSpace(valCheck))
                    return true;
            }

            return false;
        }

        private string ShowFileNamePrompt(string title, string message, string defaultValue)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 520;
                prompt.Height = 190;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label textLabel = new Label() { Left = 20, Top = 20, Width = 460, Text = message };
                TextBox inputBox = new TextBox() { Left = 20, Top = 55, Width = 460, Text = defaultValue };
                Button confirmation = new Button() { Text = "OK", Left = 300, Width = 80, Top = 95, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "Cancel", Left = 400, Width = 80, Top = 95, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(cancel);

                prompt.AcceptButton = confirmation;
                prompt.CancelButton = cancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                    return inputBox.Text;

                return string.Empty;
            }
        }

        private string SanitizeFileName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "DailyProductionReport";

            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');

            return value.Trim();
        }

        private void RegisterFinalFile(string fileName, string projectName, string documentType, string filePath, string remarks)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string createSql = @"
IF OBJECT_ID('dbo.FinalFiles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FinalFiles
    (
        FinalFileId INT IDENTITY(1,1) PRIMARY KEY,
        FileName NVARCHAR(255) NOT NULL,
        ProjectName NVARCHAR(200) NULL,
        DocumentType NVARCHAR(100) NULL,
        FilePath NVARCHAR(MAX) NOT NULL,
        Remarks NVARCHAR(500) NULL,
        SavedAt DATETIME2 NOT NULL DEFAULT(SYSDATETIME())
    )
END;

IF COL_LENGTH('dbo.FinalFiles', 'SavedAt') IS NULL
BEGIN
    ALTER TABLE dbo.FinalFiles
    ADD SavedAt DATETIME2 NOT NULL DEFAULT(SYSDATETIME()) WITH VALUES;
END;";

                using (SqlCommand cmd = new SqlCommand(createSql, con))
                    cmd.ExecuteNonQuery();

                string insertSql = @"
INSERT INTO dbo.FinalFiles
(
    FileName,
    ProjectName,
    DocumentType,
    FilePath,
    Remarks
)
VALUES
(
    @FileName,
    @ProjectName,
    @DocumentType,
    @FilePath,
    @Remarks
)";

                using (SqlCommand cmd = new SqlCommand(insertSql, con))
                {
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                    cmd.Parameters.AddWithValue("@DocumentType", documentType);
                    cmd.Parameters.AddWithValue("@FilePath", filePath);
                    cmd.Parameters.AddWithValue("@Remarks", remarks);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string HtmlEncode(string value)
        {
            if (value == null) return "";

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }
    }
}