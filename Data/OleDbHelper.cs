using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;

namespace pryAutosChalimond.Data
{
    internal static class OleDbHelper
    {
        // Nota: en OleDb los parámetros son posicionales (?), el nombre NO importa.
        public static void ExecuteNonQuery(string connectionString, string sql, IList<object> parameters = null)
        {
            using (var conn = new OleDbConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;

                if (parameters != null)
                {
                    foreach (var value in parameters)
                    {
                        var p = cmd.CreateParameter();
                        p.ParameterName = string.Empty;

                        if (value == null || value == DBNull.Value)
                        {
                            p.Value = DBNull.Value;
                        }
                        else if (value is DateTime dt)
                        {
                            p.OleDbType = OleDbType.Date;
                            p.Value = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second); // Strip milliseconds
                        }
                        else if (value is bool b)
                        {
                            p.OleDbType = OleDbType.Boolean;
                            p.Value = b;
                        }
                        else if (value is decimal dec)
                        {
                            p.OleDbType = OleDbType.Currency;
                            p.Value = dec;
                        }
                        else
                        {
                            p.Value = value;
                        }

                        cmd.Parameters.Add(p);
                    }
                }

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (OleDbException ex)
                {
                    throw BuildDetailedException(ex, sql, parameters);
                }
            }
        }

        public static object ExecuteScalar(string connectionString, string sql, IList<object> parameters = null)
        {
            using (var conn = new OleDbConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;

                if (parameters != null)
                {
                    foreach (var value in parameters)
                    {
                        var p = cmd.CreateParameter();
                        p.ParameterName = string.Empty;

                        if (value == null || value == DBNull.Value)
                        {
                            p.Value = DBNull.Value;
                        }
                        else if (value is DateTime dt)
                        {
                            p.OleDbType = OleDbType.Date;
                            p.Value = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second); // Strip milliseconds
                        }
                        else if (value is bool b)
                        {
                            p.OleDbType = OleDbType.Boolean;
                            p.Value = b;
                        }
                        else if (value is decimal dec)
                        {
                            p.OleDbType = OleDbType.Currency;
                            p.Value = dec;
                        }
                        else
                        {
                            p.Value = value;
                        }

                        cmd.Parameters.Add(p);
                    }
                }

                try
                {
                    return cmd.ExecuteScalar();
                }
                catch (OleDbException ex)
                {
                    throw BuildDetailedException(ex, sql, parameters);
                }
            }
        }

        private static Exception BuildDetailedException(OleDbException ex, string sql, IList<object> parameters)
        {
            var sb = new StringBuilder();
            sb.AppendLine(ex.Message);
            sb.AppendLine("--- SQL ---");
            sb.AppendLine(sql);
            sb.AppendLine("--- PARAMS ---");

            if (parameters == null || parameters.Count == 0)
            {
                sb.AppendLine("(sin parámetros)");
            }
            else
            {
                for (var i = 0; i < parameters.Count; i++)
                {
                    var p = parameters[i];
                    var type = p == null || p == DBNull.Value ? "DBNull" : p.GetType().Name;
                    var value = p == null || p == DBNull.Value ? "NULL" : p.ToString();
                    sb.AppendLine($"[{i}] type={type}, value={value}");
                }
            }

            return new InvalidOperationException(sb.ToString(), ex);
        }
    }
}

