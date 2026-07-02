using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class RequisitionSlipForm : Form
    {
        private readonly DatabaseHelper database = new DatabaseHelper();

        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Trusted_Connection=True;Connect Timeout=30;";

        private int currentProjectId;
        private string currentProjectName = string.Empty;
        private string currentMeterTypeName = string.Empty;
        private int currentMeterTypeId;
        private int currentSlipId;

        public RequisitionSlipForm()
        {
            InitializeComponent();
        }

        private void RequisitionSlipForm_Shown(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                EnsureMaterialRequisitionSlipsTableFix();
                LoadProjects();
                txtProjectSearch.Focus();
            });
        }

        private void btnSearchProjects_Click(object sender, EventArgs e)
        {
            RunAction(LoadProjects);
        }

        private void btnLoadProject_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                decimal kitQuantity = CommitKitQuantityFromText();
                int projectId = GetSelectedProjectId();

                // IMPORTANT:
                // Load Project must create a NEW requisition slip.
                // This allows the new Required Qty to ADD into Material Requisition Final.
                // To edit an old slip without duplicate/addition, use Recall Slip.
                LoadNewSlipForProject(projectId, kitQuantity);
            });
        }

        private void LoadNewSlipForProject(int projectId, decimal kitQuantity)
        {
            RequisitionSlipInfo slip = database.GetProjectByIdForSlip(projectId, kitQuantity);
            IList<RequisitionSlipLine> lines = database.GetProjectBomForSlip(projectId, kitQuantity);

            LoadProjectSlip(slip, lines);

            // Force INSERT mode for a new slip.
            // Do not keep old SlipId/SlipDetailId values, otherwise the same slip will be updated.
            currentSlipId = 0;
            txtSlipNo.Text = GenerateRequisitionSlipNo(projectId);
            dtpSlipDate.Value = DateTime.Today;
            nudKitQty.Value = ClampNumeric(kitQuantity);

            foreach (DataGridViewRow row in dgvSlip.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells[colSlipDetailId.Name].Value = 0;
            }

            RenumberRows();
            RecalculateRequiredQuantities();
        }

        private void btnRecallSlip_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                var slips = database.SearchRequisitionSlips(txtSlipSearch.Text);

                if (slips.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Requisition slip not found.", "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var slipId = Convert.ToInt32(slips.Rows[0]["SlipId"]);
                var slip = database.GetRequisitionSlip(slipId);

                if (slip == null)
                {
                    MessageBox.Show(this, "Requisition slip not found.", "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LoadProjectSlip(slip, database.GetRequisitionSlipLines(slipId));
            });
        }

        private void nudKitQty_ValueChanged(object sender, EventArgs e)
        {
            RecalculateRequiredQuantities();
        }

        private void dgvSlip_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSlip.Columns[e.ColumnIndex].Name == colBomQuantity.Name)
                RecalculateRequiredQuantities();
        }

        private void dgvSlip_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                currentSlipId = SaveCurrentSlip();
                MessageBox.Show(this, "Material Requisition Slip saved successfully.", "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnFinalSave_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                currentSlipId = SaveCurrentSlip();

                var slip = ReadSlipInfo();
                var lines = ReadGridLines();

                var outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FinalFiles");

                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                var fileName = SanitizeFileName(slip.ProjectName) + "_MRS_" +
                               DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".pdf";

                var outputPath = Path.Combine(outputDirectory, fileName);

                PdfExportHelper.ExportRequisitionSlip(outputPath, slip, lines);
                database.MarkRequisitionSlipFinalSaved(currentSlipId);
                database.RegisterFinalFile(fileName, slip.ProjectName, "Material Requisition Slip", outputPath, currentSlipId, "Material Requisition Slip final save");

                MessageBox.Show(this, "Final Material Requisition Slip saved and registered in Final Files.", "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                EnsureProjectLoaded();

                var lines = ReadGridLines();

                if (lines.Count == 0)
                    throw new InvalidOperationException("No requisition lines are available to download.");

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Title = "Save Material Requisition Slip PDF";
                    dialog.Filter = "PDF document (*.pdf)|*.pdf";
                    dialog.DefaultExt = "pdf";
                    dialog.AddExtension = true;
                    dialog.FileName = SanitizeFileName(currentProjectName) + "_MRS_" +
                                      DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".pdf";

                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;

                    PdfExportHelper.ExportRequisitionSlip(dialog.FileName, ReadSlipInfo(), lines);
                }

                MessageBox.Show(this, "PDF downloaded successfully.", "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            if (dgvSlip == null) return;

            dgvSlip.EndEdit();

            int realCount = 0;

            foreach (DataGridViewRow r in dgvSlip.Rows)
            {
                if (r.IsNewRow) continue;

                string material = Convert.ToString(r.Cells[colMaterialDescription.Name].Value);

                if (!string.IsNullOrWhiteSpace(material))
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
                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(SecureAppConfig.MissingSmtpMessage, "SMTP Settings Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SmtpClient smtpClient = new SmtpClient(SecureAppConfig.SmtpHost))
                {
                    smtpClient.Port = SecureAppConfig.SmtpPort;
                    smtpClient.Credentials = new NetworkCredential(SecureAppConfig.SmtpEmail, SecureAppConfig.SmtpPassword);
                    smtpClient.EnableSsl = SecureAppConfig.SmtpEnableSsl;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SecureAppConfig.SmtpEmail);
                        mail.Subject = "LAN Material Requisition Slip - " + DateTime.Now.ToString("dd-MMM-yyyy");
                        mail.IsBodyHtml = true;
                        mail.Body = GenerateHtmlContentFromGrid();

                        int activeReceiversCount = 0;

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "SELECT ReceiverEmail FROM EmailSettings";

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
                            "Material Requisition Slip successfully dispatched to all " + activeReceiversCount + " active targets!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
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
            StringBuilder html = new StringBuilder();

            html.Append("<html><body style='font-family:Segoe UI, Arial;'>");
            html.Append("<h2 style='color:#1C3048;'>LAN Technologies - Material Requisition Slip</h2>");
            html.Append("<p><b>Slip No:</b> " + HtmlEncode(txtSlipNo.Text) + "</p>");
            html.Append("<p><b>Slip Date:</b> " + dtpSlipDate.Value.ToString("dd-MMM-yyyy") + "</p>");
            html.Append("<p><b>Project:</b> " + HtmlEncode(currentProjectName) + "</p>");
            html.Append("<p><b>Meter Type:</b> " + HtmlEncode(currentMeterTypeName) + "</p>");
            html.Append("<p><b>Product:</b> " + HtmlEncode(txtProduct.Text) + "</p>");
            html.Append("<p><b>Department:</b> " + HtmlEncode(txtDepartment.Text) + "</p>");
            html.Append("<p><b>Kit Quantity:</b> " + nudKitQty.Value + "</p>");

            html.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>");
            html.Append("<tr style='background-color:#2C4B6C;color:white;'>");
            html.Append("<th>S.N</th>");
            html.Append("<th>Material Description</th>");
            html.Append("<th>Identification</th>");
            html.Append("<th>BOM Qty</th>");
            html.Append("<th>UOM</th>");
            html.Append("<th>Required Qty</th>");
            html.Append("<th>Issued Qty</th>");
            html.Append("<th>Remark</th>");
            html.Append("</tr>");

            int sn = 1;

            foreach (DataGridViewRow row in dgvSlip.Rows)
            {
                if (row.IsNewRow) continue;

                string material = Convert.ToString(row.Cells[colMaterialDescription.Name].Value);

                if (string.IsNullOrWhiteSpace(material)) continue;

                html.Append("<tr>");
                html.Append("<td>" + sn + "</td>");
                html.Append("<td>" + HtmlEncode(material) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colIdentification.Name].Value)) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colBomQuantity.Name].Value)) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colUom.Name].Value)) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colRequiredQuantity.Name].Value)) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colQuantityIssued.Name].Value)) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row.Cells[colRemark.Name].Value)) + "</td>");
                html.Append("</tr>");

                sn++;
            }

            html.Append("</table>");
            html.Append("<br/><p>Regards,<br/>LAN Engineering & Technologies</p>");
            html.Append("</body></html>");

            return html.ToString();
        }

        private static string HtmlEncode(string value)
        {
            if (value == null) return string.Empty;

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form admindash = Application.OpenForms["admindashboard"];
            if (admindash != null) admindash.Show();
            else new admindashboard().Show();
            this.Hide();
        }

        private void LoadProjects()
        {
            var table = database.SearchProjects(txtProjectSearch.Text);
            cmbProjects.DisplayMember = "ProjectName";
            cmbProjects.ValueMember = "ProjectId";
            cmbProjects.DataSource = table;

            if (table.Rows.Count > 0)
                cmbProjects.SelectedIndex = 0;
        }

        private int GetSelectedProjectId()
        {
            if (cmbProjects.SelectedValue == null)
                throw new InvalidOperationException("Please search and select a Mechanical BOM project.");

            return Convert.ToInt32(cmbProjects.SelectedValue);
        }

        private bool TryLoadLatestSavedSlipForProject(int projectId)
        {
            if (projectId <= 0)
                return false;

            int slipId = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 SlipId
FROM dbo.MaterialRequisitionSlips
WHERE ProjectId = @ProjectId
ORDER BY
    ISNULL(UpdatedAt, CreatedAt) DESC,
    SlipId DESC;", con))
                {
                    cmd.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return false;

                    slipId = Convert.ToInt32(result);
                }
            }

            if (slipId <= 0)
                return false;

            var savedSlip = database.GetRequisitionSlip(slipId);

            if (savedSlip == null)
                return false;

            LoadProjectSlip(savedSlip, database.GetRequisitionSlipLines(slipId));
            return true;
        }

        private void LoadProjectSlip(RequisitionSlipInfo slip, IList<RequisitionSlipLine> lines)
        {
            currentSlipId = slip.SlipId;
            currentProjectId = slip.ProjectId;
            currentProjectName = slip.ProjectName;
            currentMeterTypeId = slip.MeterTypeId;
            currentMeterTypeName = slip.MeterTypeName;

            txtSlipNo.Text = string.IsNullOrWhiteSpace(slip.SlipNumber)
                ? GenerateRequisitionSlipNo(slip.ProjectId)
                : slip.SlipNumber.Trim();

            dtpSlipDate.Value = slip.SlipDate;
            nudKitQty.Value = ClampNumeric(slip.KitQuantity);
            txtDepartment.Text = string.IsNullOrWhiteSpace(slip.RequestingDepartment) ? "Production" : slip.RequestingDepartment;
            txtProduct.Text = string.IsNullOrWhiteSpace(slip.ProductName) ? slip.MeterTypeName : slip.ProductName;
            lblProjectInfo.Text = "PROJECT: " + slip.ProjectName + "\nMETER: " + slip.MeterTypeName;

            dgvSlip.Rows.Clear();

            foreach (var line in lines)
                AddGridLine(line);

            RenumberRows();
            RecalculateRequiredQuantities();
        }

        private void AddGridLine(RequisitionSlipLine line)
        {
            int serialNumber = line.SerialNumber > 0 ? line.SerialNumber : dgvSlip.Rows.Count + 1;

            dgvSlip.Rows.Add(
                serialNumber,
                line.MaterialDescription,
                line.Identification,
                line.BomQuantity,
                line.UnitOfMeasure,
                line.RequiredQuantity,
                line.QuantityIssued,
                line.Remark,
                line.ComponentId,
                line.SlipDetailId);
        }

        private int SaveCurrentSlip()
        {
            EnsureProjectLoaded();

            CommitKitQuantityFromText();
            RecalculateRequiredQuantities();
            RenumberRows();

            var lines = ReadGridLines();

            if (lines.Count == 0)
                throw new InvalidOperationException("No valid requisition lines are available to save.");

            var slip = ReadSlipInfo();
            slip.SlipId = currentSlipId;

            int savedSlipId = database.SaveRequisitionSlip(slip, lines);
            currentSlipId = savedSlipId;

            // Your RequisitionSlipDetails table uses QuantityRequired, not RequiredQuantity.
            // Some older DatabaseHelper versions do not insert this column, so we update it here
            // immediately after save using the same values shown in the grid.
            UpdateSavedSlipDetailQuantities(savedSlipId, lines);

            // IMPORTANT:
            // After every Save/Final Save, rebuild MaterialRequisitionFinal from all saved slip rows
            // for this project. This prevents duplicate totals when the same slip is edited later.
            SyncProjectTotalsToMaterialRequisitionFinal(slip.ProjectId, slip.ProjectName);

            return savedSlipId;
        }

        private RequisitionSlipInfo ReadSlipInfo()
        {
            EnsureProjectLoaded();

            string slipNo = txtSlipNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(slipNo))
            {
                slipNo = GenerateRequisitionSlipNo(currentProjectId);
                txtSlipNo.Text = slipNo;
            }

            return new RequisitionSlipInfo
            {
                SlipId = currentSlipId,
                SlipNumber = slipNo,
                ProjectId = currentProjectId,
                ProjectName = currentProjectName,
                MeterTypeId = currentMeterTypeId,
                MeterTypeName = currentMeterTypeName,
                ProductName = txtProduct.Text.Trim(),
                KitQuantity = CommitKitQuantityFromText(),
                RequestingDepartment = txtDepartment.Text.Trim(),
                SlipDate = dtpSlipDate.Value.Date
            };
        }

        private List<RequisitionSlipLine> ReadGridLines()
        {
            dgvSlip.EndEdit();

            decimal kitQuantity = CommitKitQuantityFromText();
            RenumberRows();

            var lines = new List<RequisitionSlipLine>();
            int serialNumber = 1;

            foreach (DataGridViewRow row in dgvSlip.Rows)
            {
                if (row.IsNewRow) continue;
                if (IsBlankLineRow(row)) continue;

                var bomQuantity = ReadPositiveDecimal(row.Cells[colBomQuantity.Name].Value, "BOM Quantity", row.Index);
                var requiredQuantity = bomQuantity * kitQuantity;
                var issuedQuantity = ReadNonNegativeDecimalOrZero(row.Cells[colQuantityIssued.Name].Value);

                row.Cells[colSN.Name].Value = serialNumber;
                row.Cells[colRequiredQuantity.Name].Value = requiredQuantity;

                lines.Add(new RequisitionSlipLine
                {
                    SlipDetailId = ReadIntOrDefault(row.Cells[colSlipDetailId.Name].Value, 0),
                    ComponentId = ReadIntOrDefault(row.Cells[colComponentId.Name].Value, 0),
                    SerialNumber = serialNumber,
                    MaterialDescription = Convert.ToString(row.Cells[colMaterialDescription.Name].Value) ?? string.Empty,
                    Identification = Convert.ToString(row.Cells[colIdentification.Name].Value) ?? string.Empty,
                    BomQuantity = bomQuantity,
                    UnitOfMeasure = string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[colUom.Name].Value))
                        ? "Pcs"
                        : Convert.ToString(row.Cells[colUom.Name].Value),
                    RequiredQuantity = requiredQuantity,
                    QuantityIssued = issuedQuantity,
                    Remark = Convert.ToString(row.Cells[colRemark.Name].Value) ?? string.Empty
                });

                serialNumber++;
            }

            return lines;
        }

        private bool IsBlankLineRow(DataGridViewRow row)
        {
            string material = Convert.ToString(row.Cells[colMaterialDescription.Name].Value);
            string identification = Convert.ToString(row.Cells[colIdentification.Name].Value);
            string bomQty = Convert.ToString(row.Cells[colBomQuantity.Name].Value);
            string uom = Convert.ToString(row.Cells[colUom.Name].Value);

            return string.IsNullOrWhiteSpace(material)
                   && string.IsNullOrWhiteSpace(identification)
                   && string.IsNullOrWhiteSpace(bomQty)
                   && string.IsNullOrWhiteSpace(uom);
        }

        private void RecalculateRequiredQuantities()
        {
            decimal kitQuantity = GetKitQuantityValueWithoutThrow();

            foreach (DataGridViewRow row in dgvSlip.Rows)
            {
                if (row.IsNewRow) continue;

                decimal bomQuantity;

                if (decimal.TryParse(Convert.ToString(row.Cells[colBomQuantity.Name].Value), NumberStyles.Number, CultureInfo.CurrentCulture, out bomQuantity) ||
                    decimal.TryParse(Convert.ToString(row.Cells[colBomQuantity.Name].Value), NumberStyles.Number, CultureInfo.InvariantCulture, out bomQuantity))
                {
                    row.Cells[colRequiredQuantity.Name].Value = bomQuantity * kitQuantity;
                }
            }
        }

        private void RenumberRows()
        {
            int serialNumber = 1;

            foreach (DataGridViewRow row in dgvSlip.Rows)
            {
                if (row.IsNewRow) continue;
                if (IsBlankLineRow(row)) continue;

                row.Cells[colSN.Name].Value = serialNumber;
                serialNumber++;
            }
        }

        private string GenerateRequisitionSlipNo(int projectId)
        {
            string projectPart = projectId > 0
                ? "-P" + projectId.ToString(CultureInfo.InvariantCulture)
                : "";

            return "MRS-" + DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + projectPart;
        }

        private void EnsureMaterialRequisitionSlipsTableFix()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
