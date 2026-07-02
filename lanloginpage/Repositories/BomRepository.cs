using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using lanloginpage.Models;

namespace lanloginpage.Repositories
{
    public class BomRepository : BaseRepository
    {
        public bool SaveBOM(BomHeader header)
        {
            using (var conn = GetConnection())
            {
                conn.Open(); // 🎯 Explicitly open the connection before initiating a database transaction
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Check if we need to insert or update the header
                        if (header.BomID == 0)
                        {
                            const string sqlInsHeader = @"
                                INSERT INTO BomHeaders (ProjectID, BomNumber, BaseMeterLength, RevisionNumber, Notes, IsActive, CreatedDate)
                                VALUES (@ProjectID, @BomNumber, @BaseMeterLength, @RevisionNumber, @Notes, @IsActive, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            using (var cmd = new SqlCommand(sqlInsHeader, conn, trans))
                            {
                                cmd.Parameters.Add("@ProjectID", SqlDbType.Int).Value = header.ProjectID;
                                cmd.Parameters.Add("@BomNumber", SqlDbType.VarChar, 50).Value = header.BomNumber;
                                cmd.Parameters.Add("@BaseMeterLength", SqlDbType.Decimal).Value = header.BaseMeterLength;
                                cmd.Parameters.Add("@RevisionNumber", SqlDbType.Int).Value = header.RevisionNumber;
                                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value = (object)header.Notes ?? DBNull.Value;
                                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = header.IsActive;

                                header.BomID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            const string sqlUpdHeader = @"
                                UPDATE BomHeaders 
                                SET BaseMeterLength = @BaseMeterLength, RevisionNumber = @RevisionNumber, 
                                    Notes = @Notes, IsActive = @IsActive 
                                WHERE BomID = @BomID;";

                            using (var cmd = new SqlCommand(sqlUpdHeader, conn, trans))
                            {
                                cmd.Parameters.Add("@BomID", SqlDbType.Int).Value = header.BomID;
                                cmd.Parameters.Add("@BaseMeterLength", SqlDbType.Decimal).Value = header.BaseMeterLength;
                                cmd.Parameters.Add("@RevisionNumber", SqlDbType.Int).Value = header.RevisionNumber;
                                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value = (object)header.Notes ?? DBNull.Value;
                                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = header.IsActive;

                                cmd.ExecuteNonQuery();
                            }

                            // Wipe out previous detail lines to rebuild clean map states
                            const string sqlDelDetails = "DELETE FROM BomDetails WHERE BomID = @BomID;";
                            using (var cmdDel = new SqlCommand(sqlDelDetails, conn, trans))
                            {
                                cmdDel.Parameters.Add("@BomID", SqlDbType.Int).Value = header.BomID;
                                cmdDel.ExecuteNonQuery();
                            }
                        }

                        // 2. Insert detail records
                        const string sqlInsDetail = @"
                            INSERT INTO BomDetails (BomID, ComponentID, BaseQuantity, CalculatedQty, OverrideQty, Remarks)
                            VALUES (@BomID, @ComponentID, @BaseQuantity, @CalculatedQty, @OverrideQty, @Remarks);";

                        foreach (var item in header.Details)
                        {
                            using (var cmdDet = new SqlCommand(sqlInsDetail, conn, trans))
                            {
                                cmdDet.Parameters.Add("@BomID", SqlDbType.Int).Value = header.BomID;
                                cmdDet.Parameters.Add("@ComponentID", SqlDbType.Int).Value = item.ComponentID;
                                cmdDet.Parameters.Add("@BaseQuantity", SqlDbType.Decimal).Value = item.BaseQuantity;
                                cmdDet.Parameters.Add("@CalculatedQty", SqlDbType.Decimal).Value = item.CalculatedQty;
                                cmdDet.Parameters.Add("@OverrideQty", SqlDbType.Decimal).Value = (object)item.OverrideQty ?? DBNull.Value;
                                cmdDet.Parameters.Add("@Remarks", SqlDbType.NVarChar, 250).Value = (object)item.Remarks ?? DBNull.Value;

                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public BomHeader GetByID(int bomId)
        {
            BomHeader header = null;
            const string sqlHeader = @"
                SELECT b.*, p.ProjectName, p.MeterType 
                FROM BomHeaders b
                JOIN Projects p ON b.ProjectID = p.ProjectID
                WHERE b.BomID = @BomID;";

            using (var conn = GetConnection())
            {
                conn.Open(); // 🎯 Explicitly open the connection safely inside this query scope
                using (var cmd = new SqlCommand(sqlHeader, conn))
                {
                    cmd.Parameters.Add("@BomID", SqlDbType.Int).Value = bomId;
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            header = new BomHeader
                            {
                                BomID = Convert.ToInt32(rdr["BomID"]),
                                ProjectID = Convert.ToInt32(rdr["ProjectID"]),
                                BomNumber = rdr["BomNumber"].ToString(),
                                BaseMeterLength = Convert.ToDecimal(rdr["BaseMeterLength"]),
                                RevisionNumber = Convert.ToInt32(rdr["RevisionNumber"]),
                                Notes = rdr["Notes"] != DBNull.Value ? rdr["Notes"].ToString() : null,
                                IsActive = Convert.ToBoolean(rdr["IsActive"]),
                                CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                                ProjectName = rdr["ProjectName"].ToString(),
                                MeterType = rdr["MeterType"].ToString()
                            };
                        }
                    }
                }

                if (header != null)
                {
                    // Pass the existing open connection to avoid open-state conflict issues
                    header.Details = GetDetailsByBomID(bomId, conn);
                }
            }
            return header;
        }

        public List<BomHeader> SearchBOMs(string projectFilter, string bomNumFilter)
        {
            var list = new List<BomHeader>();
            const string sql = @"
                SELECT b.*, p.ProjectName, p.MeterType 
                FROM BomHeaders b
                JOIN Projects p ON b.ProjectID = p.ProjectID
                WHERE p.ProjectName LIKE @Proj AND b.BomNumber LIKE @BomNum
                ORDER BY b.CreatedDate DESC;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Proj", SqlDbType.NVarChar, 150).Value = "%" + (projectFilter ?? "") + "%";
                cmd.Parameters.Add("@BomNum", SqlDbType.VarChar, 50).Value = "%" + (bomNumFilter ?? "") + "%";

                conn.Open(); // 🎯 Explicitly open the connection before generating the DataReader
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new BomHeader
                        {
                            BomID = Convert.ToInt32(rdr["BomID"]),
                            ProjectID = Convert.ToInt32(rdr["ProjectID"]),
                            BomNumber = rdr["BomNumber"].ToString(),
                            BaseMeterLength = Convert.ToDecimal(rdr["BaseMeterLength"]),
                            RevisionNumber = Convert.ToInt32(rdr["RevisionNumber"]),
                            Notes = rdr["Notes"] != DBNull.Value ? rdr["Notes"].ToString() : null,
                            IsActive = Convert.ToBoolean(rdr["IsActive"]),
                            CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                            ProjectName = rdr["ProjectName"].ToString(),
                            MeterType = rdr["MeterType"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        private List<BomDetail> GetDetailsByBomID(int bomId, SqlConnection conn)
        {
            var details = new List<BomDetail>();
            const string sql = @"
                SELECT d.*, c.ComponentCode, c.ComponentName, c.Unit 
                FROM BomDetails d
                JOIN ComponentMaster c ON d.ComponentID = c.ComponentID
                WHERE d.BomID = @BomID;";

            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@BomID", SqlDbType.Int).Value = bomId;
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        details.Add(new BomDetail
                        {
                            BomDetailID = Convert.ToInt32(rdr["BomDetailID"]),
                            BomID = Convert.ToInt32(rdr["BomID"]),
                            ComponentID = Convert.ToInt32(rdr["ComponentID"]),
                            BaseQuantity = Convert.ToDecimal(rdr["BaseQuantity"]),
                            CalculatedQty = Convert.ToDecimal(rdr["CalculatedQty"]),
                            OverrideQty = rdr["OverrideQty"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["OverrideQty"]) : null,
                            Remarks = rdr["Remarks"] != DBNull.Value ? rdr["Remarks"].ToString() : null,
                            ComponentCode = rdr["ComponentCode"].ToString(),
                            ComponentName = rdr["ComponentName"].ToString(),
                            Unit = rdr["Unit"].ToString()
                        });
                    }
                }
            }
            return details;
        }
    }
}