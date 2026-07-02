using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace lanloginpage
{
    public sealed class ProjectInfo
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int MeterTypeId { get; set; }
        public bool IsFinalSaved { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class ComponentInfo
    {
        public int ComponentId { get; set; }
        public string PartNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string MaterialSpec { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Pcs";
    }

    public sealed class BomGridItem
    {
        public bool IsSelected { get; set; }
        public int SerialNumber { get; set; }
        public int ComponentId { get; set; }
        public string PartNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string MaterialSpec { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Pcs";
    }

    public sealed class RequisitionSlipInfo
    {
        public int SlipId { get; set; }
        public string SlipNumber { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int MeterTypeId { get; set; }
        public string MeterTypeName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal KitQuantity { get; set; }
        public string RequestingDepartment { get; set; } = string.Empty;
        public DateTime SlipDate { get; set; } = DateTime.Today;
        public bool IsFinalSaved { get; set; }
    }

    public sealed class RequisitionSlipLine
    {
        public int SlipDetailId { get; set; }
        public int ComponentId { get; set; }
        public int SerialNumber { get; set; }
        public string MaterialDescription { get; set; } = string.Empty;
        public string Identification { get; set; } = string.Empty;
        public decimal BomQuantity { get; set; }
        public string UnitOfMeasure { get; set; } = "Pcs";
        public decimal RequiredQuantity { get; set; }
        public decimal QuantityIssued { get; set; }
        public string Remark { get; set; } = string.Empty;
    }

    public sealed class RequisitionFinalLine
    {
        public int FinalId { get; set; }
        public int ProjectId { get; set; }
        public int ComponentId { get; set; }
        public int SerialNumber { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string MaterialDescription { get; set; } = string.Empty;
        public string Identification { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Pcs";
        public decimal TotalRequired { get; set; }
        public decimal TotalIssued { get; set; }
        public decimal Balance { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }

    public sealed class FinalFileInfo
    {
        public int FinalFileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int SourceRecordId { get; set; }
    }

    public sealed class DatabaseHelper
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Trusted_Connection=True;TrustServerCertificate=True;";

        private string meterTypeNameColumn;

        public DataTable GetMeterTypes()
        {
            using (var connection = CreateConnection())
            {
                connection.Open();

                var nameColumn = ResolveMeterTypeNameColumn(connection);
                EnsureDefaultMeterTypes(connection, nameColumn);

                using (var command = new SqlCommand(
                           "SELECT MeterTypeId, LTRIM(RTRIM(CONVERT(NVARCHAR(200), " + QuoteIdentifier(nameColumn) + "))) AS DisplayName " +
                           "FROM dbo.MeterTypes " +
                           "WHERE NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(200), " + QuoteIdentifier(nameColumn) + "))), N'') IS NOT NULL " +
                           "ORDER BY DisplayName;",
                           connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public ProjectInfo GetProjectByName(string projectName)
        {
            const string sql = @"
SELECT TOP (1)
    ProjectId,
    ProjectName,
    MeterTypeId,
    IsFinalSaved,
    CreatedAt
FROM dbo.BOMProjects
WHERE LTRIM(RTRIM(ProjectName)) = LTRIM(RTRIM(@ProjectName))
ORDER BY CreatedAt DESC, ProjectId DESC;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 200).Value = projectName.Trim();
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new ProjectInfo
                    {
                        ProjectId = Convert.ToInt32(reader["ProjectId"]),
                        ProjectName = Convert.ToString(reader["ProjectName"]) ?? string.Empty,
                        MeterTypeId = Convert.ToInt32(reader["MeterTypeId"]),
                        IsFinalSaved = reader["IsFinalSaved"] != DBNull.Value && Convert.ToBoolean(reader["IsFinalSaved"]),
                        CreatedAt = reader["CreatedAt"] == DBNull.Value
                            ? DateTime.Now
                            : Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }
        }

        public ProjectInfo CreateProject(string projectName, int meterTypeId)
        {
            const string sql = @"
INSERT INTO dbo.BOMProjects
    (ProjectName, MeterTypeId, IsFinalSaved, CreatedAt)
OUTPUT
    INSERTED.ProjectId,
    INSERTED.ProjectName,
    INSERTED.MeterTypeId,
    INSERTED.IsFinalSaved,
    INSERTED.CreatedAt
VALUES
    (@ProjectName, @MeterTypeId, 0, GETDATE());";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 200).Value = projectName.Trim();
                command.Parameters.Add("@MeterTypeId", SqlDbType.Int).Value = meterTypeId;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("The project could not be created.");
                    }

                    return new ProjectInfo
                    {
                        ProjectId = Convert.ToInt32(reader["ProjectId"]),
                        ProjectName = Convert.ToString(reader["ProjectName"]) ?? projectName.Trim(),
                        MeterTypeId = Convert.ToInt32(reader["MeterTypeId"]),
                        IsFinalSaved = Convert.ToBoolean(reader["IsFinalSaved"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }
        }

        public List<BomGridItem> GetProjectItems(int projectId)
        {
            const string sql = @"
SELECT
    item.ComponentId,
    component.PartNo,
    component.Description,
    item.QuantityRequired,
    component.MaterialSpec,
    COALESCE(NULLIF(component.UnitOfMeasure, N''), N'Pcs') AS UnitOfMeasure
FROM dbo.ProjectBOMItems item
INNER JOIN dbo.MasterComponents component
    ON component.ComponentId = item.ComponentId
WHERE item.ProjectId = @ProjectId
ORDER BY component.ComponentId;";

            var result = new List<BomGridItem>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var serial = 1;
                    while (reader.Read())
                    {
                        result.Add(new BomGridItem
                        {
                            IsSelected = true,
                            SerialNumber = serial++,
                            ComponentId = Convert.ToInt32(reader["ComponentId"]),
                            PartNo = Convert.ToString(reader["PartNo"]) ?? string.Empty,
                            Description = Convert.ToString(reader["Description"]) ?? string.Empty,
                            Quantity = Convert.ToDecimal(reader["QuantityRequired"]),
                            MaterialSpec = Convert.ToString(reader["MaterialSpec"]) ?? string.Empty,
                            UnitOfMeasure = Convert.ToString(reader["UnitOfMeasure"]) ?? "Pcs"
                        });
                    }
                }
            }

            return result;
        }

        public ComponentInfo FindFirstComponent(string searchText)
        {
            const string sql = @"
SELECT TOP (1)
    ComponentId,
    PartNo,
    Description,
    MaterialSpec,
    COALESCE(NULLIF(UnitOfMeasure, N''), N'Pcs') AS UnitOfMeasure
FROM dbo.MasterComponents
WHERE PartNo = @Exact
   OR PartNo LIKE @Like
   OR Description LIKE @Like
   OR MaterialSpec LIKE @Like
ORDER BY
    CASE WHEN PartNo = @Exact THEN 0 ELSE 1 END,
    PartNo;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Exact", SqlDbType.NVarChar, 100).Value = searchText.Trim();
                command.Parameters.Add("@Like", SqlDbType.NVarChar, 500).Value = "%" + searchText.Trim() + "%";
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadComponent(reader) : null;
                }
            }
        }

        public ComponentInfo SaveComponent(
            string partNo,
            string description,
            string materialSpec,
            string unitOfMeasure = "Pcs")
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var component = SaveComponent(
                        connection,
                        transaction,
                        partNo,
                        description,
                        materialSpec,
                        unitOfMeasure);

                    transaction.Commit();
                    return component;
                }
            }
        }

        public void AddOrUpdateProjectItem(int projectId, int componentId, decimal quantity)
        {
            const string updateSql = @"
UPDATE dbo.ProjectBOMItems
SET QuantityRequired = @Quantity
WHERE ProjectId = @ProjectId
  AND ComponentId = @ComponentId;";

            const string insertSql = @"
INSERT INTO dbo.ProjectBOMItems (ProjectId, ComponentId, QuantityRequired)
VALUES (@ProjectId, @ComponentId, @Quantity);";

            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var update = new SqlCommand(updateSql, connection, transaction))
                    {
                        AddProjectItemParameters(update, projectId, componentId, quantity);
                        var affected = update.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            using (var insert = new SqlCommand(insertSql, connection, transaction))
                            {
                                AddProjectItemParameters(insert, projectId, componentId, quantity);
                                insert.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public int EnsureDefaultProjectItems(int projectId, string meterTypeName)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var countCommand = new SqlCommand(
                               "SELECT COUNT(1) FROM dbo.ProjectBOMItems WHERE ProjectId = @ProjectId;",
                               connection,
                               transaction))
                    {
                        countCommand.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                        if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0)
                        {
                            transaction.Commit();
                            return 0;
                        }
                    }

                    var defaults = GetDefaultComponents(meterTypeName);
                    foreach (var item in defaults)
                    {
                        var component = SaveComponent(
                            connection,
                            transaction,
                            item.PartNo,
                            item.Description,
                            item.MaterialSpec,
                            item.UnitOfMeasure);

                        using (var insert = new SqlCommand(
                                   @"INSERT INTO dbo.ProjectBOMItems (ProjectId, ComponentId, QuantityRequired)
                                     VALUES (@ProjectId, @ComponentId, @Quantity);",
                                   connection,
                                   transaction))
                        {
                            AddProjectItemParameters(insert, projectId, component.ComponentId, item.Quantity);
                            insert.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return defaults.Count;
                }
            }
        }

        public void SaveDraft(int projectId, IReadOnlyCollection<BomGridItem> items)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var item in items)
                    {
                        using (var updateComponent = new SqlCommand(
                                   @"UPDATE dbo.MasterComponents
                                     SET Description = @Description,
                                         MaterialSpec = @MaterialSpec,
                                         UnitOfMeasure = @UnitOfMeasure
                                     WHERE ComponentId = @ComponentId;",
                                   connection,
                                   transaction))
                        {
                            updateComponent.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                                item.Description.Trim();
                            updateComponent.Parameters.Add("@MaterialSpec", SqlDbType.NVarChar, 500).Value =
                                DbValue(item.MaterialSpec);
                            updateComponent.Parameters.Add("@UnitOfMeasure", SqlDbType.NVarChar, 50).Value =
                                string.IsNullOrWhiteSpace(item.UnitOfMeasure) ? "Pcs" : item.UnitOfMeasure.Trim();
                            updateComponent.Parameters.Add("@ComponentId", SqlDbType.Int).Value = item.ComponentId;
                            updateComponent.ExecuteNonQuery();
                        }
                    }

                    using (var delete = new SqlCommand(
                               "DELETE FROM dbo.ProjectBOMItems WHERE ProjectId = @ProjectId;",
                               connection,
                               transaction))
                    {
                        delete.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                        delete.ExecuteNonQuery();
                    }

                    foreach (var item in items)
                    {
                        using (var insert = new SqlCommand(
                                   @"INSERT INTO dbo.ProjectBOMItems (ProjectId, ComponentId, QuantityRequired)
                                     VALUES (@ProjectId, @ComponentId, @Quantity);",
                                   connection,
                                   transaction))
                        {
                            AddProjectItemParameters(insert, projectId, item.ComponentId, item.Quantity);
                            insert.ExecuteNonQuery();
                        }
                    }

                    using (var updateProject = new SqlCommand(
                               "UPDATE dbo.BOMProjects SET IsFinalSaved = 0 WHERE ProjectId = @ProjectId;",
                               connection,
                               transaction))
                    {
                        updateProject.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                        updateProject.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        public void ArchiveSelectedRows(
            int projectId,
            string projectName,
            IReadOnlyCollection<BomGridItem> selectedItems)
        {
            const string archiveSql = @"
INSERT INTO dbo.FinalArchivedMasterBOM
(
    RecordType,
    ReferenceIdentifier,
    LineItemSNo,
    MaterialCode,
    MaterialDescription,
    MaterialSpecification,
    CalculatedQuantity,
    UOM,
    ArchivedAt
)
VALUES
(
    N'MECHANICAL_BOM',
    @ReferenceIdentifier,
    @LineItemSNo,
    @MaterialCode,
    @MaterialDescription,
    @MaterialSpecification,
    @CalculatedQuantity,
    @UOM,
    GETDATE()
);";

            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var item in selectedItems)
                    {
                        using (var command = new SqlCommand(archiveSql, connection, transaction))
                        {
                            command.Parameters.Add("@ReferenceIdentifier", SqlDbType.NVarChar, 200).Value =
                                projectName.Trim();
                            command.Parameters.Add("@LineItemSNo", SqlDbType.Int).Value = item.SerialNumber;
                            command.Parameters.Add("@MaterialCode", SqlDbType.NVarChar, 100).Value = item.PartNo;
                            command.Parameters.Add("@MaterialDescription", SqlDbType.NVarChar, 500).Value =
                                item.Description.Trim();
                            command.Parameters.Add("@MaterialSpecification", SqlDbType.NVarChar, 500).Value =
                                DbValue(item.MaterialSpec);
                            command.Parameters.Add("@CalculatedQuantity", SqlDbType.Decimal).Value = item.Quantity;
                            command.Parameters["@CalculatedQuantity"].Precision = 18;
                            command.Parameters["@CalculatedQuantity"].Scale = 4;
                            command.Parameters.Add("@UOM", SqlDbType.NVarChar, 50).Value =
                                string.IsNullOrWhiteSpace(item.UnitOfMeasure) ? "Pcs" : item.UnitOfMeasure;
                            command.ExecuteNonQuery();
                        }
                    }

                    using (var update = new SqlCommand(
                               "UPDATE dbo.BOMProjects SET IsFinalSaved = 1 WHERE ProjectId = @ProjectId;",
                               connection,
                               transaction))
                    {
                        update.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                        update.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        public DataTable SearchComponents(string searchText)
        {
            const string sql = @"
SELECT
    ComponentId,
    PartNo,
    Description,
    MaterialSpec,
    COALESCE(NULLIF(UnitOfMeasure, N''), N'Pcs') AS UnitOfMeasure
FROM dbo.MasterComponents
WHERE @Search = N''
   OR PartNo LIKE @Like
   OR Description LIKE @Like
   OR MaterialSpec LIKE @Like
ORDER BY PartNo, Description;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                var search = (searchText ?? string.Empty).Trim();
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                command.Parameters.Add("@Like", SqlDbType.NVarChar, 500).Value = "%" + search + "%";
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public DataTable SearchProjects(string searchText)
        {
            const string sqlTemplate = @"
SELECT
    p.ProjectId,
    p.ProjectName,
    p.MeterTypeId,
    CONVERT(NVARCHAR(200), m.{0}) AS MeterTypeName,
    p.CreatedAt,
    p.IsFinalSaved
FROM dbo.BOMProjects p
LEFT JOIN dbo.MeterTypes m ON m.MeterTypeId = p.MeterTypeId
WHERE @Search = N''
   OR p.ProjectName LIKE @Like
ORDER BY p.CreatedAt DESC, p.ProjectName;";

            using (var connection = CreateConnection())
            {
                connection.Open();
                var nameColumn = ResolveMeterTypeNameColumn(connection);
                var sql = string.Format(sqlTemplate, QuoteIdentifier(nameColumn));
                using (var command = new SqlCommand(sql, connection))
                {
                    var search = (searchText ?? string.Empty).Trim();
                    command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    command.Parameters.Add("@Like", SqlDbType.NVarChar, 500).Value = "%" + search + "%";
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        public RequisitionSlipInfo CreateSlipFromProject(int projectId, decimal kitQuantity)
        {
            var project = GetProjectById(projectId);
            if (project == null)
            {
                throw new InvalidOperationException("Project was not found.");
            }

            var slip = new RequisitionSlipInfo
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                MeterTypeId = project.MeterTypeId,
                MeterTypeName = GetMeterTypeDisplayName(project.MeterTypeId),
                ProductName = project.ProjectName,
                KitQuantity = kitQuantity,
                SlipDate = DateTime.Today,
                RequestingDepartment = "Production",
                SlipNumber = "MRS-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")
            };

            return slip;
        }

        public RequisitionSlipInfo GetProjectByIdForSlip(int projectId, decimal kitQuantity)
        {
            return CreateSlipFromProject(projectId, kitQuantity);
        }

        public List<RequisitionSlipLine> GetProjectBomForSlip(int projectId, decimal kitQuantity)
        {
            var result = new List<RequisitionSlipLine>();
            var items = GetProjectItems(projectId);
            var serial = 1;
            foreach (var item in items)
            {
                result.Add(new RequisitionSlipLine
                {
                    ComponentId = item.ComponentId,
                    SerialNumber = serial++,
                    MaterialDescription = item.PartNo,
                    Identification = item.Description,
                    BomQuantity = item.Quantity,
                    UnitOfMeasure = item.UnitOfMeasure,
                    RequiredQuantity = item.Quantity * kitQuantity,
                    QuantityIssued = 0,
                    Remark = item.MaterialSpec
                });
            }

            return result;
        }

        public int SaveRequisitionSlip(
            RequisitionSlipInfo slip,
            IReadOnlyCollection<RequisitionSlipLine> lines)
        {
            if (slip.ProjectId <= 0)
            {
                throw new InvalidOperationException("Please recall a Mechanical BOM project first.");
            }

            if (string.IsNullOrWhiteSpace(slip.SlipNumber))
            {
                slip.SlipNumber = GenerateRequisitionSlipNo(slip.ProjectId);
            }

            if (slip.KitQuantity <= 0)
            {
                throw new InvalidOperationException("Kit Quantity must be greater than zero.");
            }

            if (lines.Count == 0)
            {
                throw new InvalidOperationException("No requisition lines are available to save.");
            }

            using (var connection = CreateConnection())
            {
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                using (var transaction = connection.BeginTransaction())
                {
                    var slipId = slip.SlipId;
                    if (slipId <= 0)
                    {
                        const string insertHeader = @"
INSERT INTO dbo.MaterialRequisitionSlips
(
    RequisitionSlipNo,
    SlipNumber,
    ProjectId,
    ProjectName,
    MeterTypeId,
    MeterTypeName,
    ProductName,
    KitQuantity,
    RequestingDepartment,
    SlipDate,
    IsFinalSaved,
    CreatedAt
)
OUTPUT INSERTED.SlipId
VALUES
(
    @SlipNumber,
    @SlipNumber,
    @ProjectId,
    @ProjectName,
    @MeterTypeId,
    @MeterTypeName,
    @ProductName,
    @KitQuantity,
    @RequestingDepartment,
    @SlipDate,
    0,
    GETDATE()
);";

                        using (var command = new SqlCommand(insertHeader, connection, transaction))
                        {
                            AddSlipHeaderParameters(command, slip);
                            slipId = Convert.ToInt32(command.ExecuteScalar());
                        }
                    }
                    else
                    {
                        const string updateHeader = @"
UPDATE dbo.MaterialRequisitionSlips
SET RequisitionSlipNo = @SlipNumber,
    SlipNumber = @SlipNumber,
    ProjectId = @ProjectId,
    ProjectName = @ProjectName,
    MeterTypeId = @MeterTypeId,
    MeterTypeName = @MeterTypeName,
    ProductName = @ProductName,
    KitQuantity = @KitQuantity,
    RequestingDepartment = @RequestingDepartment,
    SlipDate = @SlipDate,
    IsFinalSaved = 0,
    UpdatedAt = GETDATE()
WHERE SlipId = @SlipId;";

                        using (var command = new SqlCommand(updateHeader, connection, transaction))
                        {
                            AddSlipHeaderParameters(command, slip);
                            command.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                            command.ExecuteNonQuery();
                        }

                        using (var delete = new SqlCommand(
                                   "DELETE FROM dbo.RequisitionSlipDetails WHERE SlipId = @SlipId;",
                                   connection,
                                   transaction))
                        {
                            delete.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                            delete.ExecuteNonQuery();
                        }
                    }

                    foreach (var line in lines)
                    {
                        const string insertDetail = @"
INSERT INTO dbo.RequisitionSlipDetails
(
    SlipId,
    ComponentId,
    LineItemSNo,
    MaterialDescription,
    Identification,
    BomQuantity,
    UOM,
    QuantityRequired,
    QuantityIssued,
    Remark
)
VALUES
(
    @SlipId,
    @ComponentId,
    @LineItemSNo,
    @MaterialDescription,
    @Identification,
    @BomQuantity,
    @UOM,
    @QuantityRequired,
    @QuantityIssued,
    @Remark
);";

                        using (var command = new SqlCommand(insertDetail, connection, transaction))
                        {
                            command.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                            AddSlipLineParameters(command, line);
                            command.ExecuteNonQuery();
                        }
                    }

                    RebuildRequisitionFinal(connection, transaction, slip.ProjectId);
                    transaction.Commit();
                    return slipId;
                }
            }
        }

        public DataTable SearchRequisitionSlips(string searchText)
        {
            const string sql = @"
SELECT
    SlipId,
    COALESCE(NULLIF(RequisitionSlipNo, N''), NULLIF(SlipNumber, N''), N'') AS SlipNumber,
    ProjectName,
    MeterTypeName,
    ProductName,
    KitQuantity,
    RequestingDepartment,
    SlipDate,
    IsFinalSaved
FROM dbo.MaterialRequisitionSlips
WHERE @Search = N''
   OR RequisitionSlipNo LIKE @Like
   OR SlipNumber LIKE @Like
   OR ProjectName LIKE @Like
   OR MeterTypeName LIKE @Like
   OR ProductName LIKE @Like
ORDER BY SlipDate DESC, SlipId DESC;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                var search = (searchText ?? string.Empty).Trim();
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                command.Parameters.Add("@Like", SqlDbType.NVarChar, 500).Value = "%" + search + "%";
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public RequisitionSlipInfo GetRequisitionSlip(int slipId)
        {
            const string sql = @"
SELECT TOP (1)
    SlipId,
    COALESCE(NULLIF(RequisitionSlipNo, N''), NULLIF(SlipNumber, N''), N'') AS SlipNumber,
    ProjectId,
    ProjectName,
    MeterTypeId,
    MeterTypeName,
    ProductName,
    KitQuantity,
    RequestingDepartment,
    SlipDate,
    IsFinalSaved
FROM dbo.MaterialRequisitionSlips
WHERE SlipId = @SlipId;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return ReadSlip(reader);
                }
            }
        }

        public List<RequisitionSlipLine> GetRequisitionSlipLines(int slipId)
        {
            const string sql = @"
SELECT
    SlipDetailId,
    ComponentId,
    LineItemSNo,
    MaterialDescription,
    Identification,
    BomQuantity,
    UOM,
    QuantityRequired,
    QuantityIssued,
    Remark
FROM dbo.RequisitionSlipDetails
WHERE SlipId = @SlipId
ORDER BY LineItemSNo, SlipDetailId;";

            var result = new List<RequisitionSlipLine>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(ReadSlipLine(reader));
                    }
                }
            }

            return result;
        }

        public void MarkRequisitionSlipFinalSaved(int slipId)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(
                       "UPDATE dbo.MaterialRequisitionSlips SET IsFinalSaved = 1, UpdatedAt = GETDATE() WHERE SlipId = @SlipId;",
                       connection))
            {
                command.Parameters.Add("@SlipId", SqlDbType.Int).Value = slipId;
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                command.ExecuteNonQuery();
            }
        }

        public List<RequisitionFinalLine> GetRequisitionFinalLines(int projectId)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                using (var transaction = connection.BeginTransaction())
                {
                    using (var countCommand = new SqlCommand(
                               "SELECT COUNT(1) FROM dbo.MaterialRequisitionFinal WHERE ProjectId = @ProjectId;",
                               connection,
                               transaction))
                    {
                        countCommand.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                        if (Convert.ToInt32(countCommand.ExecuteScalar()) == 0)
                        {
                            RebuildRequisitionFinal(connection, transaction, projectId);
                        }
                    }

                    transaction.Commit();
                }
            }

            const string sql = @"