IF OBJECT_ID(N'dbo.MaterialRequisitionSlips', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.MaterialRequisitionSlips', N'RequisitionSlipNo') IS NULL
    BEGIN
        ALTER TABLE dbo.MaterialRequisitionSlips
        ADD RequisitionSlipNo NVARCHAR(50) NULL;
    END;

    UPDATE dbo.MaterialRequisitionSlips
    SET RequisitionSlipNo = 'MRS-' + CAST(SlipId AS VARCHAR(20))
    WHERE RequisitionSlipNo IS NULL
       OR LTRIM(RTRIM(RequisitionSlipNo)) = '';

    IF EXISTS
    (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.MaterialRequisitionSlips')
          AND name = N'RequisitionSlipNo'
          AND is_nullable = 1
    )
    BEGIN
        ALTER TABLE dbo.MaterialRequisitionSlips
        ALTER COLUMN RequisitionSlipNo NVARCHAR(50) NOT NULL;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON dc.parent_object_id = c.object_id
           AND dc.parent_column_id = c.column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.MaterialRequisitionSlips')
          AND c.name = N'RequisitionSlipNo'
    )
    BEGIN
        ALTER TABLE dbo.MaterialRequisitionSlips
        ADD CONSTRAINT DF_MaterialRequisitionSlips_RequisitionSlipNo
        DEFAULT
        (
            'MRS-' +
            REPLACE(REPLACE(REPLACE(REPLACE(CONVERT(VARCHAR(23), GETDATE(), 121), '-', ''), ':', ''), ' ', ''), '.', '')
        )
        FOR RequisitionSlipNo;
    END;
