using System;
using System.IO;

namespace pryAutosChalimond.Data
{
    internal static class DbPaths
    {
        public static string ResolveDataDirectory()
        {
            // |DataDirectory| en WinForms suele ser bin\Debug/Release.
            var baseDir = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
            if (!string.IsNullOrWhiteSpace(baseDir))
            {
                return baseDir;
            }

            var appBase = AppDomain.CurrentDomain.BaseDirectory;
            AppDomain.CurrentDomain.SetData("DataDirectory", appBase);
            return appBase;
        }

        public static string GetDatabaseFilePath(string fileName)
        {
            var dir = ResolveDataDirectory();
            return Path.Combine(dir, fileName);
        }
    }
}

