using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace lanloginpage
{
    public partial class monthlyproreport : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Integrated Security=True;";

        private const string AbsoluteLogoPath = @"D:\lan noida\lanloginpage\lanloginpage\bin\Debug\Assets\lanlogobgre.jpg.png";

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);

        private const int EM_SETCUEBANNER = 0x1501;

        private readonly string[] productionStages = new string[]
        {
            "Assembly",
            "Calibration",
            "1st packing (Welding)",
            "Verification",
            "2nd Packed (Sealing)",
            "Final Packed",
            "Dispatched",
            "Remarks/Shortage/Bottleneck"
        };

        public monthlyproreport()
        {
            InitializeComponent();
        }

        private void monthlyproreport_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(AbsoluteLogoPath) && this.pictureBoxLogo != null)
                {
                    this.pictureBoxLogo.Image = System.Drawing.Image.FromFile(AbsoluteLogoPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Logo load error: " + ex.Message);
            }

            SendMessage(txtShowProjectQuery.Handle, EM_SETCUEBANNER, new IntPtr(1), "Enter Project Name...");
            AddNewProjectControlBlock("New Project Matrix Block");
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            string defaultName = "Project Matrix Pool_" + (flowLayoutPanelContainer.Controls.Count + 1);
            AddNewProjectControlBlock(defaultName);
        }

        private void AddNewProjectControlBlock(string initialProjectName)
        {
            Panel projectPanel = new Panel()
            {
                Width = flowLayoutPanelContainer.Width - 30,
                Height = 380,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 20),
                Tag = initialProjectName
            };

            Label lblName = new Label()
            {
                Text = "Project Name:",
                Left = 15,
                Top = 15,
                Width = 100,
                Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold)
            };

            TextBox txtName = new TextBox()
            {
                Text = initialProjectName,
                Left = 120,
                Top = 12,
                Width = 250
            };

            Label lblDate = new Label()
            {
                Text = "Start Date (DD/MM/YYYY):",
                Left = 400,
                Top = 15,
                Width = 160,
                Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold)
            };

            TextBox txtDate = new TextBox()
            {
                Left = 570,
                Top = 12,
                Width = 120
            };

            Label lblMonthYearHeader = new Label()
            {
                Text = "PRODUCTION MONTH: NOT SPECIFIED",
                Left = 15,
                Top = 52,
                Width = 350,
                ForeColor = System.Drawing.Color.DarkBlue,
                Font = new System.Drawing.Font("Arial", 9.5f, System.Drawing.FontStyle.Bold)
            };

            this.BeginInvoke((MethodInvoker)delegate
            {
                SendMessage(txtDate.Handle, EM_SETCUEBANNER, new IntPtr(1), "01/01/2026");
            });

            DataGridView dgv = new DataGridView()
            {
                Left = 15,
                Top = 75,
                Width = projectPanel.Width - 30,
                Height = 225,
                BackgroundColor = System.Drawing.Color.White,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Name = "dgvProject",
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtDate.Validated += (s, ev) =>
            {
                AutoGenerateCalendarMonthHeaders(txtDate.Text, dgv, lblMonthYearHeader);
            };

            dgv.CellValueChanged += (s, ev) =>
            {
                if (ev.RowIndex >= 0 && ev.ColumnIndex >= 0)
                {
                    string colName = dgv.Columns[ev.ColumnIndex].Name;

                    if (colName != "Cumulative" && colName != "InProcess")
                    {
                        RecomputeGridMatrixSummaryBalances(dgv);
                    }
                }
            };

            Button btnSave = new Button()
            {
                Text = "Save",
                Left = 15,
                Top = 310,
                Width = 90,
                Height = 35
            };

            Button btnDownload = new Button()
            {
                Text = "Download",
                Left = 115,
                Top = 310,
                Width = 90,
                Height = 35
            };

            Button btnMail = new Button()
            {
                Text = "Mail",
                Left = 215,
                Top = 310,
                Width = 90,
                Height = 35
            };

            Button btnHide = new Button()
            {
                Text = "Hide Table",
                Left = 315,
                Top = 310,
                Width = 100,
                Height = 35
            };

            Button btnPanelFinalSave = new Button()
            {
                Text = "Final Save",
                Left = 425,
                Top = 310,
                Width = 115,
                Height = 35,
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnSave.Click += (s, ev) =>
            {
                SaveProjectMatrixData(txtName.Text, dgv, txtDate.Text);
            };

            btnDownload.Click += (s, ev) =>
            {
                ExportProjectMatrixToFile(txtName.Text, dgv);
            };

            btnMail.Click += (s, ev) =>
            {
                DispatchProjectMatrixMail(txtName.Text, dgv);
            };

            btnHide.Click += (s, ev) =>
            {
                projectPanel.Visible = false;

                MessageBox.Show(
                    "'" + txtName.Text + "' hidden from view.",
                    "Hidden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnPanelFinalSave.Click += (s, ev) =>
            {
                FinalSavePanels(
                    new List<Panel> { projectPanel },
                    txtName.Text,
                    "Monthly Production Report",
                    "Monthly Production Report final save");
            };

            InitializeDynamicGridStructure(dgv);

            projectPanel.Controls.Add(lblName);
            projectPanel.Controls.Add(txtName);
            projectPanel.Controls.Add(lblDate);
            projectPanel.Controls.Add(txtDate);
            projectPanel.Controls.Add(lblMonthYearHeader);
            projectPanel.Controls.Add(dgv);
            projectPanel.Controls.Add(btnSave);
            projectPanel.Controls.Add(btnDownload);
            projectPanel.Controls.Add(btnMail);
            projectPanel.Controls.Add(btnHide);
            projectPanel.Controls.Add(btnPanelFinalSave);

            flowLayoutPanelContainer.Controls.Add(projectPanel);
            LoadProjectMatrixData(initialProjectName, dgv, txtDate, lblMonthYearHeader);
        }

        private void InitializeDynamicGridStructure(DataGridView dgv)
        {
            dgv.Columns.Clear();

            dgv.Columns.Add("Stage", "Stages");
            dgv.Columns.Add("Planning", "Planning");
            dgv.Columns.Add("LastMonthOutput", "Last Month");

            for (int i = 1; i <= 31; i++)
            {
                string key = "Day_" + i.ToString("D2");
                dgv.Columns.Add(key, "Day " + i.ToString("D2"));
                dgv.Columns[key].Width = 85;
                dgv.Columns[key].Visible = true;
            }

            dgv.Columns.Add("Cumulative", "Cumulative");
            dgv.Columns.Add("InProcess", "In process after dispatch");
            dgv.Columns.Add("ReadyForDispatch", "Ready for Dispatched");

            dgv.Columns["Cumulative"].ReadOnly = true;
            dgv.Columns["InProcess"].ReadOnly = true;

            foreach (string stage in productionStages)
            {
                int r = dgv.Rows.Add();
                dgv.Rows[r].Cells["Stage"].Value = stage;
                dgv.Rows[r].Cells["Stage"].ReadOnly = true;
            }

            dgv.Columns["Stage"].Width = 160;
            dgv.Columns["Stage"].Frozen = true;
        }

        private void RecomputeGridMatrixSummaryBalances(DataGridView dgv)
        {
            if (dgv == null || dgv.Rows.Count == 0) return;

            dgv.SuspendLayout();

            int dispatchedRowIndex = -1;

            for (int r = 0; r < dgv.Rows.Count; r++)
            {
                string stageName = dgv.Rows[r].Cells["Stage"].Value?.ToString() ?? "";

                if (stageName.Equals("Dispatched", StringComparison.OrdinalIgnoreCase))
                {
                    dispatchedRowIndex = r;
                    break;
                }
            }

            int dispatchedCumulative = 0;

            if (dispatchedRowIndex != -1)
            {
                int lastMonthOut = SafeConvertInt(dgv.Rows[dispatchedRowIndex].Cells["LastMonthOutput"].Value);
                int totalDaysSum = 0;

                for (int c = 1; c <= 31; c++)
                {
                    string dayKey = "Day_" + c.ToString("D2");

                    if (dgv.Columns.Contains(dayKey) && dgv.Columns[dayKey].Visible)
                    {
                        totalDaysSum += SafeConvertInt(dgv.Rows[dispatchedRowIndex].Cells[dayKey].Value);
                    }
                }

                dispatchedCumulative = lastMonthOut + totalDaysSum;
                dgv.Rows[dispatchedRowIndex].Cells["Cumulative"].Value = dispatchedCumulative;
            }

            for (int r = 0; r < dgv.Rows.Count; r++)
            {
                string stageName = dgv.Rows[r].Cells["Stage"].Value?.ToString() ?? "";

                if (stageName.StartsWith("Remarks", StringComparison.OrdinalIgnoreCase))
                    continue;

                int lastMonthOut = SafeConvertInt(dgv.Rows[r].Cells["LastMonthOutput"].Value);
                int daysSum = 0;

                for (int c = 1; c <= 31; c++)
                {
                    string dayKey = "Day_" + c.ToString("D2");

                    if (dgv.Columns.Contains(dayKey) && dgv.Columns[dayKey].Visible)
                    {
                        daysSum += SafeConvertInt(dgv.Rows[r].Cells[dayKey].Value);
                    }
                }

                int currentCumulative = lastMonthOut + daysSum;
                dgv.Rows[r].Cells["Cumulative"].Value = currentCumulative;

                if (dgv.Columns.Contains("InProcess"))
                {
                    int inProcessBalance = currentCumulative - dispatchedCumulative;
                    dgv.Rows[r].Cells["InProcess"].Value = inProcessBalance < 0 ? 0 : inProcessBalance;
                }
            }

            dgv.ResumeLayout();
        }

        private void AutoGenerateCalendarMonthHeaders(string inputDate, DataGridView dgv, Label lblMonthYearHeader)
        {
            if (string.IsNullOrWhiteSpace(inputDate)) return;

            DateTime startDate;

            if (DateTime.TryParseExact(
                inputDate,
                new string[] { "dd/MM/yyyy", "yyyy-MM-dd" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out startDate))
            {
                int targetMonth = startDate.Month;
                int targetYear = startDate.Year;
                int totalDaysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);

                if (lblMonthYearHeader != null)
                {
                    lblMonthYearHeader.Text = "PRODUCTION MONTH: " + startDate.ToString("MMMM yyyy").ToUpper();
                }

                dgv.SuspendLayout();

                for (int day = 1; day <= 31; day++)
                {
                    string colKey = "Day_" + day.ToString("D2");

                    if (dgv.Columns.Contains(colKey))
                    {
                        if (day <= totalDaysInMonth)
                        {
                            DateTime loopDate = new DateTime(targetYear, targetMonth, day);
                            dgv.Columns[colKey].HeaderText = loopDate.ToString("dd-MM-yyyy");
                            dgv.Columns[colKey].Visible = true;
                        }
                        else
                        {
                            dgv.Columns[colKey].Visible = false;
                        }
                    }
                }

                dgv.ResumeLayout();
                RecomputeGridMatrixSummaryBalances(dgv);
            }
        }

        private void AdjustVisibilityForFilledDataOnly(DataGridView dgv)
        {
            if (dgv == null) return;

            int maxFilledDayIndex = 0;

            for (int i = 1; i <= 31; i++)
            {
                string colKey = "Day_" + i.ToString("D2");

                if (!dgv.Columns.Contains(colKey) || !dgv.Columns[colKey].Visible)
                    continue;

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    int cellValue = SafeConvertInt(dgv.Rows[r].Cells[colKey].Value);

                    if (cellValue > 0)
                    {
                        maxFilledDayIndex = i;
                        break;
                    }
                }
            }

            int targetAllowedDaysCount = maxFilledDayIndex + 1;

            for (int i = 1; i <= 31; i++)
            {
                string colKey = "Day_" + i.ToString("D2");

                if (dgv.Columns.Contains(colKey))
                {
                    if (i > targetAllowedDaysCount)
                        dgv.Columns[colKey].Visible = false;
                }
            }
        }

        private void btnShowTable_Click(object sender, EventArgs e)
        {
            string queryProject = txtShowProjectQuery.Text.Trim();

            if (string.IsNullOrWhiteSpace(queryProject))
                return;

            bool matchFound = false;

            foreach (Control ctrl in flowLayoutPanelContainer.Controls)
            {
                Panel projectPanel = ctrl as Panel;

                if (projectPanel != null)
                {
                    TextBox nameBox = projectPanel.Controls.OfType<TextBox>().FirstOrDefault();

                    if (nameBox != null && nameBox.Text.Equals(queryProject, StringComparison.OrdinalIgnoreCase))
                    {
                        projectPanel.Visible = true;
                        matchFound = true;
                        flowLayoutPanelContainer.ScrollControlIntoView(projectPanel);
                    }
                }
            }

            if (!matchFound)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string checkQuery = "SELECT COUNT(*) FROM MonthlyProductionDetails WHERE ProjectName = @Name";

                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", queryProject);

                        try
                        {
                            conn.Open();
                            int recordsCount = Convert.ToInt32(cmd.ExecuteScalar());

                            if (recordsCount > 0)
                            {
                                AddNewProjectControlBlock(queryProject);
                                matchFound = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("SQL Query Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btnGlobalDownload_Click(object sender, EventArgs e)
        {
            var activePanels = flowLayoutPanelContainer.Controls
                .OfType<Panel>()
                .Where(p => p.Visible)
                .ToList();

            if (activePanels.Count == 0)
                return;

            foreach (Panel panel in activePanels)
            {
                DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();

                if (dgv != null)
                    AdjustVisibilityForFilledDataOnly(dgv);
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|PDF Document (*.pdf)|*.pdf|Word Document (*.doc)|*.doc|CSV UTF-8 (*.csv)|*.csv";
                sfd.FileName = "Consolidated_Monthly_Production_Report_" + DateTime.Now.ToString("yyyyMMdd");

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(sfd.FileName).ToLower();

                    switch (ext)
                    {
                        case ".xlsx":
                            ExportAllToExcel(activePanels, sfd.FileName);
                            break;

                        case ".pdf":
                            ExportAllToPdf(activePanels, sfd.FileName, true);
                            break;

                        case ".doc":
                            ExportAllToWord(activePanels, sfd.FileName);
                            break;

                        case ".csv":
                            ExportAllToCsv(activePanels, sfd.FileName);
                            break;
                    }
                }
            }

            RestoreVisibleDayColumns(activePanels);
        }

        private void btnFullFinalSave_Click(object sender, EventArgs e)
        {
            List<Panel> activePanels = flowLayoutPanelContainer.Controls
                .OfType<Panel>()
                .Where(p => p.Visible)
                .ToList();

            if (activePanels.Count == 0)
            {
                MessageBox.Show(
                    "No visible project tables available for full final save.",
                    "Full Final Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            FinalSavePanels(
                activePanels,
                "Full_Monthly_Production_Report",
                "Full Monthly Production Report",
                "Full Monthly Production Report final save");
        }

        private void FinalSavePanels(List<Panel> panels, string baseFileName, string documentType, string remarks)
        {
            try
            {
                if (panels == null || panels.Count == 0)
                {
                    MessageBox.Show("No project table available for final save.");
                    return;
                }

                foreach (Panel panel in panels)
                {
                    TextBox nameBox = panel.Controls.OfType<TextBox>().FirstOrDefault();
                    TextBox dateBox = panel.Controls.OfType<TextBox>().Skip(1).FirstOrDefault();
                    DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();

                    if (nameBox != null && dgv != null)
                    {
                        SaveProjectMatrixDataSilent(
                            nameBox.Text,
                            dgv,
                            dateBox == null ? "" : dateBox.Text);
                    }
                }

                foreach (Panel panel in panels)
                {
                    DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();

                    if (dgv != null)
                        AdjustVisibilityForFilledDataOnly(dgv);
                }

                string outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FinalMonthlyProductionReports");

                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string defaultFileName = SanitizeFileName(baseFileName) + "_" +
                                         DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string customFileName = ShowFileNamePrompt(
                    "Rename Final Save File",
                    "Enter file name before final save:",
                    defaultFileName);

                if (string.IsNullOrWhiteSpace(customFileName))
                {
                    RestoreVisibleDayColumns(panels);
                    return;
                }

                customFileName = SanitizeFileName(customFileName);

                if (!customFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    customFileName += ".pdf";

                string outputPath = Path.Combine(outputDirectory, customFileName);

                if (File.Exists(outputPath))
                {
                    RestoreVisibleDayColumns(panels);

                    MessageBox.Show(
                        "A file with this name already exists. Please choose a different name.",
                        "Duplicate File Name",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                ExportAllToPdf(panels, outputPath, false);

                if (!File.Exists(outputPath))
                    throw new FileNotFoundException("PDF file was not generated.", outputPath);

                RegisterFinalFile(
                    Path.GetFileName(outputPath),
                    baseFileName,
                    documentType,
                    outputPath,
                    remarks);

                RestoreVisibleDayColumns(panels);

                MessageBox.Show(
                    "Final file saved and registered successfully:\n\n" + outputPath,
                    "Final Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                RestoreVisibleDayColumns(panels);

                MessageBox.Show(
                    "Final Save failed: " + ex.Message,
                    "Final Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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

                Button ok = new Button()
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
                prompt.Controls.Add(ok);
                prompt.Controls.Add(cancel);

                prompt.AcceptButton = ok;
                prompt.CancelButton = cancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                    return inputBox.Text;

                return string.Empty;
            }
        }

        private string SanitizeFileName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "MonthlyProductionReport";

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
        Remarks NVARCHAR(500) NULL
    )
END";

                using (SqlCommand cmd = new SqlCommand(createSql, con))
                {
                    cmd.ExecuteNonQuery();
                }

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

        private void RestoreVisibleDayColumns(List<Panel> panels)
        {
            if (panels == null) return;

            foreach (Panel panel in panels)
            {
                TextBox txtDate = panel.Controls.OfType<TextBox>().Skip(1).FirstOrDefault();
                DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();
                Label lblMonthYearHeader = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                if (txtDate != null && dgv != null)
                    AutoGenerateCalendarMonthHeaders(txtDate.Text, dgv, lblMonthYearHeader);
            }
        }

        private void ExportAllToExcel(List<Panel> panels, string filePath)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("LAN Engineering");

                using (ExcelPackage package = new ExcelPackage())
                {
                    foreach (Panel panel in panels)
                    {
                        TextBox nameBox = panel.Controls.OfType<TextBox>().FirstOrDefault();
                        DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();
                        Label monthYearLabel = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                        if (nameBox == null || dgv == null)
                            continue;

                        string safeProjName = nameBox.Text.Length > 30 ? nameBox.Text.Substring(0, 30) : nameBox.Text;
                        safeProjName = safeProjName.Replace("/", "_").Replace("\\", "_");

                        ExcelWorksheet ws = package.Workbook.Worksheets.Add(safeProjName);
                        ws.View.ShowGridLines = true;

                        ws.Cells["C1:R1"].Merge = true;
                        ws.Cells["C1"].Value = "LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.";
                        ws.Cells["C1"].Style.Font.Bold = true;
                        ws.Cells["C1"].Style.Font.Size = 14;

                        ws.Cells["C2:R2"].Merge = true;
                        ws.Cells["C2"].Value = "MONTHLY PRODUCTION MATRIX REPORT - " + nameBox.Text.ToUpper();
                        ws.Cells["C2"].Style.Font.Bold = true;

                        if (File.Exists(AbsoluteLogoPath))
                        {
                            var img = ws.Drawings.AddPicture(
                                "Logo_" + Guid.NewGuid().ToString().Substring(0, 4),
                                new FileInfo(AbsoluteLogoPath));

                            img.SetPosition(0, 2, 0, 2);
                            img.SetSize(110, 46);
                        }

                        int totalCols = dgv.Columns.Count;

                        ws.Cells[3, totalCols].Value = "DATE: " + DateTime.Now.ToString("dd/MM/yyyy");
                        ws.Cells[3, totalCols].Style.Font.Bold = true;

                        ws.Cells["A3"].Value = monthYearLabel != null ? monthYearLabel.Text : "";
                        ws.Cells["A3"].Style.Font.Bold = true;
                        ws.Cells["A3"].Style.Font.Size = 11;
                        ws.Cells["A3"].Style.Font.Color.SetColor(System.Drawing.Color.DarkBlue);

                        int visibleColsCount = 0;

                        for (int c = 0; c < totalCols; c++)
                        {
                            if (!dgv.Columns[c].Visible)
                                continue;

                            visibleColsCount++;

                            ws.Cells[4, visibleColsCount].Value = dgv.Columns[c].HeaderText;
                            ws.Cells[4, visibleColsCount].Style.Font.Bold = true;
                            ws.Cells[4, visibleColsCount].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        for (int r = 0; r < dgv.Rows.Count; r++)
                        {
                            int activeColIndex = 0;

                            for (int c = 0; c < totalCols; c++)
                            {
                                if (!dgv.Columns[c].Visible)
                                    continue;

                                activeColIndex++;

                                ws.Cells[r + 5, activeColIndex].Value = dgv.Rows[r].Cells[c].Value;
                                ws.Cells[r + 5, activeColIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }
                        }

                        ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    }

                    package.SaveAs(new FileInfo(filePath));

                    MessageBox.Show(
                        "Workbook downloaded successfully with matching layout headers!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel Compilation Error: " + ex.Message);
            }
        }

        private void ExportAllToPdf(List<Panel> panels, string filePath)
        {
            ExportAllToPdf(panels, filePath, true);
        }

        private void ExportAllToPdf(List<Panel> panels, string filePath, bool showSuccessMessage)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 15, 15, 20, 15))
                    {
                        PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        for (int i = 0; i < panels.Count; i++)
                        {
                            TextBox nameBox = panels[i].Controls.OfType<TextBox>().FirstOrDefault();
                            DataGridView dgv = panels[i].Controls.OfType<DataGridView>().FirstOrDefault();
                            Label monthYearLabel = panels[i].Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                            if (nameBox == null || dgv == null)
                                continue;

                            if (i > 0)
                                doc.NewPage();

                            PdfPTable headTable = new PdfPTable(2);
                            headTable.WidthPercentage = 100;
                            headTable.SetWidths(new float[] { 15f, 85f });

                            PdfPCell logCell = new PdfPCell();
                            logCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                            if (File.Exists(AbsoluteLogoPath))
                            {
                                var pdfImg = iTextSharp.text.Image.GetInstance(AbsoluteLogoPath);
                                pdfImg.ScaleAbsolute(110f, 46f);
                                logCell.AddElement(pdfImg);
                            }

                            headTable.AddCell(logCell);

                            PdfPCell txtCell = new PdfPCell();
                            txtCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            txtCell.AddElement(new Paragraph("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.", FontFactory.GetFont("Arial", 15, iTextSharp.text.Font.BOLD)));
                            txtCell.AddElement(new Paragraph("MONTHLY PRODUCTION REPORT - " + nameBox.Text.ToUpper(), FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.BOLD)));
                            headTable.AddCell(txtCell);

                            doc.Add(headTable);

                            PdfPTable topMetaTable = new PdfPTable(2);
                            topMetaTable.WidthPercentage = 100;
                            topMetaTable.SpacingAfter = 8f;
                            topMetaTable.SetWidths(new float[] { 50f, 50f });

                            PdfPCell pMonthCell = new PdfPCell(new Phrase(
                                monthYearLabel != null ? monthYearLabel.Text : "",
                                FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY)));

                            pMonthCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            pMonthCell.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell pDateCell = new PdfPCell(new Phrase(
                                "DATE: " + DateTime.Now.ToString("dd/MM/yyyy"),
                                FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));

                            pDateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            pDateCell.HorizontalAlignment = Element.ALIGN_RIGHT;

                            topMetaTable.AddCell(pMonthCell);
                            topMetaTable.AddCell(pDateCell);

                            doc.Add(topMetaTable);

                            int visibleCols = dgv.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);

                            if (visibleCols <= 0)
                                continue;

                            PdfPTable mat = new PdfPTable(visibleCols);
                            mat.WidthPercentage = 100;

                            for (int c = 0; c < dgv.Columns.Count; c++)
                            {
                                if (dgv.Columns[c].Visible)
                                {
                                    PdfPCell headerCell = new PdfPCell(new Phrase(
                                        dgv.Columns[c].HeaderText,
                                        FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.BOLD)));

                                    headerCell.BackgroundColor = new BaseColor(230, 235, 240);
                                    mat.AddCell(headerCell);
                                }
                            }

                            for (int r = 0; r < dgv.Rows.Count; r++)
                            {
                                for (int c = 0; c < dgv.Columns.Count; c++)
                                {
                                    if (dgv.Columns[c].Visible)
                                    {
                                        mat.AddCell(new PdfPCell(new Phrase(
                                            dgv.Rows[r].Cells[c].Value?.ToString() ?? "",
                                            FontFactory.GetFont("Arial", 7))));
                                    }
                                }
                            }

                            doc.Add(mat);
                        }

                        doc.Close();
                    }
                }

                if (showSuccessMessage)
                {
                    MessageBox.Show(
                        "PDF generated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Consolidation Error: " + ex.Message);
            }
        }

        private void ExportAllToWord(List<Panel> panels, string filePath)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                foreach (Panel panel in panels)
                {
                    TextBox nameBox = panel.Controls.OfType<TextBox>().FirstOrDefault();
                    DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();
                    Label monthYearLabel = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                    if (nameBox == null || dgv == null)
                        continue;

                    sb.AppendLine("====================================================================================================");
                    sb.AppendLine("LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.");
                    sb.AppendLine("MONTHLY PRODUCTION REPORT: " + nameBox.Text.ToUpper());
                    sb.AppendLine("====================================================================================================");
                    sb.AppendLine();

                    if (monthYearLabel != null)
                        sb.Append(monthYearLabel.Text);

                    sb.AppendLine("\t\t\t\t\tDATE: " + DateTime.Now.ToString("dd/MM/yyyy"));
                    sb.AppendLine("----------------------------------------------------------------------------------------------------");

                    List<DataGridViewColumn> visibleCols = dgv.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    foreach (DataGridViewColumn col in visibleCols)
                        sb.Append("[" + col.HeaderText + "]\t");

                    sb.AppendLine();
                    sb.AppendLine("----------------------------------------------------------------------------------------------------");

                    for (int r = 0; r < dgv.Rows.Count; r++)
                    {
                        foreach (DataGridViewColumn col in visibleCols)
                        {
                            sb.Append((dgv.Rows[r].Cells[col.Index].Value?.ToString() ?? "") + "\t\t");
                        }

                        sb.AppendLine();
                    }

                    sb.AppendLine();
                    sb.AppendLine();
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show(
                    "Word Document generated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Word Write Error: " + ex.Message);
            }
        }

        private void ExportAllToCsv(List<Panel> panels, string filePath)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                foreach (Panel panel in panels)
                {
                    TextBox nameBox = panel.Controls.OfType<TextBox>().FirstOrDefault();
                    DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();
                    Label monthYearLabel = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                    if (nameBox == null || dgv == null)
                        continue;

                    sb.AppendLine("\"LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.\",\"PROJECT: " + nameBox.Text.ToUpper() + "\"");
                    sb.AppendLine("\"" + (monthYearLabel != null ? monthYearLabel.Text : "") + "\",,,,,,,,\"DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "\"");

                    List<DataGridViewColumn> visibleCols = dgv.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    sb.AppendLine(string.Join(",", visibleCols.Select(c => "\"" + c.HeaderText + "\"")));

                    for (int r = 0; r < dgv.Rows.Count; r++)
                    {
                        List<string> rowCells = new List<string>();

                        foreach (DataGridViewColumn col in visibleCols)
                        {
                            string raw = dgv.Rows[r].Cells[col.Index].Value?.ToString() ?? "";
                            rowCells.Add("\"" + raw.Replace("\"", "\"\"") + "\"");
                        }

                        sb.AppendLine(string.Join(",", rowCells));
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                MessageBox.Show(
                    "CSV file generated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CSV Export Error: " + ex.Message);
            }
        }

        private void ExportProjectMatrixToFile(string projectName, DataGridView dgv)
        {
            AdjustVisibilityForFilledDataOnly(dgv);

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|PDF Document (*.pdf)|*.pdf|Word Document (*.doc)|*.doc|CSV UTF-8 (*.csv)|*.csv";
                sfd.FileName = projectName.Replace(" ", "_") + "_Report";
                sfd.Title = "Export " + projectName + " Statement Matrix";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(sfd.FileName).ToLower();

                    List<Panel> singlePanelList = flowLayoutPanelContainer.Controls.OfType<Panel>()
                        .Where(p => p.Controls.OfType<TextBox>().FirstOrDefault()?.Text == projectName)
                        .ToList();

                    switch (ext)
                    {
                        case ".xlsx":
                            ExportAllToExcel(singlePanelList, sfd.FileName);
                            break;

                        case ".pdf":
                            ExportAllToPdf(singlePanelList, sfd.FileName, true);
                            break;

                        case ".doc":
                            ExportAllToWord(singlePanelList, sfd.FileName);
                            break;

                        case ".csv":
                            ExportAllToCsv(singlePanelList, sfd.FileName);
                            break;
                    }
                }
            }

            List<Panel> targetPanel = flowLayoutPanelContainer.Controls.OfType<Panel>()
                .Where(p => p.Controls.OfType<TextBox>().FirstOrDefault()?.Text == projectName)
                .ToList();

            RestoreVisibleDayColumns(targetPanel);
        }

        private void btnGlobalMail_Click(object sender, EventArgs e)
        {
            List<Panel> activePanels = flowLayoutPanelContainer.Controls
                .OfType<Panel>()
                .Where(p => p.Visible)
                .ToList();

            if (activePanels.Count == 0)
                return;

            foreach (Panel panel in activePanels)
            {
                DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();

                if (dgv != null)
                    AdjustVisibilityForFilledDataOnly(dgv);
            }

            try
            {
                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(SecureAppConfig.MissingSmtpMessage, "SMTP Settings Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SmtpClient smtp = new SmtpClient(SecureAppConfig.SmtpHost))
                {
                    smtp.Port = SecureAppConfig.SmtpPort;
                    smtp.Credentials = new NetworkCredential(SecureAppConfig.SmtpEmail, SecureAppConfig.SmtpPassword);
                    smtp.EnableSsl = SecureAppConfig.SmtpEnableSsl;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SecureAppConfig.SmtpEmail, "LAN Production Desk");
                        mail.Subject = "CONSOLIDATED MONTHLY PRODUCTION AND OPERATIONS REPORT - " + DateTime.Now.ToString("dd-MMM-yyyy");
                        mail.IsBodyHtml = true;

                        StringBuilder htmlBody = new StringBuilder();

                        htmlBody.Append("<html><body style='font-family: Arial, sans-serif; padding:10px;'>");
                        htmlBody.Append("<h2 style='color:#1a365d;'>LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.</h2>");
                        htmlBody.Append("<h3>CONSOLIDATED MONTHLY PRODUCTION SUMMARY DASHBOARD</h3>");
                        htmlBody.Append("<p><strong>System Synchronization Stamp:</strong> " + DateTime.Now.ToString("dd-MM-yyyy HH:mm") + "</p>");

                        foreach (Panel panel in activePanels)
                        {
                            TextBox nameBox = panel.Controls.OfType<TextBox>().FirstOrDefault();
                            DataGridView dgv = panel.Controls.OfType<DataGridView>().FirstOrDefault();
                            Label monthYearLabel = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                            if (nameBox == null || dgv == null)
                                continue;

                            htmlBody.Append("<h4 style='color:#2c5282; margin-top:25px; margin-bottom:2px;'>PROJECT MATRIX BLOCK: " + HtmlEncode(nameBox.Text.ToUpper()) + "</h4>");

                            htmlBody.Append("<table width='100%' style='margin-bottom:4px;'><tr>");
                            htmlBody.Append("<td align='left' style='font-size:13px; color:#1a365d;'><strong>" + HtmlEncode(monthYearLabel != null ? monthYearLabel.Text : "") + "</strong></td>");
                            htmlBody.Append("<td align='right' style='font-size:13px;'><strong>DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></td>");
                            htmlBody.Append("</tr></table>");

                            htmlBody.Append("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse; font-size:11px; width:100%; min-width:850px;'>");
                            htmlBody.Append("<tr style='background-color:#edf2f7; font-weight:bold;'>");

                            for (int c = 0; c < dgv.Columns.Count; c++)
                            {
                                if (dgv.Columns[c].Visible)
                                    htmlBody.AppendFormat("<th>{0}</th>", HtmlEncode(dgv.Columns[c].HeaderText));
                            }

                            htmlBody.Append("</tr>");

                            for (int r = 0; r < dgv.Rows.Count; r++)
                            {
                                htmlBody.Append("<tr>");

                                for (int c = 0; c < dgv.Columns.Count; c++)
                                {
                                    if (dgv.Columns[c].Visible)
                                        htmlBody.AppendFormat("<td>{0}</td>", HtmlEncode(dgv.Rows[r].Cells[c].Value?.ToString() ?? ""));
                                }

                                htmlBody.Append("</tr>");
                            }

                            htmlBody.Append("</table>");
                        }

                        htmlBody.Append("<br/><p style='font-size:11px; color:#718096;'><i>This is an automated transmission processed via LAN_ERP.</i></p></body></html>");
                        mail.Body = htmlBody.ToString();

                        int activeReceiversCount = AddReceiversFromDatabase(mail);

                        if (activeReceiversCount == 0)
                        {
                            MessageBox.Show(
                                "The receiver directory table in your database is empty.\nGo to the Email Admin Panel to configure receivers first.",
                                "Mailing Halted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        smtp.Send(mail);

                        MessageBox.Show(
                            "Consolidated operational reports successfully emailed to all " + activeReceiversCount + " targets!",
                            "Mail Dispatched",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Global Mail Transmission Fault: " + ex.Message, "Mail Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RestoreVisibleDayColumns(activePanels);
        }

        private void DispatchProjectMatrixMail(string projectName, DataGridView dgv)
        {
            AdjustVisibilityForFilledDataOnly(dgv);

            try
            {
                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(SecureAppConfig.MissingSmtpMessage, "SMTP Settings Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SmtpClient smtp = new SmtpClient(SecureAppConfig.SmtpHost))
                {
                    smtp.Port = SecureAppConfig.SmtpPort;
                    smtp.Credentials = new NetworkCredential(SecureAppConfig.SmtpEmail, SecureAppConfig.SmtpPassword);
                    smtp.EnableSsl = SecureAppConfig.SmtpEnableSsl;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SecureAppConfig.SmtpEmail, "Production System");
                        mail.Subject = "LAN Monthly Planning Update Matrix Summary - " + projectName;
                        mail.IsBodyHtml = true;

                        List<Panel> matchedPanelList = flowLayoutPanelContainer.Controls.OfType<Panel>()
                            .Where(p => p.Controls.OfType<TextBox>().FirstOrDefault()?.Text == projectName)
                            .ToList();

                        string extractedProductionMonthStr = "PRODUCTION MONTH: NOT SPECIFIED";

                        if (matchedPanelList.Count > 0)
                        {
                            Label targetLabelHeader = matchedPanelList[0].Controls
                                .OfType<Label>()
                                .FirstOrDefault(l => l.Text.StartsWith("PRODUCTION MONTH"));

                            if (targetLabelHeader != null)
                                extractedProductionMonthStr = targetLabelHeader.Text;
                        }

                        StringBuilder html = new StringBuilder();

                        html.Append("<html><body style='font-family: Arial, sans-serif;'>");
                        html.Append("<h2 style='color:#1a365d;'>LAN ENGINEERING AND TECHNOLOGIES PVT. LTD.</h2>");
                        html.Append("<h3>PROJECT UPDATE STATEMENT: " + HtmlEncode(projectName.ToUpper()) + "</h3>");

                        html.Append("<table width='100%' style='margin-bottom:4px;'><tr>");
                        html.Append("<td align='left' style='font-size:13px; color:#1a365d;'><strong>" + HtmlEncode(extractedProductionMonthStr) + "</strong></td>");
                        html.Append("<td align='right' style='font-size:13px;'><strong>DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></td>");
                        html.Append("</tr></table>");

                        html.Append("<table border='1' cellpadding='4' cellspacing='0' style='border-collapse:collapse; font-size:12px; width:100%;'>");
                        html.Append("<tr style='background-color:#f0f4f8; font-weight:bold;'>");

                        for (int c = 0; c < dgv.Columns.Count; c++)
                        {
                            if (dgv.Columns[c].Visible)
                                html.AppendFormat("<th>{0}</th>", HtmlEncode(dgv.Columns[c].HeaderText));
                        }

                        html.Append("</tr>");

                        for (int r = 0; r < dgv.Rows.Count; r++)
                        {
                            html.Append("<tr>");

                            for (int c = 0; c < dgv.Columns.Count; c++)
                            {
                                if (dgv.Columns[c].Visible)
                                    html.AppendFormat("<td>{0}</td>", HtmlEncode(dgv.Rows[r].Cells[c].Value?.ToString() ?? ""));
                            }

                            html.Append("</tr>");
                        }

                        html.Append("</table>");
                        html.Append("</body></html>");

                        mail.Body = html.ToString();

                        int activeReceiversCount = AddReceiversFromDatabase(mail);

                        if (activeReceiversCount == 0)
                        {
                            MessageBox.Show(
                                "The receiver directory table in your database is empty.\nGo to the Email Admin Panel to configure receivers first.",
                                "Mailing Halted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        smtp.Send(mail);

                        MessageBox.Show(
                            "Mail notification successfully dispatched for '" + projectName + "' to all " + activeReceiversCount + " targets!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mail transaction dropped: " + ex.Message);
            }

            List<Panel> targetPanel = flowLayoutPanelContainer.Controls.OfType<Panel>()
                .Where(p => p.Controls.OfType<TextBox>().FirstOrDefault()?.Text == projectName)
                .ToList();

            RestoreVisibleDayColumns(targetPanel);
        }

        private int AddReceiversFromDatabase(MailMessage mail)
        {
            EnsureEmailSettingsTableExists();

            int activeReceiversCount = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ReceiverEmail FROM dbo.EmailSettings";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dynamicEmail = Convert.ToString(reader["ReceiverEmail"]).Trim();

                            if (!string.IsNullOrEmpty(dynamicEmail))
                            {
                                mail.To.Add(dynamicEmail);
                                activeReceiversCount++;
                            }
                        }
                    }
                }
            }

            return activeReceiversCount;
        }

        private void EnsureEmailSettingsTableExists()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
IF OBJECT_ID('dbo.EmailSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmailSettings
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiverEmail NVARCHAR(255) NOT NULL
    )
END";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadProjectMatrixData(string projectName, DataGridView dgv, TextBox txtDate, Label lblMonthYearHeader)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM MonthlyProductionDetails WHERE ProjectName = @ProjectName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);

                    try
                    {
                        conn.Open();

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter adp = new SqlDataAdapter(cmd))
                        {
                            adp.Fill(dt);
                        }

                        if (dt.Rows.Count > 0)
                        {
                            string firstSavedDate = "";

                            if (dt.Rows[0]["PlanDate"] != DBNull.Value)
                                firstSavedDate = Convert.ToDateTime(dt.Rows[0]["PlanDate"]).ToString("dd/MM/yyyy");

                            txtDate.Text = firstSavedDate;
                            AutoGenerateCalendarMonthHeaders(firstSavedDate, dgv, lblMonthYearHeader);

                            foreach (DataRow dr in dt.Rows)
                            {
                                string stage = dr["Stage"].ToString();

                                DataGridViewRow row = dgv.Rows
                                    .Cast<DataGridViewRow>()
                                    .FirstOrDefault(r => r.Cells["Stage"].Value?.ToString() == stage);

                                if (row == null)
                                    continue;

                                row.Cells["Planning"].Value = dr["Planning"];
                                row.Cells["LastMonthOutput"].Value = dr["LastMonthOutput"];

                                for (int i = 1; i <= 31; i++)
                                {
                                    string colName = "Day_" + i.ToString("D2");

                                    if (dgv.Columns.Contains(colName) && dt.Columns.Contains(colName))
                                        row.Cells[colName].Value = dr[colName];
                                }
                            }

                            RecomputeGridMatrixSummaryBalances(dgv);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Sync Load Error: " + ex.Message);
                    }
                }
            }
        }

        private void SaveProjectMatrixData(string projectName, DataGridView dgv, string rawDate)
        {
            SaveProjectMatrixDataInternal(projectName, dgv, rawDate, true);
        }

        private void SaveProjectMatrixDataSilent(string projectName, DataGridView dgv, string rawDate)
        {
            SaveProjectMatrixDataInternal(projectName, dgv, rawDate, false);
        }

        private void SaveProjectMatrixDataInternal(string projectName, DataGridView dgv, string rawDate, bool showSuccessMessage)
        {
            if (dgv == null)
                return;

            dgv.EndEdit();

            DateTime parsedDate;
            DateTime? planDate = null;

            if (DateTime.TryParseExact(
                rawDate,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out parsedDate))
            {
                planDate = parsedDate;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string del = "DELETE FROM MonthlyProductionDetails WHERE ProjectName = @Name";

                            using (SqlCommand delCmd = new SqlCommand(del, conn, trans))
                            {
                                delCmd.Parameters.AddWithValue("@Name", projectName);
                                delCmd.ExecuteNonQuery();
                            }

                            StringBuilder queryBuilder = new StringBuilder();

                            queryBuilder.Append("INSERT INTO MonthlyProductionDetails (ProjectName, Stage, PlanDate, Planning, LastMonthOutput, ");

                            for (int i = 1; i <= 31; i++)
                                queryBuilder.Append("Day_" + i.ToString("D2") + ", ");

                            queryBuilder.Append("Cumulative, InProcess, ReadyForDispatch) VALUES (@ProjectName, @Stage, @PlanDate, @Planning, @LastMonthOutput, ");

                            for (int i = 1; i <= 31; i++)
                                queryBuilder.Append("@Day_" + i.ToString("D2") + ", ");

                            queryBuilder.Append("@Cumulative, @InProcess, @ReadyForDispatch)");

                            foreach (DataGridViewRow row in dgv.Rows)
                            {
                                using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                                    cmd.Parameters.AddWithValue("@Stage", row.Cells["Stage"].Value?.ToString() ?? "");
                                    cmd.Parameters.AddWithValue("@PlanDate", (object)planDate ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Planning", SafeConvertInt(row.Cells["Planning"].Value));
                                    cmd.Parameters.AddWithValue("@LastMonthOutput", SafeConvertInt(row.Cells["LastMonthOutput"].Value));

                                    for (int i = 1; i <= 31; i++)
                                    {
                                        string colKey = "Day_" + i.ToString("D2");
                                        object val = row.Cells[colKey].Value;
                                        cmd.Parameters.AddWithValue("@Day_" + i.ToString("D2"), SafeConvertInt(val));
                                    }

                                    cmd.Parameters.AddWithValue("@Cumulative", SafeConvertInt(row.Cells["Cumulative"].Value));
                                    cmd.Parameters.AddWithValue("@InProcess", SafeConvertInt(row.Cells["InProcess"].Value));
                                    cmd.Parameters.AddWithValue("@ReadyForDispatch", SafeConvertInt(row.Cells["ReadyForDispatch"].Value));

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();

                            if (showSuccessMessage)
                            {
                                MessageBox.Show(
                                    "'" + projectName + "' saved successfully!",
                                    "Sync Successful",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();

                            if (showSuccessMessage)
                                MessageBox.Show("Save error code trace: " + ex.Message);
                            else
                                throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (showSuccessMessage)
                        MessageBox.Show("Connection fault: " + ex.Message);
                    else
                        throw;
                }
            }
        }

        private int SafeConvertInt(object value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return 0;

            int res;
            return int.TryParse(value.ToString(), out res) ? res : 0;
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

        private void btnGlobalBack_Click(object sender, EventArgs e)
        {
            Form dash = Application.OpenForms["admindashboard"];

            if (dash != null)
                dash.Show();

            this.Close();
        }
    }
}