END;

IF OBJECT_ID(N'dbo.RequisitionSlipDetails', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.RequisitionSlipDetails', N'SNo') IS NULL
    BEGIN
        ALTER TABLE dbo.RequisitionSlipDetails
        ADD SNo INT NULL;
    END;

    IF COL_LENGTH(N'dbo.RequisitionSlipDetails', N'SlipId') IS NOT NULL
       AND COL_LENGTH(N'dbo.RequisitionSlipDetails', N'SNo') IS NOT NULL
    BEGIN
        ;WITH ExistingRows AS
        (
            SELECT
                SlipId,
                SNo,
                ROW_NUMBER() OVER
                (
                    PARTITION BY SlipId
                    ORDER BY SlipId, ISNULL(SNo, 0)
                ) AS NewSNo
            FROM dbo.RequisitionSlipDetails
            WHERE SNo IS NULL OR SNo <= 0
        )
        UPDATE ExistingRows
        SET SNo = NewSNo;

        IF EXISTS
        (
            SELECT 1
            FROM sys.columns
            WHERE object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
              AND name = N'SNo'
              AND is_nullable = 1
        )
        BEGIN
            ALTER TABLE dbo.RequisitionSlipDetails
            ALTER COLUMN SNo INT NOT NULL;
        END;

        DECLARE @OldSNoDefault SYSNAME;

        SELECT @OldSNoDefault = dc.name
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON dc.parent_object_id = c.object_id
           AND dc.parent_column_id = c.column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
          AND c.name = N'SNo';

        IF @OldSNoDefault IS NOT NULL
        BEGIN
            EXEC(N'ALTER TABLE dbo.RequisitionSlipDetails DROP CONSTRAINT [' + @OldSNoDefault + N']');
        END;

        DECLARE @SequenceStart INT;

        SELECT @SequenceStart = ISNULL(MAX(SNo), 0) + 1
        FROM dbo.RequisitionSlipDetails;

        IF @SequenceStart IS NULL OR @SequenceStart < 1
            SET @SequenceStart = 1;

        IF OBJECT_ID(N'dbo.Seq_RequisitionSlipDetails_SNo', N'SO') IS NULL
        BEGIN
            DECLARE @CreateSequenceSql NVARCHAR(MAX);

            SET @CreateSequenceSql =
                N'CREATE SEQUENCE dbo.Seq_RequisitionSlipDetails_SNo AS INT START WITH ' +
                CAST(@SequenceStart AS NVARCHAR(20)) +
                N' INCREMENT BY 1;';

            EXEC(@CreateSequenceSql);
        END
        ELSE
        BEGIN
            DECLARE @AlterSequenceSql NVARCHAR(MAX);

            SET @AlterSequenceSql =
                N'ALTER SEQUENCE dbo.Seq_RequisitionSlipDetails_SNo RESTART WITH ' +
                CAST(@SequenceStart AS NVARCHAR(20)) +
                N';';

            EXEC(@AlterSequenceSql);
        END;

        IF NOT EXISTS
        (
            SELECT 1
            FROM sys.default_constraints dc
            INNER JOIN sys.columns c
                ON dc.parent_object_id = c.object_id
               AND dc.parent_column_id = c.column_id
            WHERE dc.parent_object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
              AND c.name = N'SNo'
        )
        BEGIN
            ALTER TABLE dbo.RequisitionSlipDetails
            ADD CONSTRAINT DF_RequisitionSlipDetails_SNo
            DEFAULT (NEXT VALUE FOR dbo.Seq_RequisitionSlipDetails_SNo)
            FOR SNo;
        END;
    END;

    DECLARE @RequiredQtyColumn SYSNAME;
    DECLARE @RequiredQtyDefault SYSNAME;
    DECLARE @RequiredQtySql NVARCHAR(MAX);

    SELECT TOP (1) @RequiredQtyColumn = c.name
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
      AND c.name IN
      (
          N'QuantityRequired',
          N'RequiredQuantity',
          N'RequiredQty',
          N'TotalQuantity',
          N'TotalQty'
      )
    ORDER BY CASE c.name
        WHEN N'QuantityRequired' THEN 1
        WHEN N'RequiredQuantity' THEN 2
        WHEN N'RequiredQty' THEN 3
        WHEN N'TotalQuantity' THEN 4
        ELSE 5
    END;

    IF @RequiredQtyColumn IS NOT NULL
    BEGIN
        SET @RequiredQtySql = N'UPDATE dbo.RequisitionSlipDetails SET [' + @RequiredQtyColumn + N'] = 0 WHERE [' + @RequiredQtyColumn + N'] IS NULL;';
        EXEC(@RequiredQtySql);

        SELECT @RequiredQtyDefault = dc.name
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON dc.parent_object_id = c.object_id
           AND dc.parent_column_id = c.column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
          AND c.name = @RequiredQtyColumn;

        IF @RequiredQtyDefault IS NULL
        BEGIN
            SET @RequiredQtySql =
                N'ALTER TABLE dbo.RequisitionSlipDetails ADD CONSTRAINT [DF_RequisitionSlipDetails_' +
                @RequiredQtyColumn +
                N'] DEFAULT (0) FOR [' +
                @RequiredQtyColumn +
                N'];';
            EXEC(@RequiredQtySql);
        END;
    END;

    DECLARE @IssuedQtyColumn SYSNAME;
    DECLARE @IssuedQtyDefault SYSNAME;
    DECLARE @IssuedQtySql NVARCHAR(MAX);

    SELECT TOP (1) @IssuedQtyColumn = c.name
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
      AND c.name IN
      (
          N'QuantityIssued',
          N'IssuedQuantity',
          N'IssuedQty',
          N'QtyIssued'
      )
    ORDER BY CASE c.name
        WHEN N'QuantityIssued' THEN 1
        WHEN N'IssuedQuantity' THEN 2
        WHEN N'IssuedQty' THEN 3
        ELSE 4
    END;

    IF @IssuedQtyColumn IS NOT NULL
    BEGIN
        SET @IssuedQtySql = N'UPDATE dbo.RequisitionSlipDetails SET [' + @IssuedQtyColumn + N'] = 0 WHERE [' + @IssuedQtyColumn + N'] IS NULL;';
        EXEC(@IssuedQtySql);

        SELECT @IssuedQtyDefault = dc.name
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON dc.parent_object_id = c.object_id
           AND dc.parent_column_id = c.column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.RequisitionSlipDetails')
          AND c.name = @IssuedQtyColumn;

        IF @IssuedQtyDefault IS NULL
        BEGIN
            SET @IssuedQtySql =
                N'ALTER TABLE dbo.RequisitionSlipDetails ADD CONSTRAINT [DF_RequisitionSlipDetails_' +
                @IssuedQtyColumn +
                N'] DEFAULT (0) FOR [' +
                @IssuedQtyColumn +
                N'];';
            EXEC(@IssuedQtySql);
        END;
    END;
END;
";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private decimal CommitKitQuantityFromText()
        {
            decimal value;
            string text = Convert.ToString(nudKitQty.Text);

            if (!string.IsNullOrWhiteSpace(text) &&
                (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
                 decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)))
            {
                value = ClampNumeric(value);

                if (value < nudKitQty.Minimum) value = nudKitQty.Minimum;
                if (value > nudKitQty.Maximum) value = nudKitQty.Maximum;

                nudKitQty.Value = value;
                return value;
            }

            if (nudKitQty.Value < 1)
                nudKitQty.Value = 1;

            return nudKitQty.Value;
        }

        private decimal GetKitQuantityValueWithoutThrow()
        {
            decimal value;
            string text = Convert.ToString(nudKitQty.Text);

            if (!string.IsNullOrWhiteSpace(text) &&
                (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
                 decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)))
            {
                value = ClampNumeric(value);

                if (value < nudKitQty.Minimum) value = nudKitQty.Minimum;
                if (value > nudKitQty.Maximum) value = nudKitQty.Maximum;

                return value;
            }

            return nudKitQty.Value;
        }

        private void UpdateSavedSlipDetailQuantities(int slipId, IList<RequisitionSlipLine> lines)
        {
            if (slipId <= 0 || lines == null || lines.Count == 0)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string requiredColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "QuantityRequired",
                    "RequiredQuantity",
                    "RequiredQty",
                    "TotalQuantity",
                    "TotalQty");

                string issuedColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "QuantityIssued",
                    "IssuedQuantity",
                    "IssuedQty",
                    "QtyIssued");

                string bomColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "BomQuantity",
                    "BOMQuantity",
                    "BomQty",
                    "BOMQty");

                string materialColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "MaterialDescription",
                    "ComponentName",
                    "ItemName",
                    "Description");

                string identificationColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "Identification",
                    "ItemIdentification");

                string unitColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "UnitOfMeasure",
                    "UOM",
                    "Uom",
                    "Unit");

                string remarkColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "Remark",
                    "Remarks");

                string componentIdColumn = GetExistingColumnName(con, "RequisitionSlipDetails",
                    "ComponentId");

                if (string.IsNullOrWhiteSpace(requiredColumn))
                    return;

                List<string> setParts = new List<string>();
                setParts.Add("[" + requiredColumn + "] = @QuantityRequired");

                if (!string.IsNullOrWhiteSpace(issuedColumn))
                    setParts.Add("[" + issuedColumn + "] = @QuantityIssued");

                if (!string.IsNullOrWhiteSpace(bomColumn))
                    setParts.Add("[" + bomColumn + "] = @BomQuantity");

                if (!string.IsNullOrWhiteSpace(materialColumn))
                    setParts.Add("[" + materialColumn + "] = @MaterialDescription");

                if (!string.IsNullOrWhiteSpace(identificationColumn))
                    setParts.Add("[" + identificationColumn + "] = @Identification");

                if (!string.IsNullOrWhiteSpace(unitColumn))
                    setParts.Add("[" + unitColumn + "] = @UnitOfMeasure");

                if (!string.IsNullOrWhiteSpace(remarkColumn))
                    setParts.Add("[" + remarkColumn + "] = @Remark");

                if (!string.IsNullOrWhiteSpace(componentIdColumn))
                    setParts.Add("[" + componentIdColumn + "] = @ComponentId");

                string updateSql = @"
