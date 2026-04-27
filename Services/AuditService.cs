using System;
using pryAutosChalimond.Data;

namespace pryAutosChalimond.Services
{
    internal sealed class AuditService
    {
        private readonly string _cs;

        public AuditService(string connectionString)
        {
            _cs = connectionString;
        }

        public void Log(long? usuarioId, string accion, string entidad, long? entidadId, string datosAntes, string datosDespues, string observaciones)
        {
            OleDbHelper.ExecuteNonQuery(
                _cs,
                @"INSERT INTO AuditLog (FechaHora, UsuarioId, Accion, Entidad, EntidadId, DatosAntes, DatosDespues, Observaciones)
                  VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                new object[]
                {
                    DateTime.Now,
                    (object)usuarioId ?? DBNull.Value,
                    accion,
                    entidad,
                    (object)entidadId ?? DBNull.Value,
                    datosAntes,
                    datosDespues,
                    observaciones
                });
        }
    }
}