SELECT
    FinalId,
    ProjectId,
    ComponentId,
    ProjectName,
    MaterialDescription,
    Identification,
    UOM,
    TotalRequired,
    TotalIssued,
    Balance,
    Remarks
FROM dbo.MaterialRequisitionFinal
WHERE ProjectId = @ProjectId
ORDER BY MaterialDescription, ComponentId;";

            var result = new List<RequisitionFinalLine>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    var serial = 1;
                    while (reader.Read())
                    {
                        result.Add(new RequisitionFinalLine
                        {
                            FinalId = Convert.ToInt32(reader["FinalId"]),
                            ProjectId = Convert.ToInt32(reader["ProjectId"]),
                            ComponentId = Convert.ToInt32(reader["ComponentId"]),
                            SerialNumber = serial++,
                            ProjectName = Convert.ToString(reader["ProjectName"]) ?? string.Empty,
                            MaterialDescription = Convert.ToString(reader["MaterialDescription"]) ?? string.Empty,
                            Identification = Convert.ToString(reader["Identification"]) ?? string.Empty,
                            UnitOfMeasure = Convert.ToString(reader["UOM"]) ?? "Pcs",
                            TotalRequired = Convert.ToDecimal(reader["TotalRequired"]),
                            TotalIssued = Convert.ToDecimal(reader["TotalIssued"]),
                            Balance = Convert.ToDecimal(reader["Balance"]),
                            Remarks = Convert.ToString(reader["Remarks"]) ?? string.Empty
                        });
                    }
                }
            }

            return result;
        }

        public void SaveRequisitionFinalLines(int projectId, IReadOnlyCollection<RequisitionFinalLine> lines)
        {
            if (projectId <= 0)
            {
                throw new InvalidOperationException("Please recall a project first.");
            }

            using (var connection = CreateConnection())
            {
                connection.Open();
                EnsureRequisitionSchemaCompatibility(connection);

                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var line in lines)
                    {
                        const string updateSql = @"
UPDATE dbo.MaterialRequisitionFinal
SET TotalRequired = @TotalRequired,
    TotalIssued = @TotalIssued,
    Balance = @Balance,
    Remarks = @Remarks,
    UpdatedAt = GETDATE()
WHERE ProjectId = @ProjectId
  AND ComponentId = @ComponentId;";

                        using (var command = new SqlCommand(updateSql, connection, transaction))
                        {
                            command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                            command.Parameters.Add("@ComponentId", SqlDbType.Int).Value = line.ComponentId;
                            command.Parameters.Add("@TotalRequired", SqlDbType.Decimal).Value = line.TotalRequired;
                            command.Parameters["@TotalRequired"].Precision = 18;
                            command.Parameters["@TotalRequired"].Scale = 4;
                            command.Parameters.Add("@TotalIssued", SqlDbType.Decimal).Value = line.TotalIssued;
                            command.Parameters["@TotalIssued"].Precision = 18;
                            command.Parameters["@TotalIssued"].Scale = 4;
                            command.Parameters.Add("@Balance", SqlDbType.Decimal).Value = line.TotalRequired - line.TotalIssued;
                            command.Parameters["@Balance"].Precision = 18;
                            command.Parameters["@Balance"].Scale = 4;
                            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = DbValue(line.Remarks);
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public void ArchiveRequisitionFinal(
            int projectId,
            string projectName,
            IReadOnlyCollection<RequisitionFinalLine> lines)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var line in lines)
                    {
                        const string insertSql = @"
INSERT INTO dbo.RequisitionFinalHistory
(
    ProjectId,
    ProjectName,
    ComponentId,
    MaterialDescription,
    Identification,
    UOM,
    TotalRequired,
    TotalIssued,
    Balance,
    Remarks,
    ArchivedAt
)
VALUES
(
    @ProjectId,
    @ProjectName,
    @ComponentId,
    @MaterialDescription,
    @Identification,
    @UOM,
    @TotalRequired,
    @TotalIssued,
    @Balance,
    @Remarks,
    GETDATE()
);";

                        using (var command = new SqlCommand(insertSql, connection, transaction))
                        {
                            command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                            command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 200).Value = projectName;
                            command.Parameters.Add("@ComponentId", SqlDbType.Int).Value = line.ComponentId;
                            command.Parameters.Add("@MaterialDescription", SqlDbType.NVarChar, 500).Value = line.MaterialDescription;
                            command.Parameters.Add("@Identification", SqlDbType.NVarChar, 500).Value = line.Identification;
                            command.Parameters.Add("@UOM", SqlDbType.NVarChar, 50).Value = line.UnitOfMeasure;
                            command.Parameters.Add("@TotalRequired", SqlDbType.Decimal).Value = line.TotalRequired;
                            command.Parameters["@TotalRequired"].Precision = 18;
                            command.Parameters["@TotalRequired"].Scale = 4;
                            command.Parameters.Add("@TotalIssued", SqlDbType.Decimal).Value = line.TotalIssued;
                            command.Parameters["@TotalIssued"].Precision = 18;
                            command.Parameters["@TotalIssued"].Scale = 4;
                            command.Parameters.Add("@Balance", SqlDbType.Decimal).Value = line.TotalRequired - line.TotalIssued;
                            command.Parameters["@Balance"].Precision = 18;
                            command.Parameters["@Balance"].Scale = 4;
                            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = DbValue(line.Remarks);
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public int RegisterFinalFile(
            string fileName,
            string projectName,
            string documentType,
            string filePath,
            int sourceRecordId,
            string remarks)
        {
            const string sql = @"
INSERT INTO dbo.FinalFiles
(
    FileName,
    ProjectName,
    DocumentType,
    FilePath,
    CreatedDate,
    SourceRecordId,
    Remarks
)
OUTPUT INSERTED.FinalFileId
VALUES
(
    @FileName,
    @ProjectName,
    @DocumentType,
    @FilePath,
    GETDATE(),
    @SourceRecordId,
    @Remarks
);";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value = fileName;
                command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 255).Value = projectName;
                command.Parameters.Add("@DocumentType", SqlDbType.NVarChar, 100).Value = documentType;
                command.Parameters.Add("@FilePath", SqlDbType.NVarChar, -1).Value = filePath;
                command.Parameters.Add("@SourceRecordId", SqlDbType.Int).Value = sourceRecordId <= 0 ? (object)DBNull.Value : sourceRecordId;
                command.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1).Value = DbValue(remarks);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public DataTable SearchFinalFiles(string searchText)
        {
            const string sql = @"
SELECT
    FinalFileId,
    FileName,
    ProjectName,
    DocumentType,
    CreatedDate,
    FilePath,
    SourceRecordId
FROM dbo.FinalFiles
WHERE @Search = N''
   OR ProjectName LIKE @Like
   OR FileName LIKE @Like
   OR DocumentType LIKE @Like
ORDER BY CreatedDate DESC, FinalFileId DESC;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                var search = (searchText ?? string.Empty).Trim();
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 255).Value = search;
                command.Parameters.Add("@Like", SqlDbType.NVarChar, 500).Value = "%" + search + "%";
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void DeleteFinalFileRecord(int finalFileId)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(
                       "DELETE FROM dbo.FinalFiles WHERE FinalFileId = @FinalFileId;",
                       connection))
            {
                command.Parameters.Add("@FinalFileId", SqlDbType.Int).Value = finalFileId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private ProjectInfo GetProjectById(int projectId)
        {
            const string sql = @"
SELECT TOP (1)
    ProjectId,
    ProjectName,
    MeterTypeId,
    IsFinalSaved,
    CreatedAt
FROM dbo.BOMProjects
WHERE ProjectId = @ProjectId;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new ProjectInfo
                    {
                        ProjectId = Convert.ToInt32(reader["ProjectId"]),
                        ProjectName = Convert.ToString(reader["ProjectName"]) ?? string.Empty,
                        MeterTypeId = Convert.ToInt32(reader["MeterTypeId"]),
                        IsFinalSaved = reader["IsFinalSaved"] != DBNull.Value && Convert.ToBoolean(reader["IsFinalSaved"]),
                        CreatedAt = reader["CreatedAt"] == DBNull.Value
                            ? DateTime.Now
                            : Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }
        }

        private string GetMeterTypeDisplayName(int meterTypeId)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                var nameColumn = ResolveMeterTypeNameColumn(connection);
                using (var command = new SqlCommand(
                           "SELECT TOP (1) CONVERT(NVARCHAR(200), " + QuoteIdentifier(nameColumn) + ") FROM dbo.MeterTypes WHERE MeterTypeId = @MeterTypeId;",
                           connection))
                {
                    command.Parameters.Add("@MeterTypeId", SqlDbType.Int).Value = meterTypeId;
                    var value = command.ExecuteScalar();
                    return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
                }
            }
        }

        private static void AddSlipHeaderParameters(SqlCommand command, RequisitionSlipInfo slip)
        {
            command.Parameters.Add("@SlipNumber", SqlDbType.NVarChar, 50).Value = slip.SlipNumber.Trim();
            command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = slip.ProjectId;
            command.Parameters.Add("@ProjectName", SqlDbType.NVarChar, 200).Value = slip.ProjectName.Trim();
            command.Parameters.Add("@MeterTypeId", SqlDbType.Int).Value = slip.MeterTypeId <= 0 ? (object)DBNull.Value : slip.MeterTypeId;
            command.Parameters.Add("@MeterTypeName", SqlDbType.NVarChar, 200).Value = DbValue(slip.MeterTypeName);
            command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 200).Value = DbValue(slip.ProductName);
            command.Parameters.Add("@KitQuantity", SqlDbType.Decimal).Value = slip.KitQuantity;
            command.Parameters["@KitQuantity"].Precision = 18;
            command.Parameters["@KitQuantity"].Scale = 4;
            command.Parameters.Add("@RequestingDepartment", SqlDbType.NVarChar, 100).Value = DbValue(slip.RequestingDepartment);
            command.Parameters.Add("@SlipDate", SqlDbType.DateTime).Value = slip.SlipDate.Date;
        }

        private static void AddSlipLineParameters(SqlCommand command, RequisitionSlipLine line)
        {
            command.Parameters.Add("@ComponentId", SqlDbType.Int).Value = line.ComponentId;
            command.Parameters.Add("@LineItemSNo", SqlDbType.Int).Value = line.SerialNumber;
            command.Parameters.Add("@MaterialDescription", SqlDbType.NVarChar, 500).Value = line.MaterialDescription.Trim();
            command.Parameters.Add("@Identification", SqlDbType.NVarChar, 500).Value = DbValue(line.Identification);
            command.Parameters.Add("@BomQuantity", SqlDbType.Decimal).Value = line.BomQuantity;
            command.Parameters["@BomQuantity"].Precision = 18;
            command.Parameters["@BomQuantity"].Scale = 4;
            command.Parameters.Add("@UOM", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(line.UnitOfMeasure) ? "Pcs" : line.UnitOfMeasure.Trim();
            command.Parameters.Add("@QuantityRequired", SqlDbType.Decimal).Value = line.RequiredQuantity;
            command.Parameters["@QuantityRequired"].Precision = 18;
            command.Parameters["@QuantityRequired"].Scale = 4;
            command.Parameters.Add("@QuantityIssued", SqlDbType.Decimal).Value = line.QuantityIssued;
            command.Parameters["@QuantityIssued"].Precision = 18;
            command.Parameters["@QuantityIssued"].Scale = 4;
            command.Parameters.Add("@Remark", SqlDbType.NVarChar, 500).Value = DbValue(line.Remark);
        }

        private static RequisitionSlipInfo ReadSlip(IDataRecord record)
        {
            return new RequisitionSlipInfo
            {
                SlipId = Convert.ToInt32(record["SlipId"]),
                SlipNumber = Convert.ToString(record["SlipNumber"]) ?? string.Empty,
                ProjectId = Convert.ToInt32(record["ProjectId"]),
                ProjectName = Convert.ToString(record["ProjectName"]) ?? string.Empty,
                MeterTypeId = record["MeterTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(record["MeterTypeId"]),
                MeterTypeName = Convert.ToString(record["MeterTypeName"]) ?? string.Empty,
                ProductName = Convert.ToString(record["ProductName"]) ?? string.Empty,
                KitQuantity = Convert.ToDecimal(record["KitQuantity"]),
                RequestingDepartment = Convert.ToString(record["RequestingDepartment"]) ?? string.Empty,
                SlipDate = Convert.ToDateTime(record["SlipDate"]),
                IsFinalSaved = record["IsFinalSaved"] != DBNull.Value && Convert.ToBoolean(record["IsFinalSaved"])
            };
        }

        private static RequisitionSlipLine ReadSlipLine(IDataRecord record)
        {
            return new RequisitionSlipLine
            {
                SlipDetailId = Convert.ToInt32(record["SlipDetailId"]),
                ComponentId = Convert.ToInt32(record["ComponentId"]),
                SerialNumber = Convert.ToInt32(record["LineItemSNo"]),
                MaterialDescription = Convert.ToString(record["MaterialDescription"]) ?? string.Empty,
                Identification = Convert.ToString(record["Identification"]) ?? string.Empty,
                BomQuantity = Convert.ToDecimal(record["BomQuantity"]),
                UnitOfMeasure = Convert.ToString(record["UOM"]) ?? "Pcs",
                RequiredQuantity = Convert.ToDecimal(record["QuantityRequired"]),
                QuantityIssued = Convert.ToDecimal(record["QuantityIssued"]),
                Remark = Convert.ToString(record["Remark"]) ?? string.Empty
            };
        }

        private static void RebuildRequisitionFinal(
            SqlConnection connection,
            SqlTransaction transaction,
            int projectId)
        {
            const string sql = @"
MERGE dbo.MaterialRequisitionFinal AS target
USING
(
    SELECT
        s.ProjectId,
        s.ProjectName,
        d.ComponentId,
        MAX(d.MaterialDescription) AS MaterialDescription,
        MAX(d.Identification) AS Identification,
        MAX(d.UOM) AS UOM,
        SUM(d.QuantityRequired) AS TotalRequired,
        SUM(d.QuantityIssued) AS TotalIssued
    FROM dbo.MaterialRequisitionSlips s
    INNER JOIN dbo.RequisitionSlipDetails d ON d.SlipId = s.SlipId
    WHERE s.ProjectId = @ProjectId
    GROUP BY s.ProjectId, s.ProjectName, d.ComponentId
) AS source
ON target.ProjectId = source.ProjectId
AND target.ComponentId = source.ComponentId
WHEN MATCHED THEN
    UPDATE SET
        ProjectName = source.ProjectName,
        MaterialDescription = source.MaterialDescription,
        Identification = source.Identification,
        UOM = source.UOM,
        TotalRequired = source.TotalRequired,
        TotalIssued = source.TotalIssued,
        Balance = source.TotalRequired - source.TotalIssued,
        UpdatedAt = GETDATE()
WHEN NOT MATCHED THEN
    INSERT
    (
        ProjectId,
        ProjectName,
        ComponentId,
        MaterialDescription,
        Identification,
        UOM,
        TotalRequired,
        TotalIssued,
        Balance,
        Remarks,
        UpdatedAt
    )
    VALUES
    (
        source.ProjectId,
        source.ProjectName,
        source.ComponentId,
        source.MaterialDescription,
        source.Identification,
        source.UOM,
        source.TotalRequired,
        source.TotalIssued,
        source.TotalRequired - source.TotalIssued,
        N'',
        GETDATE()
    );

DELETE target
FROM dbo.MaterialRequisitionFinal target
WHERE target.ProjectId = @ProjectId
  AND NOT EXISTS
  (
      SELECT 1
      FROM dbo.MaterialRequisitionSlips s
      INNER JOIN dbo.RequisitionSlipDetails d ON d.SlipId = s.SlipId
      WHERE s.ProjectId = target.ProjectId
        AND d.ComponentId = target.ComponentId
  );";

            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
                command.ExecuteNonQuery();
            }
        }


        private static string GenerateRequisitionSlipNo(int projectId)
        {
            string projectPart = projectId > 0
                ? "-P" + projectId.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;

            return "MRS-" +
                   DateTime.Now.ToString("yyyyMMddHHmmssfff", System.Globalization.CultureInfo.InvariantCulture) +
                   projectPart;
        }

        private void EnsureRequisitionSchemaCompatibility(SqlConnection connection)
        {
            const string sql = @"
IF OBJECT_ID(N'dbo.MaterialRequisitionSlips', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaterialRequisitionSlips
    (
        SlipId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RequisitionSlipNo NVARCHAR(50) NOT NULL,
        SlipNumber NVARCHAR(50) NULL,
        ProjectId INT NOT NULL,
        ProjectName NVARCHAR(200) NOT NULL,
        MeterTypeId INT NULL,
        MeterTypeName NVARCHAR(200) NULL,
        ProductName NVARCHAR(200) NULL,
        KitQuantity DECIMAL(18,4) NOT NULL DEFAULT(0),
        RequestingDepartment NVARCHAR(100) NULL,
        SlipDate DATETIME NOT NULL DEFAULT(GETDATE()),
        IsFinalSaved BIT NOT NULL DEFAULT(0),
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'SlipNumber') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionSlips
    ADD SlipNumber NVARCHAR(50) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'RequisitionSlipNo') IS NULL
BEGIN
    ALTER TABLE dbo.MaterialRequisitionSlips
    ADD RequisitionSlipNo NVARCHAR(50) NULL;
END;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'ProjectId') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD ProjectId INT NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'ProjectName') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD ProjectName NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'MeterTypeId') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD MeterTypeId INT NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'MeterTypeName') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD MeterTypeName NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'ProductName') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD ProductName NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'KitQuantity') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD KitQuantity DECIMAL(18,4) NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'RequestingDepartment') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD RequestingDepartment NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'SlipDate') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD SlipDate DATETIME NOT NULL DEFAULT(GETDATE());

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'IsFinalSaved') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD IsFinalSaved BIT NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'CreatedAt') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD CreatedAt DATETIME NOT NULL DEFAULT(GETDATE());

