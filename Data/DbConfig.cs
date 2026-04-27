using System.Configuration;

namespace pryAutosChalimond.Data
{
    internal static class DbConfig
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["AutosDb"]?.ConnectionString;
    }
}