;WITH OrderedRows AS
(
    SELECT
        *,
        ROW_NUMBER() OVER (ORDER BY SNo) AS RowNo
    FROM dbo.RequisitionSlipDetails
    WHERE SlipId = @SlipId
)
UPDATE OrderedRows
SET " + string.Join(",\n    ", setParts.ToArray()) + @"
WHERE RowNo = @RowNo;";

                int rowNo = 1;

                foreach (RequisitionSlipLine line in lines)
                {
                    if (line == null)
                        continue;

                    if (string.IsNullOrWhiteSpace(line.MaterialDescription))
                        continue;

                    using (SqlCommand cmd = new SqlCommand(updateSql, con))
                    {
                        cmd.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                        cmd.Parameters.Add("@RowNo", SqlDbType.Int).Value = rowNo;

                        SqlParameter requiredParam = cmd.Parameters.Add("@QuantityRequired", SqlDbType.Decimal);
                        requiredParam.Precision = 18;
                        requiredParam.Scale = 4;
                        requiredParam.Value = line.RequiredQuantity;

                        SqlParameter issuedParam = cmd.Parameters.Add("@QuantityIssued", SqlDbType.Decimal);
                        issuedParam.Precision = 18;
                        issuedParam.Scale = 4;
                        issuedParam.Value = line.QuantityIssued;

                        SqlParameter bomParam = cmd.Parameters.Add("@BomQuantity", SqlDbType.Decimal);
                        bomParam.Precision = 18;
                        bomParam.Scale = 4;
                        bomParam.Value = line.BomQuantity;

                        cmd.Parameters.Add("@MaterialDescription", SqlDbType.NVarChar, 500).Value = DbString(line.MaterialDescription);
                        cmd.Parameters.Add("@Identification", SqlDbType.NVarChar, 500).Value = DbNullableString(line.Identification);
                        cmd.Parameters.Add("@UnitOfMeasure", SqlDbType.NVarChar, 50).Value = DbString(string.IsNullOrWhiteSpace(line.UnitOfMeasure) ? "Pcs" : line.UnitOfMeasure);
                        cmd.Parameters.Add("@Remark", SqlDbType.NVarChar, 500).Value = DbNullableString(line.Remark);
                        cmd.Parameters.Add("@ComponentId", SqlDbType.Int).Value = line.ComponentId > 0 ? (object)line.ComponentId : DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }

                    rowNo++;
                }
            }
        }


        private void SyncProjectTotalsToMaterialRequisitionFinal(int projectId, string projectName)
        {
            if (projectId <= 0 && string.IsNullOrWhiteSpace(projectName))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                EnsureMaterialRequisitionFinalTableExists(con);

                string slipTable = string.Empty;

                if (TableExists(con, "MaterialRequisitionSlips"))
                    slipTable = "dbo.MaterialRequisitionSlips";
                else if (TableExists(con, "RequisitionSlips"))
                    slipTable = "dbo.RequisitionSlips";
                else
                    return;

                if (!TableExists(con, "RequisitionSlipDetails"))
                    return;

                string slipIdColumn = GetExistingColumnName(con, GetTableNameOnly(slipTable), "SlipId", "SlipID");
                string detailSlipIdColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "SlipId", "SlipID");

                string slipProjectIdColumn = GetExistingColumnName(con, GetTableNameOnly(slipTable), "ProjectId", "ProjectID");
                string slipProjectNameColumn = GetExistingColumnName(con, GetTableNameOnly(slipTable), "ProjectName");

                string detailComponentIdColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "ComponentId", "ComponentID");
                string detailMaterialColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "MaterialDescription", "ComponentName", "ItemName", "Description");
                string detailIdentificationColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "Identification", "ItemIdentification");
                string detailUomColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "UOM", "Uom", "UnitOfMeasure", "Unit");
                string detailRequiredColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "QuantityRequired", "RequiredQuantity", "RequiredQty", "TotalQuantity", "TotalQty");
                string detailIssuedColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "QuantityIssued", "IssuedQuantity", "IssuedQty", "QtyIssued");
                string detailRemarkColumn = GetExistingColumnName(con, "RequisitionSlipDetails", "Remark", "Remarks");

                if (string.IsNullOrWhiteSpace(slipIdColumn) ||
                    string.IsNullOrWhiteSpace(detailSlipIdColumn) ||
                    string.IsNullOrWhiteSpace(slipProjectNameColumn) ||
                    string.IsNullOrWhiteSpace(detailMaterialColumn) ||
                    string.IsNullOrWhiteSpace(detailRequiredColumn))
                {
                    throw new InvalidOperationException("Material Requisition Final sync failed because required slip/detail columns are missing.");
                }

                string projectIdSelect = string.IsNullOrWhiteSpace(slipProjectIdColumn)
                    ? "CAST(0 AS INT)"
                    : "ISNULL(s.[" + EscapeSqlName(slipProjectIdColumn) + "], 0)";

                string projectNameSelect = "s.[" + EscapeSqlName(slipProjectNameColumn) + "]";

                string componentIdSelect = string.IsNullOrWhiteSpace(detailComponentIdColumn)
                    ? "CAST(0 AS INT)"
                    : "ISNULL(d.[" + EscapeSqlName(detailComponentIdColumn) + "], 0)";

                string materialSelect = "d.[" + EscapeSqlName(detailMaterialColumn) + "]";

                string identificationSelect = string.IsNullOrWhiteSpace(detailIdentificationColumn)
                    ? "CAST('' AS NVARCHAR(300))"
                    : "ISNULL(d.[" + EscapeSqlName(detailIdentificationColumn) + "], '')";

                string uomSelect = string.IsNullOrWhiteSpace(detailUomColumn)
                    ? "CAST('Pcs' AS NVARCHAR(50))"
                    : "ISNULL(d.[" + EscapeSqlName(detailUomColumn) + "], 'Pcs')";

                string issuedSelect = string.IsNullOrWhiteSpace(detailIssuedColumn)
                    ? "CAST(0 AS DECIMAL(18,4))"
                    : "CONVERT(DECIMAL(18,4), ISNULL(d.[" + EscapeSqlName(detailIssuedColumn) + "], 0))";

                string remarkSelect = string.IsNullOrWhiteSpace(detailRemarkColumn)
                    ? "CAST(NULL AS NVARCHAR(500))"
                    : "d.[" + EscapeSqlName(detailRemarkColumn) + "]";

                List<string> groupByParts = new List<string>();

                groupByParts.Add(projectIdSelect);
                groupByParts.Add(projectNameSelect);
                groupByParts.Add(componentIdSelect);
                groupByParts.Add(materialSelect);
                groupByParts.Add(identificationSelect);
                groupByParts.Add(uomSelect);

                string projectFilter;

                if (!string.IsNullOrWhiteSpace(slipProjectIdColumn))
                {
                    projectFilter = "ISNULL(s.[" + EscapeSqlName(slipProjectIdColumn) + "], 0) = @ProjectId";
                }
                else
                {
                    projectFilter = "s.[" + EscapeSqlName(slipProjectNameColumn) + "] = @ProjectName";
                }

                string sql = @"