IF COL_LENGTH('dbo.MaterialRequisitionSlips', 'UpdatedAt') IS NULL
    ALTER TABLE dbo.MaterialRequisitionSlips ADD UpdatedAt DATETIME NULL;

UPDATE dbo.MaterialRequisitionSlips
SET RequisitionSlipNo =
    COALESCE
    (
        NULLIF(LTRIM(RTRIM(RequisitionSlipNo)), N''),
        NULLIF(LTRIM(RTRIM(SlipNumber)), N''),
        N'MRS-' + CONVERT(NVARCHAR(20), SlipId)
    )
WHERE RequisitionSlipNo IS NULL
   OR LTRIM(RTRIM(RequisitionSlipNo)) = N'';

UPDATE dbo.MaterialRequisitionSlips
SET SlipNumber = RequisitionSlipNo
WHERE SlipNumber IS NULL
   OR LTRIM(RTRIM(SlipNumber)) = N'';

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
        ON c.object_id = dc.parent_object_id
       AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.MaterialRequisitionSlips')
      AND c.name = N'RequisitionSlipNo'
)
BEGIN
    ALTER TABLE dbo.MaterialRequisitionSlips
    ADD CONSTRAINT DF_MaterialRequisitionSlips_RequisitionSlipNo
    DEFAULT
    (
        N'MRS-' +
        REPLACE(REPLACE(REPLACE(CONVERT(NVARCHAR(23), GETDATE(), 121), N'-', N''), N':', N''), N' ', N'')
    )
    FOR RequisitionSlipNo;
