using System;
using System.IO;
using System.Runtime.InteropServices;

namespace pryAutosChalimond.Data
{
    internal static class AccessDatabaseCreator
    {
        public static void EnsureDatabaseFileExists(string mdbPath)
        {
            var dir = Path.GetDirectoryName(mdbPath);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (File.Exists(mdbPath))
            {
                return;
            }

            // Intentamos crear un MDB (Jet) por COM ADOX.
            // Esto evita depender de ACE/ACCDB y suele funcionar en PCs escolares.
            var catalogType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catalogType == null)
            {
                throw new InvalidOperationException(
                    "No se pudo crear la base automáticamente (ADOX no disponible).\n\n" +
                    "Solución rápida:\n" +
                    "- Instala 'Microsoft Access Database Engine' o Office/Access.\n" +
                    "- O crea manualmente una base Access 'AutosChalimond.mdb' en bin\\Debug.\n");
            }

            dynamic catalog = null;
            try
            {
                catalog = Activator.CreateInstance(catalogType);
                var conn = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbPath};Jet OLEDB:Engine Type=5;";
                catalog.Create(conn);
            }
            catch (COMException ex)
            {
                throw new InvalidOperationException(
                    "No se pudo crear el archivo MDB automáticamente.\n\n" +
                    "Alternativas:\n" +
                    "- Crear manualmente 'AutosChalimond.mdb' con Access.\n" +
                    "- Instalar 'Microsoft Access Database Engine' (ACE).\n\n" +
                    "Detalle técnico: " + ex.Message,
                    ex);
            }
            finally
            {
                try
                {
                    if (catalog != null)
                    {
                        Marshal.FinalReleaseComObject(catalog);
                    }
                }
                catch
                {
                    // Ignorar limpieza COM.
                }
            }
        }
    }
}

