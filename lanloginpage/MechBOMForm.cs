using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class MechBOMForm : Form
    {
        private readonly DatabaseHelper database = new DatabaseHelper();

        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Trusted_Connection=True;Connect Timeout=30;";

        // SMTP sender credentials are loaded from environment variables/appSettings.
        private static string SmtpEmail { get { return SecureAppConfig.SmtpEmail; } }
        private static string GmailAppPassword { get { return SecureAppConfig.SmtpPassword; } }

        private int currentProjectId;
        private string currentProjectName = string.Empty;
        private string currentMeterLineName = string.Empty;
        private DateTime currentProjectCreatedAt = DateTime.Now;

        private bool formLoaded;
        private DataTable meterTypesTable = new DataTable();
        private DataTable componentCatalog = new DataTable();

        public MechBOMForm()
        {
            InitializeComponent();
        }

        private void MechBOMForm_Load(object sender, EventArgs e)
        {
        }

        private void MechBOMForm_Shown(object sender, EventArgs e)
        {
            if (formLoaded) return;

            RunUiAction(delegate
            {
                LoadMeterTypesForLookupOnly();
                LoadComponentCatalog();
                LoadAllComponentsIntoBomGrid();
                formLoaded = true;
                txtProjectName.Focus();
            });
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            currentProjectId = 0;
            currentProjectName = string.Empty;
            currentMeterLineName = string.Empty;
            currentProjectCreatedAt = DateTime.Now;

            txtProjectName.Clear();
            txtMeterLine.Clear();
            txtSearch.Clear();

            LoadComponentCatalog();
            LoadAllComponentsIntoBomGrid();
            ClearComponentEntry();

            lblActiveWorkspace.Text = "ACTIVE WORKSPACE: NO PROJECT TARGET";
            txtProjectName.Focus();
        }

        private void btnInitializeRecallProject_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                var projectName = RequireProjectName();
                var meterLineName = RequireMeterLineName();

                var existing = database.GetProjectByName(projectName);

                if (existing != null)
                {
                    LoadProject(existing);

                    if (string.IsNullOrWhiteSpace(txtMeterLine.Text))
                        txtMeterLine.Text = meterLineName;

                    currentMeterLineName = txtMeterLine.Text.Trim();

                    MessageBox.Show(this, "Project recalled successfully.", "Mechanical BOM",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var created = CreateProjectWithManualMeterLine(projectName, meterLineName);

                LoadProject(created);
                txtMeterLine.Text = meterLineName;
                currentMeterLineName = meterLineName;

                MessageBox.Show(this,
                    "Project initialized successfully. All master components are loaded in the grid; select required components and save.",
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            });
        }

        private void btnRecall_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                var projectName = RequireProjectName();
                var project = FindProjectForRecall(projectName);

                if (project == null)
                {
                    MessageBox.Show(this,
                        "No project found with this name. Please check the project name and try again.",
                        "Mechanical BOM",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                LoadProject(project);

                MessageBox.Show(this,
                    "Project recalled successfully. Saved components are selected in the grid.",
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();

            try
            {
                LoadComponentCatalog();

                if (searchText.Length == 0) return;

                var component = database.FindFirstComponent(searchText);
                if (component == null) return;

                txtPartName.Text = component.PartNo;
                txtIdentification.Text = component.Description;
                txtRemark.Text = component.MaterialSpec;
            }
            catch
            {
            }
        }

        private void btnSavePartGlobally_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                var partNo = RequirePartName();

                database.SaveComponent(partNo, txtIdentification.Text, txtRemark.Text, "Pcs");

                MessageBox.Show(this, "Component saved globally.", "Mechanical BOM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadComponentCatalog();
            });
        }

        private void btnAddComponentToBom_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                EnsureActiveProject();

                var partNo = RequirePartName();

                var component = database.SaveComponent(
                    partNo,
                    txtIdentification.Text,
                    txtRemark.Text,
                    "Pcs");

                var quantity = nudQuantity.Value;

                database.AddOrUpdateProjectItem(currentProjectId, component.ComponentId, quantity);

                var existingRow = dgvBom.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(row =>
                        Convert.ToInt32(row.Cells[colComponentId.Name].Value ?? 0) == component.ComponentId);

                if (existingRow != null)
                {
                    existingRow.Cells[colSelect.Name].Value = true;
                    existingRow.Cells[colPartName.Name].Value = component.PartNo;
                    existingRow.Cells[colIdentification.Name].Value = component.Description;
                    existingRow.Cells[colQuantity.Name].Value = quantity;
                    existingRow.Cells[colRemark.Name].Value = component.MaterialSpec;
                    existingRow.Cells[colUom.Name].Value = component.UnitOfMeasure;
                    existingRow.Selected = true;
                }
                else
                {
                    AddGridRow(new BomGridItem
                    {
                        IsSelected = true,
                        ComponentId = component.ComponentId,
                        PartNo = component.PartNo,
                        Description = component.Description,
                        Quantity = quantity,
                        MaterialSpec = component.MaterialSpec,
                        UnitOfMeasure = component.UnitOfMeasure
                    });
                }

                RenumberRows();
                ClearComponentEntry();
                txtSearch.Clear();
                LoadComponentCatalog();
            });
        }

        private void btnSimpleSave_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                SaveDraft();

                MessageBox.Show(this, "BOM saved successfully.", "Mechanical BOM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnFinalSave_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                SaveDraft();

                var selectedRows = ReadGridItems(true);

                if (selectedRows.Count == 0)
                    throw new InvalidOperationException("Select at least one BOM row before final save.");

                var meterLineName = RequireMeterLineName();

                var outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FinalBomFiles");

                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string defaultFileName = SanitizeFileName(currentProjectName) +
                                         "_MechanicalBOM_" +
                                         DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);

                string customFileName = InputBox.Show(
                    this,
                    "Rename Final BOM File",
                    "Enter file name before final save:",
                    defaultFileName);

                if (string.IsNullOrWhiteSpace(customFileName))
                    return;

                customFileName = SanitizeFileName(customFileName);

                if (!customFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    customFileName += ".pdf";

                var outputPath = Path.Combine(outputDirectory, customFileName);

                if (File.Exists(outputPath))
                {
                    MessageBox.Show(
                        this,
                        "A file with this name already exists. Please choose a different name.",
                        "Duplicate File Name",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                PdfExportHelper.ExportMechanicalBom(
                    outputPath,
                    currentProjectName,
                    meterLineName,
                    DateTime.Now,
                    selectedRows);

                database.ArchiveSelectedRows(currentProjectId, currentProjectName, selectedRows);

                database.RegisterFinalFile(
                    Path.GetFileName(outputPath),
                    currentProjectName,
                    "Mechanical BOM",
                    outputPath,
                    currentProjectId,
                    "Mechanical BOM final save");

                MessageBox.Show(
                    this,
                    "Final BOM saved successfully with file name:\n\n" + Path.GetFileName(outputPath),
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            });
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            RunUiAction(delegate
            {
                EnsureActiveProjectOrCreateFromManualInput();

                var selectedRows = ReadGridItems(true);

                if (selectedRows.Count == 0)
                    throw new InvalidOperationException("Select at least one BOM row before downloading.");

                database.SaveDraft(currentProjectId, selectedRows);

                var meterLineName = RequireMeterLineName();

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Title = "Save Mechanical BOM PDF";
                    dialog.Filter = "PDF document (*.pdf)|*.pdf";
                    dialog.AddExtension = true;
                    dialog.DefaultExt = "pdf";
                    dialog.FileName = SanitizeFileName(currentProjectName) +
                                      "_MechanicalBOM_" +
                                      DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) +
                                      ".pdf";

                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;

                    PdfExportHelper.ExportMechanicalBom(
                        dialog.FileName,
                        currentProjectName,
                        meterLineName,
                        DateTime.Now,
                        selectedRows);
                }

                MessageBox.Show(this, "PDF downloaded successfully.", "Mechanical BOM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            if (dgvBom == null) return;

            dgvBom.EndEdit();

            RunUiAction(delegate
            {
                EnsureActiveProjectOrCreateFromManualInput();

                var selectedRows = ReadGridItems(true);

                if (selectedRows.Count == 0)
                    throw new InvalidOperationException("Select at least one component before mailing.");

                database.SaveDraft(currentProjectId, selectedRows);

                EnsureEmailSettingsTableExists();

                string appPassword = GmailAppPassword;

                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(
                        this,
                        SecureAppConfig.MissingSmtpMessage,
                        "SMTP Settings Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (SmtpClient smtpClient = new SmtpClient(SecureAppConfig.SmtpHost, SecureAppConfig.SmtpPort))
                {
                    smtpClient.EnableSsl = SecureAppConfig.SmtpEnableSsl;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.Timeout = 60000;
                    smtpClient.Credentials = new NetworkCredential(SmtpEmail, appPassword);

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SmtpEmail, "LAN Engineering & Technologies");
                        mail.Subject = "LAN Mechanical BOM - " + DateTime.Now.ToString("dd-MMM-yyyy");
                        mail.IsBodyHtml = true;
                        mail.BodyEncoding = Encoding.UTF8;
                        mail.SubjectEncoding = Encoding.UTF8;
                        mail.Body = GenerateHtmlContentFromGrid();

                        int activeReceiversCount = AddActiveReceiversToMail(mail);

                        if (activeReceiversCount == 0)
                        {
                            MessageBox.Show(
                                this,
                                "The receiver directory table in your database is empty.\nGo to the Email Admin Panel to configure receivers first.",
                                "Mailing Halted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        smtpClient.Send(mail);

                        MessageBox.Show(
                            this,
                            "Mechanical BOM successfully dispatched to all " + activeReceiversCount + " active target(s)!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            });
        }

        private string GenerateHtmlContentFromGrid()
        {
            string projectName = txtProjectName.Text.Trim();
            string meterLine = txtMeterLine.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectName))
                projectName = "Not Specified";

            if (string.IsNullOrWhiteSpace(meterLine))
                meterLine = "Not Specified";

            StringBuilder html = new StringBuilder();

            html.Append("<html><body style='font-family:Segoe UI, Arial;'>");
            html.Append("<h2 style='color:#1C3048;'>LAN Technologies - Mechanical BOM</h2>");
            html.Append("<p><b>Project Name:</b> " + HtmlEncode(projectName) + "</p>");
            html.Append("<p><b>Meter Line:</b> " + HtmlEncode(meterLine) + "</p>");
            html.Append("<p><b>Date:</b> " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "</p>");

            html.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>");
            html.Append("<tr style='background-color:#2C4B6C;color:white;'>");
            html.Append("<th>S.N</th>");
            html.Append("<th>Part Name</th>");
            html.Append("<th>Identification</th>");
            html.Append("<th>Quantity</th>");
            html.Append("<th>Remark</th>");
            html.Append("</tr>");

            int sn = 1;

            foreach (DataGridViewRow row in dgvBom.Rows)
            {
                if (row.IsNewRow) continue;

                bool isSelected = Convert.ToBoolean(row.Cells[colSelect.Name].Value ?? false);
                if (!isSelected) continue;

                string partName = Convert.ToString(row.Cells[colPartName.Name].Value);

                if (string.IsNullOrWhiteSpace(partName)) continue;

                string identification = Convert.ToString(row.Cells[colIdentification.Name].Value);
                string quantity = Convert.ToString(row.Cells[colQuantity.Name].Value);
                string remark = Convert.ToString(row.Cells[colRemark.Name].Value);

                html.Append("<tr>");
                html.Append("<td>" + sn + "</td>");
                html.Append("<td>" + HtmlEncode(partName) + "</td>");
                html.Append("<td>" + HtmlEncode(identification) + "</td>");
                html.Append("<td>" + HtmlEncode(quantity) + "</td>");
                html.Append("<td>" + HtmlEncode(remark) + "</td>");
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
            if (value == null)
                return string.Empty;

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

            if (admindash != null)
                admindash.Show();
            else
                new admindashboard().Show();

            this.Hide();
        }

        private void lstComponents_SelectedIndexChanged(object sender, EventArgs e)
        {
            var view = lstComponents.SelectedItem as DataRowView;

            if (view == null) return;

            txtPartName.Text = Convert.ToString(view.Row["PartNo"]) ?? string.Empty;
            txtIdentification.Text = Convert.ToString(view.Row["Description"]) ?? string.Empty;
            txtRemark.Text = Convert.ToString(view.Row["MaterialSpec"]) ?? string.Empty;
        }

        private void dgvBom_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvBom.Columns[e.ColumnIndex].Name != colQuantity.Name)
                return;

            decimal quantity;

            if (!TryReadPositiveDecimal(e.FormattedValue, out quantity))
            {
                e.Cancel = true;

                MessageBox.Show(this, "Quantity must be a whole number greater than zero.",
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvBom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dgvBom.Rows[e.RowIndex].ErrorText = string.Empty;
        }

        private void dgvBom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBom.IsCurrentCellDirty &&
                dgvBom.CurrentCell != null &&
                dgvBom.CurrentCell.OwningColumn.Name == colSelect.Name)
            {
                dgvBom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvBom_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void dgvBom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || dgvBom.SelectedRows.Count == 0)
                return;

            if (MessageBox.Show(this,
                    "Remove the selected BOM row(s)? Changes are written to the database on Simple or Final Save.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var rows = dgvBom.SelectedRows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .OrderByDescending(row => row.Index)
                .ToList();

            foreach (var row in rows)
                dgvBom.Rows.Remove(row);

            RenumberRows();

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void dgvBom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private ProjectInfo FindProjectForRecall(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return null;

            projectName = projectName.Trim();

            var project = database.GetProjectByName(projectName);
            if (project != null)
                return project;

            // Fallback search fixes recall when spacing/case or repository lookup is too strict.
            return FindProjectByNameDirectly(projectName);
        }

        private ProjectInfo FindProjectByNameDirectly(string projectName)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string[] possibleTables =
                {
                    "BOMProjects",
                    "MechanicalBOMProjects",
                    "Projects"
                };

                foreach (string tableName in possibleTables)
                {
                    if (!TableExists(conn, tableName))
                        continue;

                    string idColumn = FirstExistingColumn(conn, tableName, "ProjectId", "ProjectID", "Id", "ID");
                    string nameColumn = FirstExistingColumn(conn, tableName, "ProjectName", "Name");

                    if (string.IsNullOrWhiteSpace(idColumn) || string.IsNullOrWhiteSpace(nameColumn))
                        continue;

                    string meterColumn = FirstExistingColumn(conn, tableName, "MeterTypeId", "MeterTypeID", "MeterLineId", "MeterLineID");
                    string createdColumn = FirstExistingColumn(conn, tableName, "CreatedAt", "CreatedDate", "CreatedOn");

                    string safeTable = "dbo." + QuoteSqlName(tableName);
                    string safeId = QuoteSqlName(idColumn);
                    string safeName = QuoteSqlName(nameColumn);
                    string safeMeter = string.IsNullOrWhiteSpace(meterColumn) ? "CAST(0 AS INT)" : QuoteSqlName(meterColumn);
                    string safeCreated = string.IsNullOrWhiteSpace(createdColumn) ? "GETDATE()" : QuoteSqlName(createdColumn);

                    string sql = @"
SELECT TOP 1
    " + safeId + @" AS ProjectId,
    " + safeName + @" AS ProjectName,
    " + safeMeter + @" AS MeterTypeId,
    " + safeCreated + @" AS CreatedAt
FROM " + safeTable + @"
WHERE LTRIM(RTRIM(" + safeName + @")) COLLATE SQL_Latin1_General_CP1_CI_AS = @ProjectName
ORDER BY " + safeId + @" DESC";

                    ProjectInfo exactProject = ReadProjectInfo(conn, sql, projectName, null);
                    if (exactProject != null)
                        return exactProject;

                    string likeSql = @"
SELECT TOP 1
    " + safeId + @" AS ProjectId,
    " + safeName + @" AS ProjectName,
    " + safeMeter + @" AS MeterTypeId,
    " + safeCreated + @" AS CreatedAt
FROM " + safeTable + @"
WHERE " + safeName + @" COLLATE SQL_Latin1_General_CP1_CI_AS LIKE @LikeProjectName
ORDER BY " + safeId + @" DESC";

                    ProjectInfo likeProject = ReadProjectInfo(conn, likeSql, null, "%" + projectName + "%");
                    if (likeProject != null)
                        return likeProject;
                }
            }

            return null;
        }

        private ProjectInfo ReadProjectInfo(SqlConnection conn, string sql, string exactName, string likeName)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (exactName != null)
                    cmd.Parameters.AddWithValue("@ProjectName", exactName);

                if (likeName != null)
                    cmd.Parameters.AddWithValue("@LikeProjectName", likeName);

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    ProjectInfo project = new ProjectInfo();
                    project.ProjectId = Convert.ToInt32(reader["ProjectId"]);
                    project.ProjectName = Convert.ToString(reader["ProjectName"]) ?? string.Empty;

                    int meterTypeId;
                    if (int.TryParse(Convert.ToString(reader["MeterTypeId"]), out meterTypeId))
                        project.MeterTypeId = meterTypeId;

                    DateTime createdAt;
                    if (DateTime.TryParse(Convert.ToString(reader["CreatedAt"]), out createdAt))
                        project.CreatedAt = createdAt;
                    else
                        project.CreatedAt = DateTime.Now;

                    return project;
                }
            }
        }

        private bool TableExists(SqlConnection conn, string tableName)
        {
            using (var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName", conn))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private string FirstExistingColumn(SqlConnection conn, string tableName, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (ColumnExists(conn, tableName, columnName))
                    return columnName;
            }

            return string.Empty;
        }

        private string QuoteSqlName(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        private void LoadProject(ProjectInfo project)
        {
            currentProjectId = project.ProjectId;
            currentProjectName = project.ProjectName;
            currentProjectCreatedAt = project.CreatedAt;

            txtProjectName.Text = project.ProjectName;

            var meterLineName = GetMeterLineNameById(project.MeterTypeId);

            if (string.IsNullOrWhiteSpace(meterLineName))
                meterLineName = GetStoredMeterLineText(project.ProjectId, project.ProjectName);

            if (string.IsNullOrWhiteSpace(meterLineName))
                meterLineName = txtMeterLine.Text.Trim();

            txtMeterLine.Text = meterLineName;
            currentMeterLineName = meterLineName;

            LoadComponentCatalog();
            LoadAllComponentsIntoBomGrid(database.GetProjectItems(project.ProjectId));

            lblActiveWorkspace.Text = "ACTIVE WORKSPACE: " + project.ProjectName.ToUpperInvariant();
        }

        private string GetStoredMeterLineText(int projectId, string projectName)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string[] possibleTables =
                {
                    "BOMProjects",
                    "MechanicalBOMProjects",
                    "Projects"
                };

                foreach (string tableName in possibleTables)
                {
                    if (!TableExists(conn, tableName))
                        continue;

                    string idColumn = FirstExistingColumn(conn, tableName, "ProjectId", "ProjectID", "Id", "ID");
                    string nameColumn = FirstExistingColumn(conn, tableName, "ProjectName", "Name");
                    string meterTextColumn = FirstExistingColumn(conn, tableName, "MeterLine", "MeterLineName", "MeterType", "MeterTypeName", "DisplayName");

                    if (string.IsNullOrWhiteSpace(meterTextColumn))
                        continue;

                    string whereClause;
                    if (!string.IsNullOrWhiteSpace(idColumn) && projectId > 0)
                        whereClause = QuoteSqlName(idColumn) + " = @ProjectId";
                    else if (!string.IsNullOrWhiteSpace(nameColumn))
                        whereClause = "LTRIM(RTRIM(" + QuoteSqlName(nameColumn) + ")) = @ProjectName";
                    else
                        continue;

                    string sql = "SELECT TOP 1 " + QuoteSqlName(meterTextColumn) + " FROM dbo." +
                                 QuoteSqlName(tableName) + " WHERE " + whereClause;

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        if (whereClause.Contains("@ProjectId"))
                            cmd.Parameters.AddWithValue("@ProjectId", projectId);
                        else
                            cmd.Parameters.AddWithValue("@ProjectName", projectName ?? string.Empty);

                        object value = cmd.ExecuteScalar();
                        string text = value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);

                        if (!string.IsNullOrWhiteSpace(text))
                            return text.Trim();
                    }
                }
            }

            return string.Empty;
        }

        private void LoadMeterTypesForLookupOnly()
        {
            meterTypesTable = database.GetMeterTypes();

            if (meterTypesTable == null)
                meterTypesTable = new DataTable();
        }

        private void LoadComponentCatalog()
        {
            componentCatalog = database.SearchComponents(txtSearch.Text);

            lstComponents.DisplayMember = "PartNo";
            lstComponents.ValueMember = "ComponentId";
            lstComponents.DataSource = componentCatalog;
            lstComponents.ClearSelected();
        }

        private void LoadAllComponentsIntoBomGrid()
        {
            LoadAllComponentsIntoBomGrid(new List<BomGridItem>());
        }

        private void LoadAllComponentsIntoBomGrid(IEnumerable<BomGridItem> savedProjectItems)
        {
            if (dgvBom == null) return;

            if (componentCatalog == null)
                componentCatalog = new DataTable();

            var savedLookup = new Dictionary<int, BomGridItem>();

            if (savedProjectItems != null)
            {
                foreach (var item in savedProjectItems)
                {
                    if (item.ComponentId > 0 && !savedLookup.ContainsKey(item.ComponentId))
                        savedLookup.Add(item.ComponentId, item);
                }
            }

            dgvBom.Rows.Clear();

            var addedIds = new HashSet<int>();

            foreach (DataRow row in componentCatalog.Rows)
            {
                int componentId = ReadIntColumn(row, "ComponentId", "ComponentID", "Id");

                if (componentId <= 0)
                    continue;

                BomGridItem saved;
                bool hasSaved = savedLookup.TryGetValue(componentId, out saved);

                AddGridRow(new BomGridItem
                {
                    IsSelected = hasSaved,
                    ComponentId = componentId,
                    PartNo = hasSaved ? saved.PartNo : ReadStringColumn(row, "PartNo", "PartName", "ComponentCode", "ComponentName"),
                    Description = hasSaved ? saved.Description : ReadStringColumn(row, "Description", "Identification", "ComponentDescription"),
                    Quantity = hasSaved ? saved.Quantity : 1,
                    MaterialSpec = hasSaved ? saved.MaterialSpec : ReadStringColumn(row, "MaterialSpec", "Remark", "Remarks", "Material"),
                    UnitOfMeasure = hasSaved ? saved.UnitOfMeasure : ReadStringColumn(row, "UnitOfMeasure", "UOM", "Unit")
                });

                addedIds.Add(componentId);
            }

            if (savedProjectItems != null)
            {
                foreach (var item in savedProjectItems)
                {
                    if (item.ComponentId > 0 && !addedIds.Contains(item.ComponentId))
                    {
                        item.IsSelected = true;
                        AddGridRow(item);
                    }
                }
            }

            RenumberRows();
        }

        private static int ReadIntColumn(DataRow row, params string[] columnNames)
        {
            string text = ReadStringColumn(row, columnNames);
            int value;
            return int.TryParse(text, out value) ? value : 0;
        }

        private static string ReadStringColumn(DataRow row, params string[] columnNames)
        {
            if (row == null || row.Table == null)
                return string.Empty;

            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName))
                {
                    object value = row[columnName];
                    return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
                }
            }

            return string.Empty;
        }

        private void AddGridRow(BomGridItem item)
        {
            dgvBom.Rows.Add(
                item.IsSelected,
                item.SerialNumber,
                item.PartNo,
                item.Description,
                item.Quantity,
                item.MaterialSpec,
                item.ComponentId,
                string.IsNullOrWhiteSpace(item.UnitOfMeasure) ? "Pcs" : item.UnitOfMeasure);
        }

        private void SaveDraft()
        {
            EnsureActiveProjectOrCreateFromManualInput();
            dgvBom.EndEdit();

            var rows = ReadGridItems(true);

            if (rows.Count == 0)
                throw new InvalidOperationException("Please select at least one component before saving the BOM.");

            database.SaveDraft(currentProjectId, rows);
        }

        private List<BomGridItem> ReadGridItems(bool selectedOnly)
        {
            dgvBom.EndEdit();

            var items = new List<BomGridItem>();

            foreach (DataGridViewRow row in dgvBom.Rows)
            {
                if (row.IsNewRow) continue;

                var isSelected = Convert.ToBoolean(row.Cells[colSelect.Name].Value ?? false);

                if (selectedOnly && !isSelected) continue;

                decimal quantity;

                if (!TryReadPositiveDecimal(row.Cells[colQuantity.Name].Value, out quantity))
                    throw new InvalidOperationException("Quantity on BOM row " + (row.Index + 1) +
                                                        " must be a whole number greater than zero.");

                var componentId = Convert.ToInt32(row.Cells[colComponentId.Name].Value ?? 0);

                if (componentId <= 0)
                    throw new InvalidOperationException("BOM row " + (row.Index + 1) +
                                                        " has no valid component ID.");

                items.Add(new BomGridItem
                {
                    IsSelected = isSelected,
                    SerialNumber = Convert.ToInt32(row.Cells[colSN.Name].Value ?? row.Index + 1),
                    ComponentId = componentId,
                    PartNo = Convert.ToString(row.Cells[colPartName.Name].Value) ?? string.Empty,
                    Description = Convert.ToString(row.Cells[colIdentification.Name].Value) ?? string.Empty,
                    Quantity = quantity,
                    MaterialSpec = Convert.ToString(row.Cells[colRemark.Name].Value) ?? string.Empty,
                    UnitOfMeasure = Convert.ToString(row.Cells[colUom.Name].Value) ?? "Pcs"
                });
            }

            return items;
        }

        private void RenumberRows()
        {
            for (var index = 0; index < dgvBom.Rows.Count; index++)
                dgvBom.Rows[index].Cells[colSN.Name].Value = index + 1;
        }

        private ProjectInfo CreateProjectWithManualMeterLine(string projectName, string meterLineName)
        {
            MethodInfo stringCreateMethod = typeof(DatabaseHelper).GetMethod(
                "CreateProject",
                new Type[] { typeof(string), typeof(string) });

            if (stringCreateMethod != null)
            {
                return (ProjectInfo)stringCreateMethod.Invoke(
                    database,
                    new object[] { projectName, meterLineName });
            }

            int meterTypeId = ResolveMeterTypeId(meterLineName);

            return database.CreateProject(projectName, meterTypeId);
        }

        private int ResolveMeterTypeId(string meterLineName)
        {
            if (meterTypesTable == null || meterTypesTable.Rows.Count == 0)
                LoadMeterTypesForLookupOnly();

            foreach (DataRow row in meterTypesTable.Rows)
            {
                string displayName = Convert.ToString(row["DisplayName"]) ?? string.Empty;

                if (string.Equals(displayName.Trim(), meterLineName.Trim(), StringComparison.OrdinalIgnoreCase))
                    return Convert.ToInt32(row["MeterTypeId"]);
            }

            int newMeterTypeId = CreateMeterLineIfMissing(meterLineName);
            LoadMeterTypesForLookupOnly();
            return newMeterTypeId;
        }

        private int CreateMeterLineIfMissing(string meterLineName)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.MeterTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MeterTypes
    (
        MeterTypeId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        DisplayName NVARCHAR(100) NOT NULL
    );
