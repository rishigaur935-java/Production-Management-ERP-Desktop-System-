using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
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
    public partial class Monthlyproductionreport : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Integrated Security=True;";

        private const string AbsoluteLogoPath = @"D:\lan noida\lanloginpage\lanloginpage\bin\Debug\Assets\lanlogobgre.jpg.png";

        // SMTP sender credentials are loaded from environment variables/appSettings.
        private static string SmtpEmail { get { return SecureAppConfig.SmtpEmail; } }
        private static string GmailAppPassword { get { return SecureAppConfig.SmtpPassword; } }

        private Panel panelSummaryFooter;
        private Label lblSummaryTotalLabel;
        private Label lblSummaryTotalValue;

        public Monthlyproductionreport()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            InitializeSeparatedSummaryWidgets();

            try
            {
                EnsureMonthlyProductionPlanTableExists();
                EnsureEmailSettingsTableExists();
            }
            catch
            {
                // Errors will show during Save/Mail if required.
            }
        }

        private void Monthlyproductionreport_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(AbsoluteLogoPath) && this.pictureBoxLogo != null)
                    this.pictureBoxLogo.Image = System.Drawing.Image.FromFile(AbsoluteLogoPath);
            }
            catch { }

            LoadProductionPlanData();
        }

        private void InitializeSeparatedSummaryWidgets()
        {
            if (dataGridView1 == null) return;

            panelSummaryFooter = new Panel()
            {
                Size = new Size(330, 32),
                Location = new Point(dataGridView1.Left + 150, dataGridView1.Bottom + 2),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblSummaryTotalLabel = new Label()
            {
                Text = "GRAND TOTAL (MONTH PLAN):",
                Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(5, 7),
                AutoSize = true
            };

            lblSummaryTotalValue = new Label()
            {
                Text = "0",
                Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(210, 6),
                AutoSize = true
            };

            panelSummaryFooter.Controls.Add(lblSummaryTotalLabel);
            panelSummaryFooter.Controls.Add(lblSummaryTotalValue);
            this.Controls.Add(panelSummaryFooter);
            panelSummaryFooter.BringToFront();
        }

        private void EnsureGridColumnBindings()
        {
            if (dataGridView1 == null) return;

            dataGridView1.AutoGenerateColumns = false;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col is DataGridViewButtonColumn) continue;

                string header = NormalizeColumnText(col.HeaderText);
                string colName = NormalizeColumnText(col.Name);

                if (header.Contains("sn0") || header.Contains("sno") || colName.Contains("sn0") || colName.Contains("sno"))
                    col.DataPropertyName = "SN0.";
                else if (header.Contains("product") || colName.Contains("product"))
                    col.DataPropertyName = "Product_Name";
                else if (header.Contains("po") || header.Contains("refdoc") || colName.Contains("po") || colName.Contains("refdoc"))
                    col.DataPropertyName = "Ref Doc.PO.No";
                else if (header.Contains("month") || colName.Contains("month"))
                    col.DataPropertyName = "Month";
                else if (header.Contains("achievement") || colName.Contains("achievement"))
                    col.DataPropertyName = "Achievement";
                else if (header.Contains("remarks") || colName.Contains("remarks"))
                    col.DataPropertyName = "Remarks";
            }

            if (!dataGridView1.Columns.Contains("HiddenIdentity"))
            {
                DataGridViewTextBoxColumn hiddenCol = new DataGridViewTextBoxColumn();
                hiddenCol.Name = "HiddenIdentity";
                hiddenCol.HeaderText = "HiddenIdentity";
                hiddenCol.DataPropertyName = "HiddenIdentity";
                hiddenCol.Visible = false;
                dataGridView1.Columns.Add(hiddenCol);
            }
            else
            {
                dataGridView1.Columns["HiddenIdentity"].DataPropertyName = "HiddenIdentity";
                dataGridView1.Columns["HiddenIdentity"].Visible = false;
            }
        }

        private string NormalizeColumnText(string value)
        {
            if (value == null) return "";

            return value
                .Replace(" ", "")
                .Replace(".", "")
                .Replace("_", "")
                .Replace("/", "")
                .ToLower();
        }

        private string GetValue(DataGridViewRow row, string dbColumnName)
        {
            if (row == null || row.DataGridView == null) return "";

            foreach (DataGridViewColumn col in row.DataGridView.Columns)
            {
                if (col is DataGridViewButtonColumn) continue;

                bool matchByProperty = string.Equals(col.DataPropertyName, dbColumnName, StringComparison.OrdinalIgnoreCase);
                bool matchByName = string.Equals(col.Name, dbColumnName, StringComparison.OrdinalIgnoreCase);
                bool matchByHeader = string.Equals(col.HeaderText, dbColumnName, StringComparison.OrdinalIgnoreCase);

                if (matchByProperty || matchByName || matchByHeader)
                {
                    object val = row.Cells[col.Index].Value;
                    return val == null || val == DBNull.Value ? "" : val.ToString();
                }
            }

            return "";
        }

        public void LoadProductionPlanData()
        {
            if (dataGridView1 == null) return;

            try
            {
                EnsureMonthlyProductionPlanTableExists();
                EnsureGridColumnBindings();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
SELECT 
    SNo AS HiddenIdentity,
    ProductName AS [Product_Name],
    RefDocPONo AS [Ref Doc.PO.No],
    PlanMonth AS [Month],
    Achievement,
    Remarks
FROM dbo.MonthlyProductionPlan
ORDER BY SNo ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable rawDataTable = new DataTable();

                        conn.Open();
                        adapter.Fill(rawDataTable);

                        DataTable processedTable = new DataTable();
                        processedTable.Columns.Add("SN0.", typeof(string));
                        processedTable.Columns.Add("Product_Name", typeof(string));
                        processedTable.Columns.Add("Ref Doc.PO.No", typeof(string));
                        processedTable.Columns.Add("Month", typeof(string));
                        processedTable.Columns.Add("Achievement", typeof(string));
                        processedTable.Columns.Add("Remarks", typeof(string));
                        processedTable.Columns.Add("HiddenIdentity", typeof(int));

                        int totalMonthPlanSum = 0;

                        for (int i = 0; i < rawDataTable.Rows.Count; i++)
                        {
                            DataRow rawRow = rawDataTable.Rows[i];

                            string achievementValue = rawRow["Achievement"] == DBNull.Value ? "" : rawRow["Achievement"].ToString();
                            string monthPlanValue = rawRow["Month"] == DBNull.Value ? "0" : rawRow["Month"].ToString();

                            int monthPlanResult;
                            if (int.TryParse(monthPlanValue, out monthPlanResult))
                                totalMonthPlanSum += monthPlanResult;

                            processedTable.Rows.Add(
                                (i + 1).ToString(),
                                rawRow["Product_Name"] == DBNull.Value ? "" : rawRow["Product_Name"].ToString(),
                                rawRow["Ref Doc.PO.No"] == DBNull.Value ? "" : rawRow["Ref Doc.PO.No"].ToString(),
                                monthPlanValue,
                                achievementValue,
                                rawRow["Remarks"] == DBNull.Value ? "" : rawRow["Remarks"].ToString(),
                                Convert.ToInt32(rawRow["HiddenIdentity"])
                            );
                        }

                        if (lblSummaryTotalValue != null)
                            lblSummaryTotalValue.Text = totalMonthPlanSum.ToString("N0");

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = processedTable;

                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            if (col.DataPropertyName == "SN0.")
                                col.ReadOnly = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1 == null) return;

            dataGridView1.EndEdit();
            dataGridView1.CurrentCell = null;

            if (!HasRealRows())
            {
                MessageBox.Show("There is no data to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnsureMonthlyProductionPlanTableExists();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand clearCmd = new SqlCommand("DELETE FROM dbo.MonthlyProductionPlan", conn, transaction))
                            {
                                clearCmd.ExecuteNonQuery();
                            }

                            string query = @"
INSERT INTO dbo.MonthlyProductionPlan
(
    ProductName,
    RefDocPONo,
    PlanMonth,
    Achievement,
    Remarks
)
VALUES
(
    @ProductName,
    @RefDocPONo,
    @PlanMonth,
    @Achievement,
    @Remarks
)";

                            int savedCount = 0;

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                string productName = GetValue(row, "Product_Name");

                                if (string.IsNullOrWhiteSpace(productName)) continue;

                                string poNumber = GetValue(row, "Ref Doc.PO.No");
                                string month = GetValue(row, "Month");
                                string achievement = GetValue(row, "Achievement");
                                string remarks = GetValue(row, "Remarks");

                                if (productName.Length > 500) productName = productName.Substring(0, 500);
                                if (poNumber.Length > 500) poNumber = poNumber.Substring(0, 500);
                                if (month.Length > 500) month = month.Substring(0, 500);
                                if (achievement.Length > 500) achievement = achievement.Substring(0, 500);
                                if (remarks.Length > 1000) remarks = remarks.Substring(0, 1000);

                                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ProductName", productName);
                                    cmd.Parameters.AddWithValue("@RefDocPONo", poNumber);
                                    cmd.Parameters.AddWithValue("@PlanMonth", month);
                                    cmd.Parameters.AddWithValue("@Achievement", achievement);
                                    cmd.Parameters.AddWithValue("@Remarks", remarks);
                                    cmd.ExecuteNonQuery();
                                }

                                savedCount++;
                            }

                            transaction.Commit();

                            MessageBox.Show(
                                savedCount + " records successfully updated and saved directly to the database!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            LoadProductionPlanData();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "An error occurred while saving records: " + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception connEx)
            {
                MessageBox.Show(
                    "Database connection open pipeline failure: " + connEx.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnFinalSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1 == null) return;

            dataGridView1.EndEdit();
            dataGridView1.CurrentCell = null;

            if (!HasRealRows())
            {
                MessageBox.Show("No data available for final save.", "Final Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FinalMonthlyProductionFiles");

                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string defaultFileName =
                    "Monthly_Production_Plan_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string customFileName = ShowFileNamePrompt(
                    "Rename Final Monthly Production File",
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
                    "Monthly Production",
                    "Monthly Production Plan",
                    outputPath,
                    "Monthly Production final save");

                MessageBox.Show(
                    "Monthly Production Plan final saved successfully:\n\n" + Path.GetFileName(outputPath),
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

        private bool HasRealRows()
        {
            if (dataGridView1 == null) return false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string product = GetValue(row, "Product_Name");

                if (!string.IsNullOrWhiteSpace(product))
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

                Label textLabel = new Label()
                {
                    Left = 20,
                    Top = 20,
                    Width = 460,
                    Text = message
                };

                TextBox inputBox = new TextBox()
                {
                    Left = 20,
                    Top = 55,
                    Width = 460,
                    Text = defaultValue
                };

                Button confirmation = new Button()
                {
                    Text = "OK",
                    Left = 300,
                    Width = 80,
                    Top = 95,
                    DialogResult = DialogResult.OK
                };

                Button cancel = new Button()
                {
                    Text = "Cancel",
                    Left = 400,
                    Width = 80,
                    Top = 95,
                    DialogResult = DialogResult.Cancel
                };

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
                return "MonthlyProductionPlan";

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
    );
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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1 == null) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (!(dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn))
                return;

            DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

            if (selectedRow.IsNewRow) return;

            object hiddenIdValue = null;

            if (dataGridView1.Columns.Contains("HiddenIdentity"))
                hiddenIdValue = selectedRow.Cells["HiddenIdentity"].Value;

            string poNum = GetValue(selectedRow, "Ref Doc.PO.No");

            if (hiddenIdValue == null || hiddenIdValue == DBNull.Value || string.IsNullOrWhiteSpace(hiddenIdValue.ToString()))
            {
                DialogResult removeResult = MessageBox.Show(
                    "This row is not saved in database yet. Remove it from grid?",
                    "Confirm Remove",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (removeResult == DialogResult.Yes)
                    dataGridView1.Rows.RemoveAt(e.RowIndex);

                return;
            }

            int actualDbIdKey;
            if (!int.TryParse(hiddenIdValue.ToString(), out actualDbIdKey))
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete PO: " + poNum + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM dbo.MonthlyProductionPlan WHERE SNo = @SNo";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@SNo", actualDbIdKey);
                        cmd.ExecuteNonQuery();
                    }

                    string countQuery = "SELECT COUNT(*) FROM dbo.MonthlyProductionPlan";

                    using (SqlCommand cmdCount = new SqlCommand(countQuery, conn))
                    {
                        int count = Convert.ToInt32(cmdCount.ExecuteScalar());

                        if (count == 0)
                        {
                            string resetQuery = "DBCC CHECKIDENT ('dbo.MonthlyProductionPlan', RESEED, 0)";

                            using (SqlCommand cmdReset = new SqlCommand(resetQuery, conn))
                                cmdReset.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductionPlanData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error deleting record: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!HasRealRows())
            {
                MessageBox.Show("There is no data available to download.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|PDF Document (*.pdf)|*.pdf|Word Document (*.doc)|*.doc|CSV UTF-8 (*.csv)|*.csv";
                sfd.FileName = "Monthly_Production_Plan_" + DateTime.Now.ToString("yyyyMMdd");
                sfd.Title = "Export Production Report";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string extension = Path.GetExtension(sfd.FileName).ToLower();

                    switch (extension)
                    {
                        case ".xlsx":
                            ExportToExcel(sfd.FileName);
                            break;

                        case ".pdf":
                            ExportToPdf(sfd.FileName, true);
                            break;

                        case ".doc":
                            ExportToWordDoc(sfd.FileName);
                            break;

                        case ".csv":
                            ExportToCsvFile(sfd.FileName);
                            break;
                    }
                }
            }
        }

        private List<DataGridViewColumn> GetExportColumns()
        {
            if (dataGridView1 == null)
                return new List<DataGridViewColumn>();

            return dataGridView1.Columns.Cast<DataGridViewColumn>()
                .Where(c =>
                    !(c is DataGridViewButtonColumn) &&
                    c.Visible &&
                    !string.Equals(c.Name, "HiddenIdentity", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.DisplayIndex)
                .ToList();
        }

        private void ExportToExcel(string filePath)
        {
            try
            {
                var textColumns = GetExportColumns();
                int totalCols = textColumns.Count;

                if (totalCols == 0)
                {
                    MessageBox.Show("No columns found for export.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ExcelPackage.License.SetNonCommercialPersonal("LAN Engineering");

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Monthly Planning Statement");

                    ws.Cells["C1:I1"].Merge = true;
                    ws.Cells["C1"].Value = "LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.";
                    ws.Cells["C1"].Style.Font.Bold = true;

                    ws.Cells["C2:I2"].Merge = true;
                    ws.Cells["C2"].Value = "MONTHLY PRODUCTION PLANNING REPORT";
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

                    for (int i = 0; i < totalCols; i++)
                    {
                        var cell = ws.Cells[4, i + 1];
                        cell.Value = textColumns[i].HeaderText;
                        cell.Style.Font.Bold = true;
                        cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    int activeCursor = 5;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string product = GetValue(row, "Product_Name");
                        if (string.IsNullOrWhiteSpace(product)) continue;

                        for (int colIndex = 0; colIndex < totalCols; colIndex++)
                        {
                            var cell = ws.Cells[activeCursor, colIndex + 1];
                            cell.Value = row.Cells[textColumns[colIndex].Index].Value;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        activeCursor++;
                    }

                    ws.Cells[activeCursor, 2].Value = "TOTAL (MONTH PLAN):";

                    if (totalCols >= 4)
                        ws.Cells[activeCursor, 4].Value = lblSummaryTotalValue == null ? "0" : lblSummaryTotalValue.Text;

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    package.SaveAs(new FileInfo(filePath));

                    MessageBox.Show("Excel sheet statement exported cleanly!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel Export Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToPdf(string filePath)
        {
            ExportToPdf(filePath, true);
        }

        private void ExportToPdf(string filePath, bool showSuccessMessage)
        {
            try
            {
                var textColumns = GetExportColumns();
                int totalCols = textColumns.Count;

                if (totalCols == 0)
                {
                    MessageBox.Show("No columns found for PDF export.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 20, 20, 20, 20))
                {
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    if (File.Exists(AbsoluteLogoPath))
                    {
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(AbsoluteLogoPath);
                        logo.ScaleAbsolute(110f, 48f);
                        doc.Add(logo);
                    }

                    doc.Add(new Paragraph("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.", FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD)));
                    doc.Add(new Paragraph("MONTHLY PRODUCTION PLANNING REPORT", FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.BOLD)));
                    doc.Add(new Paragraph("DATE: " + DateTime.Now.ToString("dd/MM/yyyy"), FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD)));
                    doc.Add(new Paragraph(" "));

                    PdfPTable pdfTableMatrix = new PdfPTable(totalCols);
                    pdfTableMatrix.WidthPercentage = 100;

                    for (int i = 0; i < totalCols; i++)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(textColumns[i].HeaderText, FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD)));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Padding = 5f;
                        pdfTableMatrix.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string product = GetValue(row, "Product_Name");
                        if (string.IsNullOrWhiteSpace(product)) continue;

                        for (int i = 0; i < totalCols; i++)
                        {
                            string cellText = row.Cells[textColumns[i].Index].Value == null ? "" : row.Cells[textColumns[i].Index].Value.ToString();
                            pdfTableMatrix.AddCell(new PdfPCell(new Phrase(cellText, FontFactory.GetFont("Arial", 8))));
                        }
                    }

                    for (int i = 0; i < totalCols; i++)
                    {
                        string text = "";

                        if (i == 1)
                            text = "TOTAL (MONTH PLAN):";
                        else if (i == 3)
                            text = lblSummaryTotalValue == null ? "0" : lblSummaryTotalValue.Text;

                        PdfPCell totalCell = new PdfPCell(new Phrase(text, FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD)));
                        pdfTableMatrix.AddCell(totalCell);
                    }

                    doc.Add(pdfTableMatrix);
                    doc.Close();
                }

                if (showSuccessMessage)
                    MessageBox.Show("PDF document structure generated perfectly!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Export Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToWordDoc(string filePath)
        {
            try
            {
                var textColumns = GetExportColumns();
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.");
                sb.AppendLine("MONTHLY PRODUCTION PLANNING REPORT");
                sb.AppendLine("DATE: " + DateTime.Now.ToString("dd/MM/yyyy"));
                sb.AppendLine();

                foreach (DataGridViewColumn col in textColumns)
                    sb.Append("[" + col.HeaderText + "]\t");

                sb.AppendLine();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string product = GetValue(row, "Product_Name");
                    if (string.IsNullOrWhiteSpace(product)) continue;

                    foreach (DataGridViewColumn col in textColumns)
                        sb.Append((row.Cells[col.Index].Value == null ? "" : row.Cells[col.Index].Value.ToString()) + "\t");

                    sb.AppendLine();
                }

                sb.AppendLine();
                sb.AppendLine("TOTAL (MONTH PLAN): " + (lblSummaryTotalValue == null ? "0" : lblSummaryTotalValue.Text));

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("Word Document generated successfully!", "Export Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Word Export Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsvFile(string filePath)
        {
            try
            {
                var textColumns = GetExportColumns();
                StringBuilder sb = new StringBuilder();

                string[] headers = textColumns.Select(c => CsvEscape(c.HeaderText)).ToArray();
                sb.AppendLine(string.Join(",", headers));

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string product = GetValue(row, "Product_Name");
                    if (string.IsNullOrWhiteSpace(product)) continue;

                    string[] cells = textColumns
                        .Select(c => CsvEscape(row.Cells[c.Index].Value == null ? "" : row.Cells[c.Index].Value.ToString()))
                        .ToArray();

                    sb.AppendLine(string.Join(",", cells));
                }

                sb.AppendLine();
                sb.AppendLine(CsvEscape("TOTAL (MONTH PLAN)") + "," + CsvEscape(lblSummaryTotalValue == null ? "0" : lblSummaryTotalValue.Text));

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("CSV flat file spreadsheet compiled successfully!", "Export Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CSV Export Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string CsvEscape(string value)
        {
            if (value == null) value = "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // --- SECURE EMAIL NOTIFICATIONS DISPATCH WITH DYNAMIC RECEIVERS ---
        public void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1 == null) return;

            dataGridView1.EndEdit();
            dataGridView1.CurrentCell = null;

            if (!HasRealRows())
            {
                MessageBox.Show("No data available to mail. Please add rows first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        mail.Subject = "LAN Monthly Production Report - " + DateTime.Now.ToString("dd-MMM-yyyy");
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
                                                // Invalid email skipped.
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
                            "Monthly production report successfully dispatched to all " +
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

        private string GenerateHtmlContentFromGrid()
        {
            var textColumns = GetExportColumns();
            StringBuilder html = new StringBuilder();

            html.Append("<div style='font-family:Arial, sans-serif; max-width:1000px; padding:10px; border:1px solid #ccc;'>");
            html.Append("<h2 style='color:#1a365d; margin:0;'>LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.</h2>");
            html.Append("<h3 style='margin:5px 0;'>MONTHLY PRODUCTION PLANNING REPORT</h3>");
            html.Append("<p style='font-size:14px; font-weight:bold;'>DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "</p>");

            html.Append("<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse; width:100%; font-size:12px; margin-top:15px;'>");

            html.Append("<tr style='background-color:#edf2f7; font-weight:bold;'>");

            foreach (DataGridViewColumn col in textColumns)
                html.AppendFormat("<th>{0}</th>", HtmlEncode(col.HeaderText));

            html.Append("</tr>");

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string product = GetValue(row, "Product_Name");
                if (string.IsNullOrWhiteSpace(product)) continue;

                html.Append("<tr>");

                foreach (DataGridViewColumn col in textColumns)
                {
                    string cellValue = row.Cells[col.Index].Value == null ? "" : row.Cells[col.Index].Value.ToString();
                    html.AppendFormat("<td>{0}</td>", HtmlEncode(cellValue));
                }

                html.Append("</tr>");
            }

            html.Append("<tr style='font-weight:bold; background-color:#f7fafc;'>");

            for (int i = 0; i < textColumns.Count; i++)
            {
                if (i == 1)
                    html.Append("<td>TOTAL (MONTH PLAN):</td>");
                else if (i == 3)
                    html.Append("<td>" + HtmlEncode(lblSummaryTotalValue == null ? "0" : lblSummaryTotalValue.Text) + "</td>");
                else
                    html.Append("<td></td>");
            }

            html.Append("</tr>");
            html.Append("</table>");
            html.Append("<br/>");
            html.Append("<p>Regards,<br/>LAN Engineering & Technologies</p>");
            html.Append("</div>");

            return html.ToString();
        }

        private void EnsureMonthlyProductionPlanTableExists()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
IF OBJECT_ID(N'dbo.MonthlyProductionPlan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MonthlyProductionPlan
    (
        SNo INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ProductName NVARCHAR(500) NULL,
        RefDocPONo NVARCHAR(500) NULL,
        PlanMonth NVARCHAR(500) NULL,
        Achievement NVARCHAR(500) NULL,
        Remarks NVARCHAR(1000) NULL
    );
END;

IF COL_LENGTH('dbo.MonthlyProductionPlan', 'ProductName') IS NULL
    ALTER TABLE dbo.MonthlyProductionPlan ADD ProductName NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.MonthlyProductionPlan', 'RefDocPONo') IS NULL
    ALTER TABLE dbo.MonthlyProductionPlan ADD RefDocPONo NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.MonthlyProductionPlan', 'PlanMonth') IS NULL
    ALTER TABLE dbo.MonthlyProductionPlan ADD PlanMonth NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.MonthlyProductionPlan', 'Achievement') IS NULL
    ALTER TABLE dbo.MonthlyProductionPlan ADD Achievement NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.MonthlyProductionPlan', 'Remarks') IS NULL
    ALTER TABLE dbo.MonthlyProductionPlan ADD Remarks NVARCHAR(1000) NULL;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();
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
                    cmd.ExecuteNonQuery();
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

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btngoback_Click(object sender, EventArgs e)
        {
            Form admindash = Application.OpenForms["admindashboard"];

            if (admindash != null)
                admindash.Show();
            else
                new admindashboard().Show();

            this.Close();
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
    }
}