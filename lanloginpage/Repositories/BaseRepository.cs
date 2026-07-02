using System;
using System.Data;
using System.Data.SqlClient;

namespace lanloginpage.Repositories
{
    public abstract class BaseRepository
    {
        // Connection string pointing to your local ERP database
        protected readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Trusted_Connection=True;";

        /// <summary>
        /// Standard Approach: Returns a clean, closed connection instance.
        /// Use this for new code wrapped in explicit 'using' blocks.
        /// </summary>
        protected SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Legacy Helper: Returns a guaranteed OPEN connection.
        /// Use this to fix the Dropdown and BOM Catalog "connection is closed" errors instantly.
        /// </summary>
        protected SqlConnection GetOpenConnection()
        {
            var conn = new SqlConnection(_connectionString);
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
            return conn;
        }
    }
}