SET XACT_ABORT ON;

BEGIN TRANSACTION;

CREATE TABLE #SourceFinal
(
    ProjectId INT NULL,
    ProjectName NVARCHAR(200) NULL,
    ComponentId INT NULL,
    MaterialDescription NVARCHAR(500) NULL,
    Identification NVARCHAR(300) NULL,
    Uom NVARCHAR(50) NULL,
    TotalRequired DECIMAL(18,4) NOT NULL,
    SlipIssued DECIMAL(18,4) NOT NULL,
    Remarks NVARCHAR(500) NULL
);

INSERT INTO #SourceFinal
(
    ProjectId,
    ProjectName,
    ComponentId,
    MaterialDescription,
    Identification,
    Uom,
    TotalRequired,
    SlipIssued,
    Remarks
)
SELECT
    " + projectIdSelect + @" AS ProjectId,
    " + projectNameSelect + @" AS ProjectName,
    " + componentIdSelect + @" AS ComponentId,
    " + materialSelect + @" AS MaterialDescription,
    " + identificationSelect + @" AS Identification,
    " + uomSelect + @" AS Uom,
    SUM(CONVERT(DECIMAL(18,4), ISNULL(d.[" + EscapeSqlName(detailRequiredColumn) + @"], 0))) AS TotalRequired,
    SUM(" + issuedSelect + @") AS SlipIssued,
    MAX(" + remarkSelect + @") AS Remarks
