using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class frmRequisitionFinal : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LAN_ERP;Integrated Security=True;Connect Timeout=30;";

        private DataTable finalTable;
        private bool isLoaded = false;
        private bool isDirty = false;

        private int activeProjectId = 0;
        private string activeProjectName = "";

        public frmRequisitionFinal()
        {
            InitializeComponent();
        }

        private void frmRequisitionFinal_Load(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void frmRequisitionFinal_Shown(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void LoadInitialData()
        {
            if (isLoaded) return;

            isLoaded = true;

            PrepareGridBinding();
            EnsureFinalTableExists();

            // IMPORTANT:
            // This adds/updates data from Material Requisition Slip tables
            // into Material Requisition Final table.
            SyncSlipDataToFinalTable();

            LoadProjects("");
            LoadAllFinalData();
        }

        private void PrepareGridBinding()
        {
            finalTable = new DataTable();

            finalTable.Columns.Add("SN", typeof(int));
            finalTable.Columns.Add("ProjectName", typeof(string));
            finalTable.Columns.Add("MaterialDescription", typeof(string));
            finalTable.Columns.Add("Identification", typeof(string));
            finalTable.Columns.Add("Uom", typeof(string));
            finalTable.Columns.Add("TotalRequired", typeof(decimal));
            finalTable.Columns.Add("TotalIssued", typeof(decimal));
            finalTable.Columns.Add("Balance", typeof(decimal));
            finalTable.Columns.Add("Remarks", typeof(string));
            finalTable.Columns.Add("ProjectId", typeof(int));
            finalTable.Columns.Add("ComponentId", typeof(int));
            finalTable.Columns.Add("FinalId", typeof(int));

            colSN.DataPropertyName = "SN";
            colProjectName.DataPropertyName = "ProjectName";
            colMaterialDescription.DataPropertyName = "MaterialDescription";
            colIdentification.DataPropertyName = "Identification";
            colUom.DataPropertyName = "Uom";
            colTotalRequired.DataPropertyName = "TotalRequired";
            colTotalIssued.DataPropertyName = "TotalIssued";
            colBalance.DataPropertyName = "Balance";
            colRemarks.DataPropertyName = "Remarks";
            colProjectId.DataPropertyName = "ProjectId";
            colComponentId.DataPropertyName = "ComponentId";
            colFinalId.DataPropertyName = "FinalId";

            dgvFinal.AutoGenerateColumns = false;
            dgvFinal.DataSource = finalTable;
        }

        private void SyncSlipDataToFinalTable()
        {
            try
            {
                EnsureFinalTableExists();

                string detailTable = "dbo.RequisitionSlipDetails";

                if (!TableExists(detailTable))
                    return;

                string slipTable = "";

                if (TableExists("dbo.MaterialRequisitionSlips"))
                    slipTable = "dbo.MaterialRequisitionSlips";
                else if (TableExists("dbo.RequisitionSlips"))
                    slipTable = "dbo.RequisitionSlips";
                else
                    return;

                string masterSlipIdColumn = GetExistingColumn(slipTable, "SlipId", "SlipID");
                string detailSlipIdColumn = GetExistingColumn(detailTable, "SlipId", "SlipID");

                if (string.IsNullOrWhiteSpace(masterSlipIdColumn) ||
                    string.IsNullOrWhiteSpace(detailSlipIdColumn))
                    return;

                string masterProjectIdColumn = GetExistingColumn(slipTable, "ProjectId", "ProjectID");
                string masterProjectNameColumn = GetExistingColumn(slipTable, "ProjectName");

                string detailComponentIdColumn = GetExistingColumn(detailTable, "ComponentId", "ComponentID");
                string detailMaterialColumn = GetExistingColumn(detailTable, "MaterialDescription", "MaterialName", "ComponentName");
                string detailIdentificationColumn = GetExistingColumn(detailTable, "Identification");
                string detailUomColumn = GetExistingColumn(detailTable, "UOM", "Uom", "Unit");
                string detailRequiredColumn = GetExistingColumn(detailTable, "QuantityRequired", "RequiredQuantity", "QtyRequired");
                string detailIssuedColumn = GetExistingColumn(detailTable, "QuantityIssued", "IssuedQuantity", "QtyIssued");
                string detailRemarkColumn = GetExistingColumn(detailTable, "Remark", "Remarks");

                if (string.IsNullOrWhiteSpace(masterProjectNameColumn) ||
                    string.IsNullOrWhiteSpace(detailMaterialColumn) ||
                    string.IsNullOrWhiteSpace(detailRequiredColumn))
                    return;

                string projectIdExpression = string.IsNullOrWhiteSpace(masterProjectIdColumn)
                    ? "0"
                    : "ISNULL(" + Col("s", masterProjectIdColumn) + ", 0)";

                string projectNameExpression = Col("s", masterProjectNameColumn);

                string componentIdExpression = string.IsNullOrWhiteSpace(detailComponentIdColumn)
                    ? "0"
                    : "ISNULL(" + Col("d", detailComponentIdColumn) + ", 0)";

                string materialExpression = Col("d", detailMaterialColumn);

                string identificationExpression = string.IsNullOrWhiteSpace(detailIdentificationColumn)
                    ? "''"
                    : Col("d", detailIdentificationColumn);

                string uomExpression = string.IsNullOrWhiteSpace(detailUomColumn)
                    ? "''"
                    : Col("d", detailUomColumn);

                string issuedExpression = string.IsNullOrWhiteSpace(detailIssuedColumn)
                    ? "0"
                    : "ISNULL(" + Col("d", detailIssuedColumn) + ", 0)";

                string remarkExpression = string.IsNullOrWhiteSpace(detailRemarkColumn)
                    ? "NULL"
                    : Col("d", detailRemarkColumn);

                List<string> groupBy = new List<string>();

                if (!string.IsNullOrWhiteSpace(masterProjectIdColumn))
                    groupBy.Add(projectIdExpression);

                groupBy.Add(projectNameExpression);

                if (!string.IsNullOrWhiteSpace(detailComponentIdColumn))
                    groupBy.Add(componentIdExpression);

                groupBy.Add(materialExpression);

                if (!string.IsNullOrWhiteSpace(detailIdentificationColumn))
                    groupBy.Add(identificationExpression);

                if (!string.IsNullOrWhiteSpace(detailUomColumn))
                    groupBy.Add(uomExpression);

                string groupBySql = string.Join(",\n        ", groupBy.ToArray());

                string sql = @"
MERGE dbo.MaterialRequisitionFinal AS target
USING
(
    SELECT
        " + projectIdExpression + @" AS ProjectId,
        " + projectNameExpression + @" AS ProjectName,
        " + componentIdExpression + @" AS ComponentId,
        " + materialExpression + @" AS MaterialDescription,
        " + identificationExpression + @" AS Identification,
        " + uomExpression + @" AS Uom,
        SUM(CONVERT(DECIMAL(18,4), ISNULL(" + Col("d", detailRequiredColumn) + @", 0))) AS TotalRequired,
        SUM(CONVERT(DECIMAL(18,4), " + issuedExpression + @")) AS TotalIssued,
        MAX(" + remarkExpression + @") AS Remarks
    FROM " + slipTable + @" s
    INNER JOIN " + detailTable + @" d
        ON " + Col("s", masterSlipIdColumn) + @" = " + Col("d", detailSlipIdColumn) + @"
    WHERE 
        " + projectNameExpression + @" IS NOT NULL
        AND LTRIM(RTRIM(CONVERT(NVARCHAR(200), " + projectNameExpression + @"))) <> ''
    GROUP BY
        " + groupBySql + @"
) AS source
ON
(
    ISNULL(target.ProjectName, '') = ISNULL(source.ProjectName, '')
    AND ISNULL(target.ComponentId, 0) = ISNULL(source.ComponentId, 0)
    AND ISNULL(target.MaterialDescription, '') = ISNULL(source.MaterialDescription, '')
    AND ISNULL(target.Identification, '') = ISNULL(source.Identification, '')
)
WHEN MATCHED THEN
    UPDATE SET
        target.ProjectId = source.ProjectId,
        target.ProjectName = source.ProjectName,
        target.ComponentId = source.ComponentId,
        target.MaterialDescription = source.MaterialDescription,
        target.Identification = source.Identification,
        target.Uom = source.Uom,
        target.TotalRequired = source.TotalRequired,
        target.TotalIssued =
            CASE 
                WHEN ISNULL(target.TotalIssued, 0) = 0 THEN source.TotalIssued
                ELSE target.TotalIssued
            END,
        target.Balance =
            source.TotalRequired -
            CASE 
                WHEN ISNULL(target.TotalIssued, 0) = 0 THEN source.TotalIssued
                ELSE target.TotalIssued
            END,
        target.Remarks =
            CASE 
                WHEN target.Remarks IS NULL OR LTRIM(RTRIM(target.Remarks)) = '' THEN source.Remarks
                ELSE target.Remarks
            END,
        target.ModifiedDate = GETDATE()
WHEN NOT MATCHED THEN
    INSERT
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
        CreatedDate
    )
    VALUES
    (
        source.ProjectId,
        source.ProjectName,
        source.ComponentId,
        source.MaterialDescription,
        source.Identification,
        source.Uom,
        source.TotalRequired,
        source.TotalIssued,
        source.TotalRequired - source.TotalIssued,
        source.Remarks,
        1,
        GETDATE()
    );";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Slip data final form me sync nahi ho paaya.\n\n" + ex.Message,
                    "Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int LoadProjects(string searchText)
        {
            int foundProjectCount = 0;

            try
            {
                EnsureFinalTableExists();

                DataTable projectTable = new DataTable();
                projectTable.Columns.Add("ProjectID", typeof(int));
                projectTable.Columns.Add("ProjectName", typeof(string));

                DataRow allRow = projectTable.NewRow();
                allRow["ProjectID"] = 0;
                allRow["ProjectName"] = "ALL PROJECTS";
                projectTable.Rows.Add(allRow);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
SELECT 
    ISNULL(ProjectId, 0) AS ProjectID,
    ProjectName
FROM dbo.MaterialRequisitionFinal
WHERE 
    ProjectName IS NOT NULL
    AND LTRIM(RTRIM(ProjectName)) <> ''
    AND (@SearchText = '' OR ProjectName LIKE '%' + @SearchText + '%')
GROUP BY ISNULL(ProjectId, 0), ProjectName
ORDER BY ProjectName;";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@SearchText",
                            searchText == null ? "" : searchText.Trim());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DataRow row = projectTable.NewRow();
                                row["ProjectID"] = GetInt(reader["ProjectID"]);
                                row["ProjectName"] = Convert.ToString(reader["ProjectName"]);
                                projectTable.Rows.Add(row);

                                foundProjectCount++;
                            }
                        }
                    }
                }

                cmbProjects.DataSource = null;
                cmbProjects.DisplayMember = "ProjectName";
                cmbProjects.ValueMember = "ProjectID";
                cmbProjects.DataSource = projectTable;

                if (cmbProjects.Items.Count > 0)
                    cmbProjects.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Projects load nahi ho paaye.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return foundProjectCount;
        }

        private void LoadAllFinalData()
        {
            activeProjectId = 0;
            activeProjectName = "ALL PROJECTS";

            lblActiveProject.Text = "ACTIVE PROJECT: ALL PROJECTS";

            LoadSavedFinalData(0, "");
        }

        private void LoadSavedFinalData(int projectId, string projectName)
        {
            try
            {
                EnsureFinalTableExists();

                if (finalTable == null)
                    PrepareGridBinding();

                finalTable.Rows.Clear();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
SELECT 
    FinalId,
    ISNULL(ProjectId, 0) AS ProjectId,
    ProjectName,
    ISNULL(ComponentId, 0) AS ComponentId,
    MaterialDescription,
    Identification,
    Uom,
    ISNULL(TotalRequired, 0) AS TotalRequired,
    ISNULL(TotalIssued, 0) AS TotalIssued,
    ISNULL(Balance, 0) AS Balance,
    Remarks
FROM dbo.MaterialRequisitionFinal
WHERE 
    (
        @ProjectId = 0 
        OR ProjectId = @ProjectId
        OR ProjectName = @ProjectName
    )
ORDER BY 
    ProjectName,
    MaterialDescription,
    Identification;";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);
                        cmd.Parameters.AddWithValue("@ProjectName",
                            string.IsNullOrWhiteSpace(projectName) || projectName == "ALL PROJECTS"
                                ? ""
                                : projectName.Trim());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int sn = 1;

                            while (reader.Read())
                            {
                                DataRow row = finalTable.NewRow();

                                row["SN"] = sn++;
                                row["FinalId"] = GetInt(reader["FinalId"]);
                                row["ProjectId"] = GetInt(reader["ProjectId"]);
                                row["ProjectName"] = Convert.ToString(reader["ProjectName"]);
                                row["ComponentId"] = GetInt(reader["ComponentId"]);
                                row["MaterialDescription"] = Convert.ToString(reader["MaterialDescription"]);
                                row["Identification"] = Convert.ToString(reader["Identification"]);
                                row["Uom"] = Convert.ToString(reader["Uom"]);
                                row["TotalRequired"] = GetDecimal(reader["TotalRequired"]);
                                row["TotalIssued"] = GetDecimal(reader["TotalIssued"]);
                                row["Balance"] = GetDecimal(reader["Balance"]);
                                row["Remarks"] = Convert.ToString(reader["Remarks"]);

                                finalTable.Rows.Add(row);
                            }
                        }
                    }
                }

                isDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Final data load nahi ho paaya.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EnsureFinalTableExists()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