END;

IF OBJECT_ID(N'dbo.RequisitionSlipDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RequisitionSlipDetails
    (
        SlipDetailId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SlipId INT NOT NULL,
        ComponentId INT NULL,
        LineItemSNo INT NOT NULL DEFAULT(0),
        MaterialDescription NVARCHAR(500) NULL,
        Identification NVARCHAR(500) NULL,
        BomQuantity DECIMAL(18,4) NOT NULL DEFAULT(0),
        UOM NVARCHAR(50) NULL,
        QuantityRequired DECIMAL(18,4) NOT NULL DEFAULT(0),
        QuantityIssued DECIMAL(18,4) NOT NULL DEFAULT(0),
        Remark NVARCHAR(500) NULL
    );
END;

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'SlipId') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD SlipId INT NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'ComponentId') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD ComponentId INT NULL;

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'LineItemSNo') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD LineItemSNo INT NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'MaterialDescription') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD MaterialDescription NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'Identification') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD Identification NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'BomQuantity') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD BomQuantity DECIMAL(18,4) NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'UOM') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD UOM NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'QuantityRequired') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD QuantityRequired DECIMAL(18,4) NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'QuantityIssued') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD QuantityIssued DECIMAL(18,4) NOT NULL DEFAULT(0);

IF COL_LENGTH('dbo.RequisitionSlipDetails', 'Remark') IS NULL
    ALTER TABLE dbo.RequisitionSlipDetails ADD Remark NVARCHAR(500) NULL;

