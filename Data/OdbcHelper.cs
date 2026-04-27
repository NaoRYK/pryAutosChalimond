using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;

namespace pryAutosChalimond.Data
{
    internal static class OdbcHelper
    {
        public static void ExecuteNonQuery(string connectionString, string sql, IList<object> parameters = null)
        {
            using (var conn = new OdbcConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;

                if (parameters != null)
                {
                    foreach (var value in parameters)
                    {
                        cmd.Parameters.AddWithValue(string.Empty, value ?? DBNull.Value);
                    }
                }

                cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string connectionString, string sql, IList<object> parameters = null)
        {
            using (var conn = new OdbcConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;

                if (parameters != null)
                {
                    foreach (var value in parameters)
                    {
                        cmd.Parameters.AddWithValue(string.Empty, value ?? DBNull.Value);
                    }
                }

                return cmd.ExecuteScalar();
            }
        }
    }
}