FROM " + slipTable + @" s
INNER JOIN dbo.RequisitionSlipDetails d
    ON s.[" + EscapeSqlName(slipIdColumn) + @"] = d.[" + EscapeSqlName(detailSlipIdColumn) + @"]
WHERE
    " + projectFilter + @"
    AND " + projectNameSelect + @" IS NOT NULL
    AND LTRIM(RTRIM(CONVERT(NVARCHAR(200), " + projectNameSelect + @"))) <> ''
    AND " + materialSelect + @" IS NOT NULL
    AND LTRIM(RTRIM(CONVERT(NVARCHAR(500), " + materialSelect + @"))) <> ''
GROUP BY
    " + string.Join(",\n    ", groupByParts.ToArray()) + @";

CREATE TABLE #OldIssued
(
    ComponentId INT NOT NULL,
    MaterialDescription NVARCHAR(500) NOT NULL,
    Identification NVARCHAR(300) NOT NULL,
    Uom NVARCHAR(50) NOT NULL,
    TotalIssued DECIMAL(18,4) NOT NULL,
    Remarks NVARCHAR(500) NULL
);

INSERT INTO #OldIssued
(
    ComponentId,
    MaterialDescription,
    Identification,
    Uom,
    TotalIssued,
    Remarks
)
SELECT
    ISNULL(ComponentId, 0) AS ComponentId,
    ISNULL(MaterialDescription, '') AS MaterialDescription,
    ISNULL(Identification, '') AS Identification,
    ISNULL(Uom, '') AS Uom,
    MAX(ISNULL(TotalIssued, 0)) AS TotalIssued,
    MAX(Remarks) AS Remarks
