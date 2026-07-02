using lanloginpage.Models; // Fixed casing to match your project namespace
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace lanloginpage.Repositories // Fixed casing to match your project namespace
{
    public class RequisitionRepository : BaseRepository
    {
        public bool SaveRequisition(RequisitionHeader req)
        {
            using (var conn = GetConnection())
            {
                conn.Open(); // 🎯 Connection cleanly initialized and opened safely inside this localized scope
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        if (req.RequisitionID == 0)
                        {
                            const string sqlHeader = @"
                                INSERT INTO RequisitionHeaders (BomID, ReqNumber, TargetMeter, Status, CreatedDate)
                                VALUES (@BomID, @ReqNumber, @TargetMeter, @Status, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            using (var cmd = new SqlCommand(sqlHeader, conn, trans))
                            {
                                cmd.Parameters.Add("@BomID", SqlDbType.Int).Value = req.BomID;
                                cmd.Parameters.Add("@ReqNumber", SqlDbType.VarChar, 50).Value = req.ReqNumber;
                                cmd.Parameters.Add("@TargetMeter", SqlDbType.Decimal).Value = req.TargetMeter;
                                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = req.Status;

                                req.RequisitionID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            const string sqlHeaderUpd = @"
                                UPDATE RequisitionHeaders 
                                SET Status = @Status, ModifiedDate = GETDATE() 
                                WHERE RequisitionID = @RequisitionID;";

                            using (var cmd = new SqlCommand(sqlHeaderUpd, conn, trans))
                            {
                                cmd.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = req.RequisitionID;
                                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = req.Status;
                                cmd.ExecuteNonQuery();
                            }

                            const string sqlDelDetails = "DELETE FROM RequisitionDetails WHERE RequisitionID = @RequisitionID;";
                            using (var cmdDel = new SqlCommand(sqlDelDetails, conn, trans))
                            {
                                cmdDel.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = req.RequisitionID;
                                cmdDel.ExecuteNonQuery();
                            }
                        }

                        const string sqlDetail = @"
                            INSERT INTO RequisitionDetails (RequisitionID, ComponentID, ScaledRequiredQty, ModifiedQty, IssuedQty, Remarks)
                            VALUES (@RequisitionID, @ComponentID, @ScaledRequiredQty, @ModifiedQty, @IssuedQty, @Remarks);";

                        foreach (var line in req.Details)
                        {
                            using (var cmdLine = new SqlCommand(sqlDetail, conn, trans))
                            {
                                cmdLine.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = req.RequisitionID;
                                cmdLine.Parameters.Add("@ComponentID", SqlDbType.Int).Value = line.ComponentID;
                                cmdLine.Parameters.Add("@ScaledRequiredQty", SqlDbType.Decimal).Value = line.ScaledRequiredQty;
                                cmdLine.Parameters.Add("@ModifiedQty", SqlDbType.Decimal).Value = line.ModifiedQty;
                                cmdLine.Parameters.Add("@IssuedQty", SqlDbType.Decimal).Value = line.IssuedQty;
                                cmdLine.Parameters.Add("@Remarks", SqlDbType.NVarChar, 250).Value = (object)line.Remarks ?? DBNull.Value;

                                cmdLine.ExecuteNonQuery();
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

        public bool IssueInventoryStock(int requisitionId, List<RequisitionDetail> itemsIssued)
        {
            using (var conn = GetConnection())
            {
                conn.Open(); // 🎯 Explicitly open the connection before beginning an explicit inventory ledger transaction
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        const string sqlDetailsUpdate = @"
                            UPDATE RequisitionDetails 
                            SET IssuedQty = IssuedQty + @IssuedDelta 
                            WHERE RequisitionID = @RequisitionID AND ComponentID = @ComponentID;";

                        const string sqlLedgerInsert = @"
                            INSERT INTO RequisitionFinalHistory (RequisitionID, ComponentID, QuantityIssued, TransactionDate)
                            VALUES (@RequisitionID, @ComponentID, @QuantityIssued, GETDATE());";

                        foreach (var item in itemsIssued)
                        {
                            if (item.IssuedQty <= 0) continue;

                            using (var cmdUpd = new SqlCommand(sqlDetailsUpdate, conn, trans))
                            {
                                cmdUpd.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = requisitionId;
                                cmdUpd.Parameters.Add("@ComponentID", SqlDbType.Int).Value = item.ComponentID;
                                cmdUpd.Parameters.Add("@IssuedDelta", SqlDbType.Decimal).Value = item.IssuedQty;
                                cmdUpd.ExecuteNonQuery();
                            }

                            using (var cmdLedger = new SqlCommand(sqlLedgerInsert, conn, trans))
                            {
                                cmdLedger.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = requisitionId;
                                cmdLedger.Parameters.Add("@ComponentID", SqlDbType.Int).Value = item.ComponentID;
                                cmdLedger.Parameters.Add("@QuantityIssued", SqlDbType.Decimal).Value = item.IssuedQty;
                                cmdLedger.ExecuteNonQuery();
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

        public List<RequisitionHeader> FilterRequisitions(string projectName, string reqNumber)
        {
            var data = new List<RequisitionHeader>();
            const string sql = @"
                SELECT r.*, p.ProjectName, b.BomNumber 
                FROM RequisitionHeaders r
                JOIN BomHeaders b ON r.BomID = b.BomID
                JOIN Projects p ON b.ProjectID = p.ProjectID
                WHERE p.ProjectName LIKE @ProjName AND r.ReqNumber LIKE @ReqNum
                ORDER BY r.CreatedDate DESC;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ProjName", SqlDbType.NVarChar, 150).Value = "%" + (projectName ?? "") + "%";
                cmd.Parameters.Add("@ReqNum", SqlDbType.VarChar, 50).Value = "%" + (reqNumber ?? "") + "%";

                conn.Open(); // 🎯 Connection cleanly opened for reading data streams
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        data.Add(new RequisitionHeader
                        {
                            RequisitionID = Convert.ToInt32(rdr["RequisitionID"]),
                            BomID = Convert.ToInt32(rdr["BomID"]),
                            ReqNumber = rdr["ReqNumber"].ToString(),
                            TargetMeter = Convert.ToDecimal(rdr["TargetMeter"]),
                            Status = rdr["Status"].ToString(),
                            CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                            ProjectName = rdr["ProjectName"].ToString(),
                            BomNumber = rdr["BomNumber"].ToString()
                        });
                    }
                }
            }
            return data;
        }

        public List<RequisitionDetail> GetRequisitionDetails(int requisitionId)
        {
            var lines = new List<RequisitionDetail>();
            const string sql = @"
                SELECT rd.*, c.ComponentCode, c.ComponentName, c.Unit 
                FROM RequisitionDetails rd
                JOIN ComponentMaster c ON rd.ComponentID = c.ComponentID
                WHERE rd.RequisitionID = @RequisitionID;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@RequisitionID", SqlDbType.Int).Value = requisitionId;

                conn.Open(); // 🎯 Connection cleanly opened for reading data streams
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lines.Add(new RequisitionDetail
                        {
                            ReqDetailID = Convert.ToInt32(rdr["ReqDetailID"]),
                            RequisitionID = Convert.ToInt32(rdr["RequisitionID"]),
                            ComponentID = Convert.ToInt32(rdr["ComponentID"]),
                            ScaledRequiredQty = Convert.ToDecimal(rdr["ScaledRequiredQty"]),
                            ModifiedQty = Convert.ToDecimal(rdr["ModifiedQty"]),
                            IssuedQty = Convert.ToDecimal(rdr["IssuedQty"]),
                            Remarks = rdr["Remarks"] != DBNull.Value ? rdr["Remarks"].ToString() : null,
                            ComponentCode = rdr["ComponentCode"].ToString(),
                            ComponentName = rdr["ComponentName"].ToString(),
                            Unit = rdr["Unit"].ToString()
                        });
                    }
                }
            }
            return lines;
        }

        public List<RequisitionFinalHistory> GetComponentTrackingMatrix(string project, string componentCode, string reqNum)
        {
            var ledger = new List<RequisitionFinalHistory>();
            const string sql = @"
                SELECT h.*, r.ReqNumber, p.ProjectName, c.ComponentCode, c.ComponentName, c.Unit 
                FROM RequisitionFinalHistory h
                JOIN RequisitionHeaders r ON h.RequisitionID = r.RequisitionID
                JOIN BomHeaders b ON r.BomID = b.BomID
                JOIN Projects p ON b.ProjectID = p.ProjectID
                JOIN ComponentMaster c ON h.ComponentID = c.ComponentID
                WHERE p.ProjectName LIKE @Proj AND c.ComponentCode LIKE @CompCode AND r.ReqNumber LIKE @ReqNum
                ORDER BY h.TransactionDate DESC;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Proj", SqlDbType.NVarChar, 150).Value = "%" + (project ?? "") + "%";
                cmd.Parameters.Add("@CompCode", SqlDbType.VarChar, 50).Value = "%" + (componentCode ?? "") + "%";
                cmd.Parameters.Add("@ReqNum", SqlDbType.VarChar, 50).Value = "%" + (reqNum ?? "") + "%";

                conn.Open(); // 🎯 Connection cleanly opened for reading data streams
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        ledger.Add(new RequisitionFinalHistory
                        {
                            FinalHistoryID = Convert.ToInt32(rdr["FinalHistoryID"]),
                            RequisitionID = Convert.ToInt32(rdr["RequisitionID"]),
                            ComponentID = Convert.ToInt32(rdr["ComponentID"]),
                            QuantityIssued = Convert.ToDecimal(rdr["QuantityIssued"]),
                            TransactionDate = Convert.ToDateTime(rdr["TransactionDate"]),
                            ReqNumber = rdr["ReqNumber"].ToString(),
                            ProjectName = rdr["ProjectName"].ToString(),
                            ComponentCode = rdr["ComponentCode"].ToString(),
                            ComponentName = rdr["ComponentName"].ToString(),
                            Unit = rdr["Unit"].ToString()
                        });
                    }
                }
            }
            return ledger;
        }
    }
}