END;", conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string nameColumn = GetMeterTypeNameColumn(conn);

                if (string.IsNullOrWhiteSpace(nameColumn))
                {
                    using (var cmd = new SqlCommand("ALTER TABLE dbo.MeterTypes ADD DisplayName NVARCHAR(100) NULL;", conn))
                        cmd.ExecuteNonQuery();

                    nameColumn = "DisplayName";
                }

                string safeNameColumn = "[" + nameColumn.Replace("]", "]]") + "]";

                using (var findCmd = new SqlCommand(
                    "SELECT TOP 1 MeterTypeId FROM dbo.MeterTypes WHERE LTRIM(RTRIM(" + safeNameColumn + ")) = @DisplayName", conn))
                {
                    findCmd.Parameters.AddWithValue("@DisplayName", meterLineName.Trim());
                    object existingId = findCmd.ExecuteScalar();

                    if (existingId != null && existingId != DBNull.Value)
                        return Convert.ToInt32(existingId);
                }

                using (var insertCmd = new SqlCommand(
                    "INSERT INTO dbo.MeterTypes (" + safeNameColumn + ") OUTPUT INSERTED.MeterTypeId VALUES (@DisplayName)", conn))
                {
                    insertCmd.Parameters.AddWithValue("@DisplayName", meterLineName.Trim());
                    return Convert.ToInt32(insertCmd.ExecuteScalar());
                }
            }
        }

        private string GetMeterTypeNameColumn(SqlConnection conn)
        {
            if (ColumnExists(conn, "MeterTypes", "DisplayName"))
                return "DisplayName";

            if (ColumnExists(conn, "MeterTypes", "MeterTypeName"))
                return "MeterTypeName";

            if (ColumnExists(conn, "MeterTypes", "Name"))
                return "Name";

            return string.Empty;
        }

        private bool ColumnExists(SqlConnection conn, string tableName, string columnName)
        {
            using (var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName
  AND COLUMN_NAME = @ColumnName", conn))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@ColumnName", columnName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private string GetMeterLineNameById(int meterTypeId)
        {
            if (meterTypeId <= 0) return string.Empty;

            if (meterTypesTable == null || meterTypesTable.Rows.Count == 0)
                LoadMeterTypesForLookupOnly();

            foreach (DataRow row in meterTypesTable.Rows)
            {
                int id = Convert.ToInt32(row["MeterTypeId"]);

                if (id == meterTypeId)
                    return Convert.ToString(row["DisplayName"]) ?? string.Empty;
            }

            return string.Empty;
        }

        private string RequireProjectName()
        {
            var projectName = txtProjectName.Text.Trim();

            if (projectName.Length == 0)
            {
                txtProjectName.Focus();
                throw new InvalidOperationException("Project Name is required.");
            }

            return projectName;
        }

        private string RequireMeterLineName()
        {
            var meterLineName = txtMeterLine.Text.Trim();

            if (meterLineName.Length == 0)
            {
                txtMeterLine.Focus();
                throw new InvalidOperationException("Please enter Meter Line manually.");
            }

            currentMeterLineName = meterLineName;
            return meterLineName;
        }

        private string RequirePartName()
        {
            var partNo = txtPartName.Text.Trim();

            if (partNo.Length == 0)
            {
                txtPartName.Focus();
                throw new InvalidOperationException("Part Name is required.");
            }

            return partNo;
        }

        private void EnsureActiveProject()
        {
            if (currentProjectId <= 0)
                throw new InvalidOperationException("Please initialize or recall project first.");
        }

        private void EnsureActiveProjectOrCreateFromManualInput()
        {
            if (currentProjectId > 0)
                return;

            string projectName = RequireProjectName();
            string meterLineName = RequireMeterLineName();

            var existing = FindProjectForRecall(projectName);

            if (existing != null)
            {
                currentProjectId = existing.ProjectId;
                currentProjectName = existing.ProjectName;
                currentProjectCreatedAt = existing.CreatedAt;
                currentMeterLineName = meterLineName;
                txtProjectName.Text = existing.ProjectName;
                txtMeterLine.Text = meterLineName;
                lblActiveWorkspace.Text = "ACTIVE WORKSPACE: " + existing.ProjectName.ToUpperInvariant();
                return;
            }

            var created = CreateProjectWithManualMeterLine(projectName, meterLineName);

            currentProjectId = created.ProjectId;
            currentProjectName = created.ProjectName;
            currentProjectCreatedAt = created.CreatedAt;
            currentMeterLineName = meterLineName;
            txtProjectName.Text = created.ProjectName;
            txtMeterLine.Text = meterLineName;
            lblActiveWorkspace.Text = "ACTIVE WORKSPACE: " + created.ProjectName.ToUpperInvariant();
        }

        private void ClearComponentEntry()
        {
            txtPartName.Clear();
            txtIdentification.Clear();
            txtRemark.Clear();
            nudQuantity.Value = 1;
            txtPartName.Focus();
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

        private int AddActiveReceiversToMail(MailMessage mail)
        {
            int activeReceiversCount = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
SELECT ReceiverEmail
FROM dbo.EmailSettings
WHERE ReceiverEmail IS NOT NULL
  AND LTRIM(RTRIM(ReceiverEmail)) <> ''
  AND (IsActive = 1 OR IsActive IS NULL)";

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
                                    // Invalid email skipped safely.
                                }
                            }
                        }
                    }
                }
            }

            return activeReceiversCount;
        }

        private void RunUiAction(Action action)
        {
            try
            {
                UseWaitCursor = true;
                action();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this,
                    "Database operation failed.\n\n" + ex.Message +
                    "\n\nVerify LAN_ERP and run Scripts\\MechanicalBomSetup.sql.",
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "Mechanical BOM",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (TargetInvocationException ex)
            {
                MessageBox.Show(this,
                    ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Mechanical BOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private static bool TryReadPositiveDecimal(object value, out decimal quantity)
        {
            var text = Convert.ToString(value);

            if (text == null)
                text = string.Empty;

            text = text.Trim();

            var parsed =
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out quantity) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out quantity);

            return parsed && quantity > 0 && decimal.Truncate(quantity) == quantity;
        }

        private static string SanitizeFileName(string value)
        {
            var invalid = Path.GetInvalidFileNameChars();

            var cleaned = new string(
                value.Select(character => invalid.Contains(character) ? '_' : character).ToArray());

            return string.IsNullOrWhiteSpace(cleaned)
                ? "MechanicalBOM"
                : cleaned.Trim();
        }

        private static void TryDeleteFile(string path)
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
    }
}