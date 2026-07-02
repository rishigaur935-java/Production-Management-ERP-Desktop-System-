using lanloginpage.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace lanloginpage.Repositories
{
    public class ProjectRepository : BaseRepository
    {
        public bool Add(Project proj)
        {
            const string sql = @"
                INSERT INTO Projects
                (
                    ProjectNumber,
                    ProjectName,
                    MeterType,
                    Status,
                    CreatedDate
                )
                VALUES
                (
                    @Number,
                    @Name,
                    @MeterType,
                    'Open',
                    GETDATE()
                );";

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Number", SqlDbType.VarChar, 50).Value = proj.ProjectNumber;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = proj.ProjectName;
                    cmd.Parameters.Add("@MeterType", SqlDbType.NVarChar, 50).Value =
                        (object)proj.MeterType ?? DBNull.Value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateStatus(int id, string status)
        {
            const string sql = @"
                UPDATE Projects
                SET Status = @Status,
                    ModifiedDate = GETDATE()
                WHERE ProjectID = @ID;";

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Project> GetAll()
        {
            var list = new List<Project>();

            const string sql = @"
                SELECT *
                FROM Projects
                ORDER BY CreatedDate DESC;";

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Project
                        {
                            ProjectID = Convert.ToInt32(rdr["ProjectID"]),
                            ProjectNumber = rdr["ProjectNumber"].ToString(),
                            ProjectName = rdr["ProjectName"].ToString(),
                            MeterType = rdr["MeterType"] == DBNull.Value
                                ? ""
                                : rdr["MeterType"].ToString(),
                            Status = rdr["Status"].ToString(),
                            CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                            ModifiedDate = rdr["ModifiedDate"] == DBNull.Value
                                ? null
                                : (DateTime?)Convert.ToDateTime(rdr["ModifiedDate"])
                        });
                    }
                }
            }

            return list;
        }

        public List<Project> Search(string name, string number)
        {
            var list = new List<Project>();

            const string sql = @"
                SELECT *
                FROM Projects
                WHERE ProjectName LIKE @Name
                  AND ProjectNumber LIKE @Number
                ORDER BY CreatedDate DESC;";

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150)
                        .Value = "%" + (name ?? "") + "%";

                    cmd.Parameters.Add("@Number", SqlDbType.VarChar, 50)
                        .Value = "%" + (number ?? "") + "%";

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            list.Add(new Project
                            {
                                ProjectID = Convert.ToInt32(rdr["ProjectID"]),
                                ProjectNumber = rdr["ProjectNumber"].ToString(),
                                ProjectName = rdr["ProjectName"].ToString(),
                                MeterType = rdr["MeterType"] == DBNull.Value
                                    ? ""
                                    : rdr["MeterType"].ToString(),
                                Status = rdr["Status"].ToString(),
                                CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                                ModifiedDate = rdr["ModifiedDate"] == DBNull.Value
                                    ? null
                                    : (DateTime?)Convert.ToDateTime(rdr["ModifiedDate"])
                            });
                        }
                    }
                }
            }

            return list;
        }
    }
}