IF OBJECT_ID('dbo.MaterialRequisitionFinal', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaterialRequisitionFinal
    (
        FinalId INT IDENTITY(1,1) PRIMARY KEY,
        ProjectId INT NULL,
        ProjectName NVARCHAR(200) NULL,
        ComponentId INT NULL,
        MaterialDescription NVARCHAR(500) NULL,
        Identification NVARCHAR(300) NULL,
        Uom NVARCHAR(50) NULL,
        TotalRequired DECIMAL(18, 4) NOT NULL DEFAULT 0,
        TotalIssued DECIMAL(18, 4) NOT NULL DEFAULT 0,
        Balance DECIMAL(18, 4) NOT NULL DEFAULT 0,
        Remarks NVARCHAR(500) NULL,
        IsFinalSaved BIT NOT NULL DEFAULT 0,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME NULL
    )
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'FinalId') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal
    ADD FinalId INT IDENTITY(1,1) NOT NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'ProjectId') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ProjectId INT NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'ProjectName') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ProjectName NVARCHAR(200) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'ComponentId') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ComponentId INT NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'MaterialDescription') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD MaterialDescription NVARCHAR(500) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'Identification') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Identification NVARCHAR(300) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'Uom') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Uom NVARCHAR(50) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'TotalRequired') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal 
    ADD TotalRequired DECIMAL(18, 4) NOT NULL 
    CONSTRAINT DF_MRF_TotalRequired DEFAULT 0 WITH VALUES;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'TotalIssued') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal 
    ADD TotalIssued DECIMAL(18, 4) NOT NULL 
    CONSTRAINT DF_MRF_TotalIssued DEFAULT 0 WITH VALUES;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'Balance') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal 
    ADD Balance DECIMAL(18, 4) NOT NULL 
    CONSTRAINT DF_MRF_Balance DEFAULT 0 WITH VALUES;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'Remarks') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD Remarks NVARCHAR(500) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'IsFinalSaved') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal 
    ADD IsFinalSaved BIT NOT NULL 
    CONSTRAINT DF_MRF_IsFinalSaved DEFAULT 0 WITH VALUES;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'CreatedDate') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal 
    ADD CreatedDate DATETIME NOT NULL 
    CONSTRAINT DF_MRF_CreatedDate DEFAULT GETDATE() WITH VALUES;
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'ModifiedDate') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal ADD ModifiedDate DATETIME NULL;
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.MaterialRequisitionFinal')
      AND type = 'PK'
)
AND COL_LENGTH('dbo.MaterialRequisitionFinal', 'FinalId') IS NOT NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionFinal
    ADD CONSTRAINT PK_MaterialRequisitionFinal PRIMARY KEY CLUSTERED (FinalId);
