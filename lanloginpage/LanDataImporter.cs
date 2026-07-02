using System;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;
using LumenWorks.Framework.IO.Csv;

namespace LanEngineeringERP
{
    public class LanDataImporter
    {
        private readonly string _connectionString = "Server=localhost;Database=LAN_Production_ERP;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Reads a LAN shop-floor CSV data file and imports its components directly into the Master Mechanical BOM table.
        /// </summary>
        public int ImportCsvToMechanicalBom(string filePath, int projectId, string meterType)
        {
            int rowsImported = 0;

            using (var csvReader = new CsvReader(new StreamReader(filePath, Encoding.UTF8), true))
            {
                // Ensure we skip any descriptive header metadata rows to find the actual table matrix headers
                // LAN standard structures usually start their column row with "S.No.,Material Description..."
                bool foundHeader = false;

                while (!foundHeader && csvReader.ReadNextRecord())
                {
                    // Check if the current row looks like your column definitions row
                    if (csvReader[0].Contains("S.No") || csvReader[1].Contains("Material Description") || csvReader[1].Contains("Part name"))
                    {
                        foundHeader = true;
                    }
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Loop through the data matrix rows sequentially
                    while (csvReader.ReadNextRecord())
                    {
                        string materialDescription = csvReader[1]?.Trim();
                        string identification = csvReader[2]?.Trim();
                        string rawQty = csvReader[3]?.Trim(); // Column position for Per-Unit ratio
                        string uom = csvReader[4]?.Trim();

                        // Clean up trailing rows, remarks blocks, or signatures
                        if (string.IsNullOrEmpty(materialDescription) || materialDescription.Contains("Signature"))
                            continue;

                        // Safely default or parse unit quantities
                        if (!decimal.TryParse(rawQty, out decimal unitQuantity))
                        {
                            unitQuantity = 1.000000m; // Default fallback multiplier
                        }
                        if (string.IsNullOrEmpty(uom)) uom = "Nos";

                        // Run our optimized SQL Server UPSERT MERGE script block
                        string mergeSql = @"
                            MERGE mechanical_bom AS target
                            USING (SELECT @projectId AS project_id, @meterType AS meter_type, @materialDescription AS material_description, @identification AS identification) AS source
                            ON (target.project_id = source.project_id AND target.meter_type = source.meter_type AND target.material_description = source.material_description AND target.identification = source.identification)
                            WHEN MATCHED THEN
                                UPDATE SET target.unit_quantity = @unitQuantity, target.uom = @uom
                            WHEN NOT MATCHED THEN
                                INSERT (project_id, meter_type, material_description, identification, unit_quantity, uom)
                                VALUES (source.project_id, source.meter_type, source.material_description, source.identification, @unitQuantity, @uom);";

                        using (SqlCommand cmd = new SqlCommand(mergeSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@projectId", projectId);
                            cmd.Parameters.AddWithValue("@meterType", meterType);
                            cmd.Parameters.AddWithValue("@materialDescription", materialDescription);
                            cmd.Parameters.AddWithValue("@identification", (object)identification ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@unitQuantity", unitQuantity);
                            cmd.Parameters.AddWithValue("@uom", uom);

                            cmd.ExecuteNonQuery();
                            rowsImported++;
                        }
                    }
                }
            }
            return rowsImported;
        }
    }
}