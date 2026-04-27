using System.Collections.Generic;

namespace pryAutosChalimond.Data.Sql
{
    internal static class AccessSchema
    {
        // Notas Access:
        // - AUTOINCREMENT para PK numérica.
        // - TEXT(n) para strings.
        // - LONG para enteros.
        // - YESNO para boolean.
        // - DATETIME para fechas.
        // - CURRENCY para importes.
        // - Se evitan palabras reservadas (User, Date, etc.).

        public static IReadOnlyList<string> CreateTables => new[]
        {
            // ======= MAESTRAS =======
            @"CREATE TABLE Marcas (
                MarcaId AUTOINCREMENT PRIMARY KEY,
                Nombre TEXT(80) NOT NULL,
                Activo YESNO NOT NULL
            )",

            @"CREATE TABLE Modelos (
                ModeloId AUTOINCREMENT PRIMARY KEY,
                MarcaId LONG NOT NULL,
                Nombre TEXT(80) NOT NULL,
                Activo YESNO NOT NULL
            )",

            @"CREATE TABLE TiposDocumento (
                TipoDocumentoId AUTOINCREMENT PRIMARY KEY,
                Codigo TEXT(40) NOT NULL,
                Descripcion TEXT(120) NOT NULL,
                AplicaAVehiculo YESNO NOT NULL,
                AplicaAPersona YESNO NOT NULL,
                RequeridoParaIniciarAlquiler YESNO NOT NULL,
                Activo YESNO NOT NULL
            )",

            @"CREATE TABLE ModalidadesAlquiler (
                ModalidadId AUTOINCREMENT PRIMARY KEY,
                Codigo TEXT(20) NOT NULL,
                Descripcion TEXT(80) NOT NULL,
                DiasEquivalentes LONG NOT NULL,
                Activo YESNO NOT NULL
            )",

            @"CREATE TABLE Roles (
                RolId AUTOINCREMENT PRIMARY KEY,
                Nombre TEXT(60) NOT NULL,
                Activo YESNO NOT NULL
            )",

            // ======= SEGURIDAD =======
            @"CREATE TABLE Usuarios (
                UsuarioId AUTOINCREMENT PRIMARY KEY,
                UsuarioNombre TEXT(60) NOT NULL,
                NombreCompleto TEXT(120) NOT NULL,
                PasswordHash TEXT(200) NOT NULL,
                Activo YESNO NOT NULL,
                CreadoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE UsuarioRoles (
                UsuarioRolId AUTOINCREMENT PRIMARY KEY,
                UsuarioId LONG NOT NULL,
                RolId LONG NOT NULL
            )",

            // ======= CORE =======
            @"CREATE TABLE Vehiculos (
                VehiculoId AUTOINCREMENT PRIMARY KEY,
                ModeloId LONG NOT NULL,
                Patente TEXT(20) NOT NULL,
                Anio LONG NOT NULL,
                Color TEXT(40) NULL,
                Kilometraje LONG NOT NULL,
                Estado TEXT(30) NOT NULL,
                Activo YESNO NOT NULL,
                CreadoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE Personas (
                PersonaId AUTOINCREMENT PRIMARY KEY,
                TipoPersona TEXT(20) NOT NULL,
                Nombres TEXT(80) NOT NULL,
                Apellidos TEXT(80) NOT NULL,
                DocumentoNumero TEXT(30) NOT NULL,
                Telefono TEXT(40) NULL,
                Email TEXT(120) NULL,
                Direccion TEXT(200) NULL,
                Activo YESNO NOT NULL,
                CreadoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE DocumentosVehiculo (
                DocumentoVehiculoId AUTOINCREMENT PRIMARY KEY,
                VehiculoId LONG NOT NULL,
                TipoDocumentoId LONG NOT NULL,
                Numero TEXT(60) NULL,
                EmitidoEn DATETIME NULL,
                VenceEn DATETIME NULL,
                Vigente YESNO NOT NULL,
                Observaciones TEXT(255) NULL
            )",

            @"CREATE TABLE DocumentosPersona (
                DocumentoPersonaId AUTOINCREMENT PRIMARY KEY,
                PersonaId LONG NOT NULL,
                TipoDocumentoId LONG NOT NULL,
                Numero TEXT(60) NULL,
                EmitidoEn DATETIME NULL,
                VenceEn DATETIME NULL,
                Vigente YESNO NOT NULL,
                Observaciones TEXT(255) NULL
            )",

            // ======= TRANSACCIONAL =======
            @"CREATE TABLE Alquileres (
                AlquilerId AUTOINCREMENT PRIMARY KEY,
                VehiculoId LONG NOT NULL,
                PersonaId LONG NOT NULL,
                ModalidadId LONG NOT NULL,
                FechaInicioPlan DATETIME NOT NULL,
                FechaFinPlan DATETIME NOT NULL,
                FechaInicioReal DATETIME NULL,
                FechaFinReal DATETIME NULL,
                Estado TEXT(30) NOT NULL,
                TotalEstimado CURRENCY NOT NULL,
                Observaciones TEXT(255) NULL,
                CreadoPorUsuarioId LONG NOT NULL,
                CreadoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE Contratos (
                ContratoId AUTOINCREMENT PRIMARY KEY,
                AlquilerId LONG NOT NULL,
                NumeroContrato TEXT(40) NOT NULL,
                Terminos TEXT(255) NULL,
                TotalContrato CURRENCY NOT NULL,
                DepositoGarantia CURRENCY NOT NULL,
                CreadoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE Pagos (
                PagoId AUTOINCREMENT PRIMARY KEY,
                AlquilerId LONG NOT NULL,
                FechaPago DATETIME NOT NULL,
                Importe CURRENCY NOT NULL,
                MedioPago TEXT(40) NOT NULL,
                Estado TEXT(20) NOT NULL,
                Referencia TEXT(80) NULL,
                Observaciones TEXT(255) NULL,
                RegistradoPorUsuarioId LONG NOT NULL,
                RegistradoEn DATETIME NOT NULL
            )",

            @"CREATE TABLE Inspecciones (
                InspeccionId AUTOINCREMENT PRIMARY KEY,
                AlquilerId LONG NOT NULL,
                Tipo TEXT(10) NOT NULL,
                FechaInspeccion DATETIME NOT NULL,
                Kilometraje LONG NOT NULL,
                CombustibleNivel LONG NOT NULL,
                Observaciones TEXT(255) NULL,
                RegistradoPorUsuarioId LONG NOT NULL
            )",

            @"CREATE TABLE Mantenimientos (
                MantenimientoId AUTOINCREMENT PRIMARY KEY,
                VehiculoId LONG NOT NULL,
                Tipo TEXT(30) NOT NULL,
                FechaInicio DATETIME NOT NULL,
                FechaFin DATETIME NULL,
                Descripcion TEXT(255) NOT NULL,
                Costo CURRENCY NOT NULL,
                Estado TEXT(20) NOT NULL
            )",

            @"CREATE TABLE MultasDanios (
                MultaDanioId AUTOINCREMENT PRIMARY KEY,
                AlquilerId LONG NULL,
                VehiculoId LONG NOT NULL,
                Tipo TEXT(20) NOT NULL,
                FechaEvento DATETIME NOT NULL,
                Descripcion TEXT(255) NOT NULL,
                Importe CURRENCY NOT NULL,
                Estado TEXT(20) NOT NULL
            )",

            // ======= HISTÓRICO / AUDITORÍA =======
            @"CREATE TABLE AuditLog (
                AuditLogId AUTOINCREMENT PRIMARY KEY,
                FechaHora DATETIME NOT NULL,
                UsuarioId LONG NULL,
                Accion TEXT(40) NOT NULL,
                Entidad TEXT(60) NOT NULL,
                EntidadId LONG NULL,
                DatosAntes TEXT(255) NULL,
                DatosDespues TEXT(255) NULL,
                Observaciones TEXT(255) NULL
            )"
        };

        public static IReadOnlyList<string> CreateIndexes => new[]
        {
            // Uniques básicos
            "CREATE UNIQUE INDEX UX_Marcas_Nombre ON Marcas (Nombre)",
            "CREATE UNIQUE INDEX UX_Modelos_Marca_Nombre ON Modelos (MarcaId, Nombre)",
            "CREATE UNIQUE INDEX UX_TiposDocumento_Codigo ON TiposDocumento (Codigo)",
            "CREATE UNIQUE INDEX UX_Modalidades_Codigo ON ModalidadesAlquiler (Codigo)",
            "CREATE UNIQUE INDEX UX_Roles_Nombre ON Roles (Nombre)",
            "CREATE UNIQUE INDEX UX_Usuarios_UsuarioNombre ON Usuarios (UsuarioNombre)",
            "CREATE UNIQUE INDEX UX_Vehiculos_Patente ON Vehiculos (Patente)",

            // FKs (índices para performance)
            "CREATE INDEX IX_Modelos_MarcaId ON Modelos (MarcaId)",
            "CREATE INDEX IX_Vehiculos_ModeloId ON Vehiculos (ModeloId)",
            "CREATE INDEX IX_DocVehiculo_VehiculoId ON DocumentosVehiculo (VehiculoId)",
            "CREATE INDEX IX_DocPersona_PersonaId ON DocumentosPersona (PersonaId)",
            "CREATE INDEX IX_Alquileres_VehiculoId ON Alquileres (VehiculoId)",
            "CREATE INDEX IX_Alquileres_PersonaId ON Alquileres (PersonaId)",
            "CREATE INDEX IX_Pagos_AlquilerId ON Pagos (AlquilerId)",
            "CREATE INDEX IX_Inspecciones_AlquilerId ON Inspecciones (AlquilerId)",
            "CREATE INDEX IX_Mantenimientos_VehiculoId ON Mantenimientos (VehiculoId)",
            "CREATE INDEX IX_MultasDanios_AlquilerId ON MultasDanios (AlquilerId)",
            "CREATE INDEX IX_AuditLog_Entidad ON AuditLog (Entidad, EntidadId)"
        };

        public static IReadOnlyList<string> SeedData => new[]
        {
            // Roles base
            "INSERT INTO Roles (Nombre, Activo) VALUES ('ADMIN', True)",
            "INSERT INTO Roles (Nombre, Activo) VALUES ('OPERADOR', True)",

            // Modalidades base
            "INSERT INTO ModalidadesAlquiler (Codigo, Descripcion, DiasEquivalentes, Activo) VALUES ('DIA', 'Por día', 1, True)",
            "INSERT INTO ModalidadesAlquiler (Codigo, Descripcion, DiasEquivalentes, Activo) VALUES ('SEMANA', 'Por semana', 7, True)",
            "INSERT INTO ModalidadesAlquiler (Codigo, Descripcion, DiasEquivalentes, Activo) VALUES ('MES', 'Por mes', 30, True)",

            // Tipos de documento mínimos (puedes ampliar)
            "INSERT INTO TiposDocumento (Codigo, Descripcion, AplicaAVehiculo, AplicaAPersona, RequeridoParaIniciarAlquiler, Activo) VALUES ('SEGURO', 'Seguro vigente del vehículo', True, False, True, True)",
            "INSERT INTO TiposDocumento (Codigo, Descripcion, AplicaAVehiculo, AplicaAPersona, RequeridoParaIniciarAlquiler, Activo) VALUES ('VTV', 'Verificación técnica vehicular', True, False, True, True)",
            "INSERT INTO TiposDocumento (Codigo, Descripcion, AplicaAVehiculo, AplicaAPersona, RequeridoParaIniciarAlquiler, Activo) VALUES ('DNI', 'Documento de identidad', False, True, True, True)",
            "INSERT INTO TiposDocumento (Codigo, Descripcion, AplicaAVehiculo, AplicaAPersona, RequeridoParaIniciarAlquiler, Activo) VALUES ('LICENCIA', 'Licencia de conducir', False, True, True, True)"
        };
    }
}