END;";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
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

        private void btnSearchProjects_Click(object sender, EventArgs e)
        {
            SyncSlipDataToFinalTable();

            string searchText = txtProjectSearch.Text.Trim();

            int count = LoadProjects(searchText);

            if (!string.IsNullOrWhiteSpace(searchText) && count == 0)
            {
                MessageBox.Show("No project found.",
                    "Search Project", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLoadProject_Click(object sender, EventArgs e)
        {
            SyncSlipDataToFinalTable();

            if (cmbProjects.SelectedValue == null)
            {
                MessageBox.Show("Please select project first.",
                    "Project Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedProjectId = 0;
            int.TryParse(cmbProjects.SelectedValue.ToString(), out selectedProjectId);

            string selectedProjectName = cmbProjects.Text.Trim();

            if (selectedProjectId == 0 || selectedProjectName == "ALL PROJECTS")
            {
                LoadAllFinalData();
                return;
            }

            activeProjectId = selectedProjectId;
            activeProjectName = selectedProjectName;

            lblActiveProject.Text = "ACTIVE PROJECT: " + activeProjectName.ToUpper();

            LoadSavedFinalData(activeProjectId, activeProjectName);
        }

        private void dgvFinal_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow gridRow = dgvFinal.Rows[e.RowIndex];

            decimal required = GetCellDecimal(gridRow, "colTotalRequired");
            decimal issued = GetCellDecimal(gridRow, "colTotalIssued");
            decimal balance = required - issued;

            gridRow.Cells["colBalance"].Value = balance;
            isDirty = true;
        }

        private void dgvFinal_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;

            MessageBox.Show("Invalid value entered. Quantity columns me sirf number daalo.",
                "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFinalData(false);
        }

        private void btnFinalSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "After the Final Save, this data will be saved into the permanent final record.\n\nContinue?",
                "Confirm Final Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            SaveFinalData(true);
        }

        private void SaveFinalData(bool finalSave)
        {
            try
            {
                dgvFinal.EndEdit();
                EnsureFinalTableExists();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    foreach (DataRow row in finalTable.Rows)
                    {
                        if (row.RowState == DataRowState.Deleted) continue;

                        int finalId = GetInt(row["FinalId"]);
                        int projectId = GetInt(row["ProjectId"]);
                        int componentId = GetInt(row["ComponentId"]);

                        string projectName = Convert.ToString(row["ProjectName"]);
                        string materialDescription = Convert.ToString(row["MaterialDescription"]);
                        string identification = Convert.ToString(row["Identification"]);
                        string uom = Convert.ToString(row["Uom"]);

                        decimal totalRequired = GetDecimal(row["TotalRequired"]);
                        decimal totalIssued = GetDecimal(row["TotalIssued"]);
                        decimal balance = totalRequired - totalIssued;

                        string remarks = Convert.ToString(row["Remarks"]);

                        row["Balance"] = balance;

                        if (finalId > 0)
                        {
                            string updateSql = @"
UPDATE dbo.MaterialRequisitionFinal
SET 
    ProjectId = @ProjectId,
    ProjectName = @ProjectName,
    ComponentId = @ComponentId,
    MaterialDescription = @MaterialDescription,
    Identification = @Identification,
    Uom = @Uom,
    TotalRequired = @TotalRequired,
    TotalIssued = @TotalIssued,
    Balance = @Balance,
    Remarks = @Remarks,
    IsFinalSaved = CASE WHEN @IsFinalSaved = 1 THEN 1 ELSE IsFinalSaved END,
    ModifiedDate = GETDATE()
WHERE FinalId = @FinalId;";

                            using (SqlCommand cmd = new SqlCommand(updateSql, con))
                            {
                                AddSaveParameters(cmd, finalId, projectId, projectName, componentId,
                                    materialDescription, identification, uom, totalRequired,
                                    totalIssued, balance, remarks, finalSave);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insertSql = @"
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
    CreatedDate
)
VALUES
(
    @ProjectId,
    @ProjectName,
    @ComponentId,
    @MaterialDescription,
    @Identification,
    @Uom,
    @TotalRequired,
    @TotalIssued,
    @Balance,
    @Remarks,
    @IsFinalSaved,
    GETDATE()
);

SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(insertSql, con))
                            {
                                AddSaveParameters(cmd, finalId, projectId, projectName, componentId,
                                    materialDescription, identification, uom, totalRequired,
                                    totalIssued, balance, remarks, finalSave);

                                object newId = cmd.ExecuteScalar();
                                row["FinalId"] = Convert.ToInt32(newId);
                            }
                        }
                    }
                }

                isDirty = false;

                MessageBox.Show(finalSave ? "Final data permanently saved successfully." : "Data saved successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProjects(txtProjectSearch.Text.Trim());

                if (activeProjectId == 0)
                    LoadAllFinalData();
                else
                    LoadSavedFinalData(activeProjectId, activeProjectName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed.\n\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddSaveParameters(
            SqlCommand cmd,
            int finalId,
            int projectId,
            string projectName,
            int componentId,
            string materialDescription,
            string identification,
            string uom,
            decimal totalRequired,
            decimal totalIssued,
            decimal balance,
            string remarks,
            bool finalSave)
        {
            cmd.Parameters.AddWithValue("@FinalId", finalId);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@ProjectName", SafeDbString(projectName));
            cmd.Parameters.AddWithValue("@ComponentId", componentId);
            cmd.Parameters.AddWithValue("@MaterialDescription", SafeDbString(materialDescription));
            cmd.Parameters.AddWithValue("@Identification", SafeDbString(identification));
            cmd.Parameters.AddWithValue("@Uom", SafeDbString(uom));
            cmd.Parameters.AddWithValue("@TotalRequired", totalRequired);
            cmd.Parameters.AddWithValue("@TotalIssued", totalIssued);
            cmd.Parameters.AddWithValue("@Balance", balance);
            cmd.Parameters.AddWithValue("@Remarks", SafeDbString(remarks));
            cmd.Parameters.AddWithValue("@IsFinalSaved", finalSave ? 1 : 0);
        }

        private object SafeDbString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            return value.Trim();
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                if (finalTable == null || finalTable.Rows.Count == 0)
                {
                    MessageBox.Show("Download ke liye data available nahi hai.");
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Download Final Requisition";
                    sfd.Filter = "CSV File (*.csv)|*.csv";

                    string projectPart = activeProjectName;
                    if (string.IsNullOrWhiteSpace(projectPart))
                        projectPart = "All_Projects";

                    projectPart = projectPart.Replace(" ", "_");

                    sfd.FileName = "Material_Requisition_Final_" + projectPart + "_" +
                                   DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                    if (sfd.ShowDialog() != DialogResult.OK)
                        return;

                    ExportToCsv(sfd.FileName);

                    MessageBox.Show("File downloaded successfully:\n" + sfd.FileName,
                        "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    try { Process.Start(sfd.FileName); } catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Download failed.\n\n" + ex.Message,
                    "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(string filePath)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("S.No.,Project Name,Material Description,Identification,UOM,Total Required,Total Issued,Balance,Remarks");

            foreach (DataRow row in finalTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                string line = string.Join(",",
                    Csv(Convert.ToString(row["SN"])),
                    Csv(Convert.ToString(row["ProjectName"])),
                    Csv(Convert.ToString(row["MaterialDescription"])),
                    Csv(Convert.ToString(row["Identification"])),
                    Csv(Convert.ToString(row["Uom"])),
                    Csv(Convert.ToString(row["TotalRequired"])),
                    Csv(Convert.ToString(row["TotalIssued"])),
                    Csv(Convert.ToString(row["Balance"])),
                    Csv(Convert.ToString(row["Remarks"]))
                );

                sb.AppendLine(line);
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private string Csv(string value)
        {
            if (value == null) value = "";
            value = value.Replace("\"", "\"\"");
            return "\"" + value + "\"";
        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            try
            {
                if (finalTable == null || finalTable.Rows.Count == 0)
                {
                    MessageBox.Show("No data available to mail. Please add/load data first.",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                EnsureEmailSettingsTableExists();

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

                        string mailProjectName = activeProjectName;
                        if (string.IsNullOrWhiteSpace(mailProjectName))
                            mailProjectName = "All Projects";

                        mail.Subject = "LAN Material Requisition Final - " + mailProjectName + " - " +
                                       DateTime.Now.ToString("dd-MMM-yyyy");

                        mail.IsBodyHtml = true;
                        mail.Body = GenerateHtmlContentFromFinalGrid();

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
                            "Material Requisition Final successfully dispatched to all " + activeReceiversCount + " active targets!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send mail: " + ex.Message,
                    "Mail Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateHtmlContentFromFinalGrid()
        {
            StringBuilder html = new StringBuilder();

            string displayProject = activeProjectName;
            if (string.IsNullOrWhiteSpace(displayProject))
                displayProject = "All Projects";

            html.Append("<html><body style='font-family:Segoe UI, Arial;'>");
            html.Append("<h2 style='color:#1C3048;'>LAN Technologies - Material Requisition Final</h2>");
            html.Append("<p><b>Active Project:</b> " + HtmlEncode(displayProject) + "</p>");
            html.Append("<p><b>Date:</b> " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "</p>");

            html.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>");
            html.Append("<tr style='background-color:#2C4B6C;color:white;'>");
            html.Append("<th>S.No.</th>");
            html.Append("<th>Project Name</th>");
            html.Append("<th>Material Description</th>");
            html.Append("<th>Identification</th>");
            html.Append("<th>UOM</th>");
            html.Append("<th>Total Required</th>");
            html.Append("<th>Total Issued</th>");
            html.Append("<th>Balance</th>");
            html.Append("<th>Remarks</th>");
            html.Append("</tr>");

            foreach (DataRow row in finalTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                html.Append("<tr>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["SN"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["ProjectName"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["MaterialDescription"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["Identification"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["Uom"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["TotalRequired"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["TotalIssued"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["Balance"])) + "</td>");
                html.Append("<td>" + HtmlEncode(Convert.ToString(row["Remarks"])) + "</td>");
                html.Append("</tr>");
            }

            html.Append("</table>");
            html.Append("<br/><p>Regards,<br/>LAN Engineering & Technologies</p>");
            html.Append("</body></html>");

            return html.ToString();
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form admindash = Application.OpenForms["admindashboard"];

            if (admindash != null)
                admindash.Show();
            else
                new admindashboard().Show();

            this.Hide();
        }

        private bool TableExists(string tableName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@TableName, 'U') IS NULL THEN 0 ELSE 1 END", con))
                    {
                        cmd.Parameters.AddWithValue("@TableName", tableName);

                        object result = cmd.ExecuteScalar();
                        return Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private bool ColumnExists(string tableName, string columnName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
SELECT COUNT(*)
FROM sys.columns
WHERE object_id = OBJECT_ID(@TableName)
  AND name = @ColumnName;";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@TableName", tableName);
                        cmd.Parameters.AddWithValue("@ColumnName", columnName);

                        object result = cmd.ExecuteScalar();
                        return Convert.ToInt32(result) > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private string GetExistingColumn(string tableName, params string[] possibleNames)
        {
            foreach (string name in possibleNames)
            {
                if (ColumnExists(tableName, name))
                    return name;
            }

            return "";
        }

        private string Col(string alias, string columnName)
        {
            return alias + ".[" + columnName.Replace("]", "]]") + "]";
        }

        private decimal GetCellDecimal(DataGridViewRow row, string columnName)
        {
            if (row == null || row.Cells[columnName] == null || row.Cells[columnName].Value == null)
                return 0;

            decimal value;
            if (decimal.TryParse(row.Cells[columnName].Value.ToString(), out value))
                return value;

            return 0;
        }

        private int GetInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;

            int result;
            if (int.TryParse(value.ToString(), out result)) return result;

            return 0;
        }

        private decimal GetDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0;

            decimal result;
            if (decimal.TryParse(value.ToString(), out result)) return result;

            return 0;
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}