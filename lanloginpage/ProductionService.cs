using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LanEngineeringERP
{
    public class ProductionService
    {
        private readonly string _connectionString = "Server=localhost;Database=LAN_Production_ERP;Trusted_Connection=True;TrustServerCertificate=True;";

        // Enforces compliance with Format No.: LAN/STR/F-05
        public (int SlipId, string SlipNumber) GenerateLanRequisitionSlip(string projectName, string meterType, int targetVolume, string creatorName)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("usp_GenerateMaterialRequisitionSlip", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                    cmd.Parameters.AddWithValue("@MeterType", meterType);
                    cmd.Parameters.AddWithValue("@TargetVolume", targetVolume);
                    cmd.Parameters.AddWithValue("@CreatedBy", creatorName);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                Convert.ToInt32(reader["GeneratedSlipId"]),
                                reader["GeneratedSlipNumber"].ToString()
                            );
                        }
                    }
                }
            }
            throw new Exception("LAN ERP Engine failed to calculate multiplier metrics.");
        }

        public void FinalizeSlipToStorehouse(int slipId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("usp_FinalizeRequisitionSlip", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SlipId", slipId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}