FROM dbo.MaterialRequisitionFinal
WHERE
    (
        (@ProjectId > 0 AND ISNULL(ProjectId, 0) = @ProjectId)
        OR
        (@ProjectId <= 0 AND ProjectName = @ProjectName)
        OR
        (ProjectName = @ProjectName)
    )
GROUP BY
    ISNULL(ComponentId, 0),
    ISNULL(MaterialDescription, ''),
    ISNULL(Identification, ''),
    ISNULL(Uom, '');

DELETE FROM dbo.MaterialRequisitionFinal
WHERE
    (
        (@ProjectId > 0 AND ISNULL(ProjectId, 0) = @ProjectId)
        OR
        (@ProjectId <= 0 AND ProjectName = @ProjectName)
        OR
        (ProjectName = @ProjectName)
    );

INSERT INTO dbo.MaterialRequisitionFinal
(
    ProjectId,
    ProjectName,
    ComponentId,
    MaterialDescription,
    Identification,
    Uom,
    TotalRequired,
    TotalIssued,
    Balance,
    Remarks,
    IsFinalSaved,
    CreatedDate,
    ModifiedDate
)
SELECT
    s.ProjectId,
    s.ProjectName,
    NULLIF(s.ComponentId, 0) AS ComponentId,
    s.MaterialDescription,
    s.Identification,
    s.Uom,
    s.TotalRequired,
    ISNULL(i.TotalIssued, s.SlipIssued) AS TotalIssued,
    s.TotalRequired - ISNULL(i.TotalIssued, s.SlipIssued) AS Balance,
    CASE
        WHEN i.Remarks IS NOT NULL AND LTRIM(RTRIM(i.Remarks)) <> '' THEN i.Remarks
        ELSE s.Remarks
    END AS Remarks,
    1,
    GETDATE(),
    GETDATE()
FROM #SourceFinal s
LEFT JOIN #OldIssued i
    ON i.ComponentId = ISNULL(s.ComponentId, 0)
   AND i.MaterialDescription = ISNULL(s.MaterialDescription, '')
   AND i.Identification = ISNULL(s.Identification, '')
   AND i.Uom = ISNULL(s.Uom, '');

