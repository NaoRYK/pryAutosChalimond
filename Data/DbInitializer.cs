using System;
using System.IO;
using System.Data.OleDb;
using pryAutosChalimond.Data.Sql;

namespace pryAutosChalimond.Data
{
    internal static class DbInitializer
    {
        private const string DatabaseFileName = "AutosChalimond_v2.mdb";

        public static string EnsureCreatedAndUpToDate()
        {
            var dbPath = DbPaths.GetDatabaseFilePath(DatabaseFileName);
            AccessDatabaseCreator.EnsureDatabaseFileExists(dbPath);

            var cs = DbConfig.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
            {
                throw new InvalidOperationException("No se encontró la connectionString 'AutosDb' en App.config.");
            }

            EnsureTables(cs);
            EnsureIndexes(cs);
            EnsureSeedData(cs);

            return dbPath;
        }

        public static string RebuildDatabase()
        {
            var dbPath = DbPaths.GetDatabaseFilePath(DatabaseFileName);
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }

            return EnsureCreatedAndUpToDate();
        }

        public static void VerifyRuntimeCompatibility()
        {
            var cs = DbConfig.ConnectionString;
            // Verificación práctica: si esta consulta con parámetros tipados falla,
            // la BD existente no es compatible con el esquema esperado.
            OleDbHelper.ExecuteScalar(
                cs,
                "SELECT COUNT(*) FROM Vehiculos WHERE ModeloId = ? AND Anio = ? AND Activo = ?",
                new object[] { 0, 0, true });
        }

        private static void EnsureTables(string cs)
        {
            foreach (var sql in AccessSchema.CreateTables)
            {
                var tableName = TryGetCreateTableName(sql);
                if (!string.IsNullOrWhiteSpace(tableName) && TableExists(cs, tableName))
                {
                    continue;
                }

                OleDbHelper.ExecuteNonQuery(cs, sql);
            }
        }

        private static void EnsureIndexes(string cs)
        {
            foreach (var sql in AccessSchema.CreateIndexes)
            {
                var indexName = TryGetCreateIndexName(sql);
                if (!string.IsNullOrWhiteSpace(indexName) && IndexExists(cs, indexName))
                {
                    continue;
                }

                OleDbHelper.ExecuteNonQuery(cs, sql);
            }
        }

        private static void EnsureSeedData(string cs)
        {
            // Seed idempotente básico: si ya hay roles, asumimos seed hecho.
            var rolesCount = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Roles"));
            if (rolesCount > 0)
            {
                return;
            }

            foreach (var sql in AccessSchema.SeedData)
            {
                OleDbHelper.ExecuteNonQuery(cs, sql);
            }
        }

        private static bool TableExists(string cs, string tableName)
        {
            using (var conn = new System.Data.OleDb.OleDbConnection(cs))
            {
                conn.Open();
                var schema = conn.GetSchema("Tables");
                foreach (System.Data.DataRow row in schema.Rows)
                {
                    var name = row["TABLE_NAME"]?.ToString();
                    var type = row["TABLE_TYPE"]?.ToString();
                    if (string.Equals(type, "TABLE", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(name, tableName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IndexExists(string cs, string indexName)
        {
            using (var conn = new System.Data.OleDb.OleDbConnection(cs))
            {
                conn.Open();
                var schema = conn.GetSchema("Indexes");
                foreach (System.Data.DataRow row in schema.Rows)
                {
                    var name = row["INDEX_NAME"]?.ToString();
                    if (string.Equals(name, indexName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static string TryGetCreateTableName(string sql)
        {
            // "CREATE TABLE X (" -> X
            var normalized = sql.Trim();
            if (!normalized.StartsWith("CREATE TABLE ", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var after = normalized.Substring("CREATE TABLE ".Length).TrimStart();
            var idx = after.IndexOf(' ');
            var idxParen = after.IndexOf('(');
            var cut = idxParen >= 0 ? idxParen : idx;
            if (cut < 0)
            {
                return after.Trim();
            }

            return after.Substring(0, cut).Trim();
        }

        private static string TryGetCreateIndexName(string sql)
        {
            // "CREATE [UNIQUE] INDEX Name ON" -> Name
            var normalized = sql.Trim();
            if (!normalized.StartsWith("CREATE ", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // .NET Framework 4.7.2 no tiene string.Replace con StringComparison.
            // Normalizamos el SQL si empieza con "CREATE UNIQUE INDEX".
            const string uniquePrefix = "CREATE UNIQUE INDEX";
            if (normalized.StartsWith(uniquePrefix, StringComparison.OrdinalIgnoreCase))
            {
                normalized = "CREATE INDEX" + normalized.Substring(uniquePrefix.Length);
            }
            if (!normalized.StartsWith("CREATE INDEX ", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var after = normalized.Substring("CREATE INDEX ".Length).TrimStart();
            var idxOn = after.IndexOf(" ON ", StringComparison.OrdinalIgnoreCase);
            if (idxOn < 0)
            {
                return null;
            }

            return after.Substring(0, idxOn).Trim();
        }
    }
}