IF OBJECT_ID(N'dbo.MaterialRequisitionFinal', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaterialRequisitionFinal
    (
        FinalId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ProjectId INT NOT NULL,
        ProjectName NVARCHAR(200) NULL,
        ComponentId INT NOT NULL,
        MaterialDescription NVARCHAR(500) NULL,
        Identification NVARCHAR(500) NULL,
        UOM NVARCHAR(50) NULL,
        TotalRequired DECIMAL(18,4) NOT NULL DEFAULT(0),
        TotalIssued DECIMAL(18,4) NOT NULL DEFAULT(0),
        Balance DECIMAL(18,4) NOT NULL DEFAULT(0),
        Remarks NVARCHAR(500) NULL,
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'UpdatedAt') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD UpdatedAt DATETIME NULL;

IF COL_LENGTH('dbo.MaterialRequisitionFinal', 'UOM') IS NULL
    ALTER TABLE dbo.MaterialRequisitionFinal ADD UOM NVARCHAR(50) NULL;
";

            using (var command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public string GetLatestReceiverEmail()
        {
            const string sql = @"
SELECT TOP (1) ReceiverEmail
FROM dbo.EmailSettings
WHERE NULLIF(LTRIM(RTRIM(ReceiverEmail)), N'') IS NOT NULL
ORDER BY CreatedAt DESC, Id DESC;";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                var value = command.ExecuteScalar();
                return value == null || value == DBNull.Value
                    ? null
                    : Convert.ToString(value).Trim();
            }
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        private string ResolveMeterTypeNameColumn(SqlConnection connection)
        {
            if (!string.IsNullOrWhiteSpace(meterTypeNameColumn))
            {
                return meterTypeNameColumn;
            }

            const string sql = @"
SELECT columnInfo.name
FROM sys.columns columnInfo
INNER JOIN sys.tables tableInfo
    ON tableInfo.object_id = columnInfo.object_id
INNER JOIN sys.types typeInfo
    ON typeInfo.user_type_id = columnInfo.user_type_id
WHERE tableInfo.schema_id = SCHEMA_ID(N'dbo')
  AND tableInfo.name = N'MeterTypes'
  AND typeInfo.name IN (N'varchar', N'nvarchar', N'char', N'nchar')
ORDER BY columnInfo.column_id;";

            var available = new List<string>();
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    available.Add(Convert.ToString(reader[0]) ?? string.Empty);
                }
            }

            var preferred = new[]
            {
                "MeterTypeName",
                "MeterType",
                "TypeName",
                "Name",
                "Description",
                "MeterDescription"
            };

            meterTypeNameColumn = preferred.FirstOrDefault(
                                      candidate => available.Any(
                                          value => string.Equals(value, candidate, StringComparison.OrdinalIgnoreCase)))
                                  ?? available.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(meterTypeNameColumn))
            {
                throw new InvalidOperationException(
                    "dbo.MeterTypes has no text column for the meter type name. Run Scripts\\MechanicalBomSetup.sql.");
            }

            return meterTypeNameColumn;
        }

        private static void EnsureDefaultMeterTypes(SqlConnection connection, string nameColumn)
        {
            using (var countCommand = new SqlCommand(
                       "SELECT COUNT(1) FROM dbo.MeterTypes " +
                       "WHERE NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(200), " + QuoteIdentifier(nameColumn) + "))), N'') IS NOT NULL;",
                       connection))
            {
                if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0)
                {
                    return;
                }
            }

            var defaults = new[]
            {
                "AC 1 Phase 2 Wire Energy Meter",
                "AC 3 Phase 4 Wire Energy Meter",
                "Smart Meter",
                "Prepaid Meter",
                "Special Meter"
            };

            foreach (var meterType in defaults)
            {
                using (var insert = new SqlCommand(
                           "INSERT INTO dbo.MeterTypes (" + QuoteIdentifier(nameColumn) + ") VALUES (@Name);",
                           connection))
                {
                    insert.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = meterType;
                    insert.ExecuteNonQuery();
                }
            }
        }

        private static ComponentInfo SaveComponent(
            SqlConnection connection,
            SqlTransaction transaction,
            string partNo,
            string description,
            string materialSpec,
            string unitOfMeasure)
        {
            const string selectSql = @"
SELECT TOP (1)
    ComponentId,
    PartNo,
    Description,
    MaterialSpec,
    COALESCE(NULLIF(UnitOfMeasure, N''), N'Pcs') AS UnitOfMeasure
FROM dbo.MasterComponents WITH (UPDLOCK, HOLDLOCK)
WHERE LTRIM(RTRIM(PartNo)) = LTRIM(RTRIM(@PartNo))
ORDER BY ComponentId;";

            ComponentInfo existing;
            using (var select = new SqlCommand(selectSql, connection, transaction))
            {
                select.Parameters.Add("@PartNo", SqlDbType.NVarChar, 100).Value = partNo.Trim();
                using (var reader = select.ExecuteReader())
                {
                    existing = reader.Read() ? ReadComponent(reader) : null;
                }
            }

            if (existing != null)
            {
                using (var update = new SqlCommand(
                           @"UPDATE dbo.MasterComponents
                             SET Description = @Description,
                                 MaterialSpec = @MaterialSpec,
                                 UnitOfMeasure = @UnitOfMeasure
                             WHERE ComponentId = @ComponentId;",
                           connection,
                           transaction))
                {
                    update.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description.Trim();
                    update.Parameters.Add("@MaterialSpec", SqlDbType.NVarChar, 500).Value = DbValue(materialSpec);
                    update.Parameters.Add("@UnitOfMeasure", SqlDbType.NVarChar, 50).Value =
                        string.IsNullOrWhiteSpace(unitOfMeasure) ? "Pcs" : unitOfMeasure.Trim();
                    update.Parameters.Add("@ComponentId", SqlDbType.Int).Value = existing.ComponentId;
                    update.ExecuteNonQuery();
                }

                existing.Description = description.Trim();
                existing.MaterialSpec = materialSpec.Trim();
                existing.UnitOfMeasure = string.IsNullOrWhiteSpace(unitOfMeasure)
                    ? "Pcs"
                    : unitOfMeasure.Trim();
                return existing;
            }

            const string insertSql = @"
INSERT INTO dbo.MasterComponents
    (PartNo, Description, MaterialSpec, UnitOfMeasure)
OUTPUT
    INSERTED.ComponentId,
    INSERTED.PartNo,
    INSERTED.Description,
    INSERTED.MaterialSpec,
    INSERTED.UnitOfMeasure
VALUES
    (@PartNo, @Description, @MaterialSpec, @UnitOfMeasure);";

            using (var insertCommand = new SqlCommand(insertSql, connection, transaction))
            {
                insertCommand.Parameters.Add("@PartNo", SqlDbType.NVarChar, 100).Value = partNo.Trim();
                insertCommand.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description.Trim();
                insertCommand.Parameters.Add("@MaterialSpec", SqlDbType.NVarChar, 500).Value = DbValue(materialSpec);
                insertCommand.Parameters.Add("@UnitOfMeasure", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(unitOfMeasure) ? "Pcs" : unitOfMeasure.Trim();

                using (var insertedReader = insertCommand.ExecuteReader())
                {
                    if (!insertedReader.Read())
                    {
                        throw new InvalidOperationException("The component could not be saved.");
                    }

                    return ReadComponent(insertedReader);
                }
            }
        }

        private static ComponentInfo ReadComponent(IDataRecord record)
        {
            return new ComponentInfo
            {
                ComponentId = Convert.ToInt32(record["ComponentId"]),
                PartNo = Convert.ToString(record["PartNo"]) ?? string.Empty,
                Description = Convert.ToString(record["Description"]) ?? string.Empty,
                MaterialSpec = Convert.ToString(record["MaterialSpec"]) ?? string.Empty,
                UnitOfMeasure = Convert.ToString(record["UnitOfMeasure"]) ?? "Pcs"
            };
        }

        private static void AddProjectItemParameters(
            SqlCommand command,
            int projectId,
            int componentId,
            decimal quantity)
        {
            command.Parameters.Add("@ProjectId", SqlDbType.Int).Value = projectId;
            command.Parameters.Add("@ComponentId", SqlDbType.Int).Value = componentId;
            command.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = quantity;
            command.Parameters["@Quantity"].Precision = 18;
            command.Parameters["@Quantity"].Scale = 4;
        }

        private static object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static string QuoteIdentifier(string identifier)
        {
            return "[" + identifier.Replace("]", "]]") + "]";
        }

        private static List<BomGridItem> GetDefaultComponents(string meterTypeName)
        {
            var name = (meterTypeName ?? string.Empty).Trim().ToUpperInvariant();

            if (name.Contains("1 PHASE") ||
                name.Contains("PHASE 1") ||
                name.Contains("1-PHASE") ||
                name.Contains("SINGLE PHASE"))
            {
                return new List<BomGridItem>
                {
                    Default("LAN-MECH-001", "Meter Top Transparent Cover Casing", "Polycarbonate (PC)", "Pcs", 1),
                    Default("LAN-MECH-002", "Neoprene Sealing Gasket Weather Strip", "Synthetic Rubber", "Mtr", 1),
                    Default("LAN-MECH-003", "M3 Stainless Steel Fastener Screw", "SS304", "Pcs", 1),
                    Default("LAN-MECH-004", "Base Brass Terminal Block Connector", "C3604 Brass", "Pcs", 1)
                };
            }

            if (name.Contains("3 PHASE") ||
                name.Contains("PHASE 3") ||
                name.Contains("3-PHASE") ||
                name.Contains("THREE PHASE"))
            {
                return new List<BomGridItem>
                {
                    Default("LAN-3PH-001", "Three Phase Meter Top Cover", "Polycarbonate", "Pcs", 1),
                    Default("LAN-3PH-002", "Three Phase Terminal Block Assembly", "Brass / Copper", "Pcs", 1),
                    Default("LAN-3PH-003", "CT Mounting Support", "ABS", "Pcs", 3),
                    Default("LAN-3PH-004", "Sealing Screw Set", "SS304", "Set", 1)
                };
            }

            if (name.Contains("SMART"))
            {
                return new List<BomGridItem>
                {
                    Default("LAN-SMART-001", "Smart Meter Transparent Cover", "Polycarbonate", "Pcs", 1),
                    Default("LAN-SMART-002", "Communication Module Housing", "ABS", "Pcs", 1),
                    Default("LAN-SMART-003", "Optical Port Window", "Transparent PC", "Pcs", 1),
                    Default("LAN-SMART-004", "Terminal Cover", "Polycarbonate", "Pcs", 1)
                };
            }

            if (name.Contains("PREPAID"))
            {
                return new List<BomGridItem>
                {
                    Default("LAN-PRE-001", "Prepaid Meter Top Cover", "Polycarbonate", "Pcs", 1),
                    Default("LAN-PRE-002", "Keypad Housing", "ABS", "Pcs", 1),
                    Default("LAN-PRE-003", "Display Window", "Transparent PC", "Pcs", 1),
                    Default("LAN-PRE-004", "Terminal Sealing Cover", "Polycarbonate", "Pcs", 1)
                };
            }

            if (name.Contains("SPECIAL"))
            {
                return new List<BomGridItem>
                {
                    Default("LAN-SP-001", "Special Meter Enclosure", "Polycarbonate", "Pcs", 1),
                    Default("LAN-SP-002", "Custom Mounting Plate", "MS / ABS", "Pcs", 1),
                    Default("LAN-SP-003", "Special Sealing Kit", "Rubber / SS", "Set", 1),
                    Default("LAN-SP-004", "Terminal Assembly", "Brass", "Pcs", 1)
                };
            }

            return new List<BomGridItem>();
        }

        private static BomGridItem Default(
            string partNo,
            string description,
            string materialSpec,
            string unitOfMeasure,
            decimal quantity)
        {
            return new BomGridItem
            {
                PartNo = partNo,
                Description = description,
                MaterialSpec = materialSpec,
                UnitOfMeasure = unitOfMeasure,
                Quantity = quantity
            };
        }
    }
}