COMMIT TRANSACTION;";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                    cmd.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 200).Value = DbNullableString(projectName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void EnsureMaterialRequisitionFinalTableExists(SqlConnection con)
        {
            string sql = @"
IF OBJECT_ID(N'dbo.MaterialRequisitionFinal', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaterialRequisitionFinal
    (
        FinalId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MaterialRequisitionFinal PRIMARY KEY,
        ProjectId INT NULL,
        ProjectName NVARCHAR(200) NULL,
        ComponentId INT NULL,
        MaterialDescription NVARCHAR(500) NULL,
        Identification NVARCHAR(300) NULL,
        Uom NVARCHAR(50) NULL,
        TotalRequired DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_TotalRequired DEFAULT (0),
        TotalIssued DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_TotalIssued DEFAULT (0),
        Balance DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_Balance DEFAULT (0),
        Remarks NVARCHAR(500) NULL,
        IsFinalSaved BIT NOT NULL CONSTRAINT DF_MRF_IsFinalSaved DEFAULT (0),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_MRF_CreatedDate DEFAULT (GETDATE()),
        ModifiedDate DATETIME NULL
    );
END;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'ProjectId') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ProjectId INT NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'ProjectName') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ProjectName NVARCHAR(200) NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'ComponentId') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ComponentId INT NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'MaterialDescription') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD MaterialDescription NVARCHAR(500) NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'Identification') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Identification NVARCHAR(300) NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'Uom') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Uom NVARCHAR(50) NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'TotalRequired') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD TotalRequired DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_TotalRequired_Auto DEFAULT (0) WITH VALUES;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'TotalIssued') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD TotalIssued DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_TotalIssued_Auto DEFAULT (0) WITH VALUES;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'Balance') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Balance DECIMAL(18,4) NOT NULL CONSTRAINT DF_MRF_Balance_Auto DEFAULT (0) WITH VALUES;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'Remarks') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Remarks NVARCHAR(500) NULL;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'IsFinalSaved') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD IsFinalSaved BIT NOT NULL CONSTRAINT DF_MRF_IsFinalSaved_Auto DEFAULT (0) WITH VALUES;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'CreatedDate') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD CreatedDate DATETIME NOT NULL CONSTRAINT DF_MRF_CreatedDate_Auto DEFAULT (GETDATE()) WITH VALUES;

IF COL_LENGTH(N'dbo.MaterialRequisitionFinal', N'ModifiedDate') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ModifiedDate DATETIME NULL;
";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static bool TableExists(SqlConnection con, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName;", con))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static string GetTableNameOnly(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return string.Empty;

            int index = fullName.LastIndexOf('.');
            return index >= 0 ? fullName.Substring(index + 1) : fullName;
        }

        private static string EscapeSqlName(string value)
        {
            return (value ?? string.Empty).Replace("]", "]]");
        }

        private static string GetExistingColumnName(SqlConnection con, string tableName, params string[] possibleColumnNames)
        {
            if (possibleColumnNames == null || possibleColumnNames.Length == 0)
                return string.Empty;

            using (SqlCommand cmd = new SqlCommand(@"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName;", con))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;

                HashSet<string> existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        existingColumns.Add(Convert.ToString(reader["COLUMN_NAME"]));
                }

                foreach (string columnName in possibleColumnNames)
                {
                    if (existingColumns.Contains(columnName))
                        return columnName;
                }
            }

            return string.Empty;
        }

        private static object DbNullableString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            return value.Trim();
        }

        private static object DbString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "N/A";

            return value.Trim();
        }

        private void EnsureProjectLoaded()
        {
            if (currentProjectId <= 0)
                throw new InvalidOperationException("Please recall a Mechanical BOM project first.");
        }

        private static int ReadIntOrDefault(object value, int defaultValue)
        {
            if (value == null || value == DBNull.Value)
                return defaultValue;

            int result;

            if (int.TryParse(Convert.ToString(value), NumberStyles.Integer, CultureInfo.CurrentCulture, out result))
                return result;

            if (int.TryParse(Convert.ToString(value), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                return result;

            return defaultValue;
        }

        private static decimal ReadPositiveDecimal(object value, string columnName, int rowIndex)
        {
            decimal result;

            if (!decimal.TryParse(Convert.ToString(value), NumberStyles.Number, CultureInfo.CurrentCulture, out result) &&
                !decimal.TryParse(Convert.ToString(value), NumberStyles.Number, CultureInfo.InvariantCulture, out result))
            {
                throw new InvalidOperationException(columnName + " on row " + (rowIndex + 1) + " is invalid.");
            }

            if (result <= 0)
                throw new InvalidOperationException(columnName + " on row " + (rowIndex + 1) + " must be greater than zero.");

            return result;
        }

        private static decimal ReadNonNegativeDecimal(object value, string columnName, int rowIndex)
        {
            decimal result;

            if (!decimal.TryParse(Convert.ToString(value), NumberStyles.Number, CultureInfo.CurrentCulture, out result) &&
                !decimal.TryParse(Convert.ToString(value), NumberStyles.Number, CultureInfo.InvariantCulture, out result))
            {
                throw new InvalidOperationException(columnName + " on row " + (rowIndex + 1) + " is invalid.");
            }

            if (result < 0)
                throw new InvalidOperationException(columnName + " on row " + (rowIndex + 1) + " cannot be negative.");

            return result;
        }

        private static decimal ReadNonNegativeDecimalOrZero(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            string text = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(text))
                return 0;

            decimal result;

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out result) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
            {
                return result < 0 ? 0 : result;
            }

            return 0;
        }

        private static decimal ClampNumeric(decimal value)
        {
            if (value < 1) return 1;
            if (value > 1000000000) return 1000000000;
            return value;
        }

        private static string SanitizeFileName(string value)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string((value ?? "Document").Select(character => invalid.Contains(character) ? '_' : character).ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? "Document" : cleaned.Trim();
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }

        private void RunAction(Action action)
        {
            try
            {
                UseWaitCursor = true;
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Material Requisition Slip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }
}