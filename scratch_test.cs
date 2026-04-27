using System;
using System.Data.OleDb;
using System.Configuration;
using System.IO;

class Program
{
    static void Main()
    {
        string baseDir = @"d:\docs\IES\LabProgra2\pryAutosChalimond\bin\Debug";
        string dbPath = Path.Combine(baseDir, "AutosChalimond_v2.mdb");
        string cs = $@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dbPath};Persist Security Info=False;";

        try
        {
            using (var conn = new OleDbConnection(cs))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "INSERT INTO Personas (TipoPersona, Nombres, Apellidos, DocumentoNumero, Activo, CreadoEn) VALUES (?, ?, ?, ?, ?, ?)";
                
                cmd.Parameters.AddWithValue("?", "CHOFER");
                cmd.Parameters.AddWithValue("?", "asasdasd");
                cmd.Parameters.AddWithValue("?", "asdasd");
                cmd.Parameters.AddWithValue("?", "1234123123");
                cmd.Parameters.AddWithValue("?", true);
                cmd.Parameters.AddWithValue("?", DateTime.Now);
                
                cmd.ExecuteNonQuery();
                Console.WriteLine("Success with 'true' and DateTime.Now");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error with 'true': " + ex.Message);
        }

        try
        {
            using (var conn = new OleDbConnection(cs))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "INSERT INTO Personas (TipoPersona, Nombres, Apellidos, DocumentoNumero, Activo, CreadoEn) VALUES (?, ?, ?, ?, ?, ?)";
                
                cmd.Parameters.AddWithValue("?", "CHOFER");
                cmd.Parameters.AddWithValue("?", "asasdasd");
                cmd.Parameters.AddWithValue("?", "asdasd");
                cmd.Parameters.AddWithValue("?", "1234123123");
                cmd.Parameters.AddWithValue("?", -1);
                cmd.Parameters.AddWithValue("?", DateTime.Now);
                
                cmd.ExecuteNonQuery();
                Console.WriteLine("Success with '-1' and DateTime.Now");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error with '-1': " + ex.Message);
        }
    }
}
