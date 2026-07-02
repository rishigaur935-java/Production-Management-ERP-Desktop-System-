using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using lanloginpage.Models;

namespace lanloginpage.Repositories
{
    public class ComponentRepository : BaseRepository
    {
        public bool Add(Component comp)
        {
            const string sql = @"INSERT INTO ComponentMaster 
                (ComponentCode, ComponentName, Description, Category, Unit, Rate, Supplier, Remarks, CreatedDate)
                VALUES (@Code, @Name, @Desc, @Cat, @Unit, @Rate, @Supplier, @Remarks, GETDATE());";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = comp.ComponentCode;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = comp.ComponentName;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 250).Value = (object)comp.Description ?? DBNull.Value;
                cmd.Parameters.Add("@Cat", SqlDbType.NVarChar, 50).Value = comp.Category;
                cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = comp.Unit;
                cmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = comp.Rate;
                cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar, 150).Value = (object)comp.Supplier ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1).Value = (object)comp.Remarks ?? DBNull.Value;

                conn.Open(); // 🎯 Explicitly open before execution
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Component comp)
        {
            const string sql = @"UPDATE ComponentMaster 
                SET ComponentName = @Name, Description = @Desc, Category = @Cat, 
                    Unit = @Unit, Rate = @Rate, Supplier = @Supplier, Remarks = @Remarks
                WHERE ComponentID = @ID;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = comp.ComponentID;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = comp.ComponentName;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 250).Value = (object)comp.Description ?? DBNull.Value;
                cmd.Parameters.Add("@Cat", SqlDbType.NVarChar, 50).Value = comp.Category;
                cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = comp.Unit;
                cmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = comp.Rate;
                cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar, 150).Value = (object)comp.Supplier ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1).Value = (object)comp.Remarks ?? DBNull.Value;

                conn.Open(); // 🎯 Explicitly open before execution
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM ComponentMaster WHERE ComponentID = @ID;";
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                conn.Open(); // 🎯 Explicitly open before execution
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Component> GetAll()
        {
            var list = new List<Component>();
            const string sql = "SELECT * FROM ComponentMaster ORDER BY ComponentCode ASC;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open(); // 🎯 Explicitly open connection before invoking the data reader pipeline
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapRow(rdr));
                    }
                }
            }
            return list;
        }

        public List<Component> Search(string criterion)
        {
            var list = new List<Component>();
            const string sql = @"SELECT * FROM ComponentMaster 
                WHERE ComponentCode LIKE @Criteria OR ComponentName LIKE @Criteria OR Category LIKE @Criteria 
                ORDER BY ComponentCode ASC;";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Criteria", SqlDbType.NVarChar, 150).Value = "%" + (criterion ?? "") + "%";

                conn.Open(); // 🎯 Explicitly open connection before invoking the data reader pipeline
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapRow(rdr));
                    }
                }
            }
            return list;
        }

        private Component MapRow(SqlDataReader rdr)
        {
            return new Component
            {
                ComponentID = Convert.ToInt32(rdr["ComponentID"]),
                ComponentCode = rdr["ComponentCode"].ToString(),
                ComponentName = rdr["ComponentName"].ToString(),
                Description = rdr["Description"] != DBNull.Value ? rdr["Description"].ToString() : null,
                Category = rdr["Category"].ToString(),
                Unit = rdr["Unit"].ToString(),
                Rate = Convert.ToDecimal(rdr["Rate"]),
                Supplier = rdr["Supplier"] != DBNull.Value ? rdr["Supplier"].ToString() : null,
                Remarks = rdr["Remarks"] != DBNull.Value ? rdr["Remarks"].ToString() : null,
                CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                ModifiedDate = rdr["ModifiedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rdr["ModifiedDate"]) : null
            };
        }
    }
}