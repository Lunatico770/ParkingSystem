using Microsoft.Data.Sqlite;

using Parking.Server.Services;

namespace Parking.Server.Data;

public static class DatabaseInitializer
{
    public static void Initialize(string dbPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        using var connection = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
        connection.Open();
        ConfigureSqlite(connection);

        var command = connection.CreateCommand();
        command.CommandText = @"

        -- ============================
        -- EMPRESAS
        -- ============================
        CREATE TABLE IF NOT EXISTS Empresas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT NOT NULL UNIQUE,
            Activo INTEGER NOT NULL DEFAULT 1
        );

        -- ============================
        -- VEHICULOS
        -- ============================
        CREATE TABLE IF NOT EXISTS Vehiculos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            EmpresaId INTEGER NOT NULL,
            Placa TEXT NOT NULL UNIQUE,
            Estado INTEGER NOT NULL DEFAULT 0,
            Activo INTEGER NOT NULL DEFAULT 1,
            EsVip INTEGER NOT NULL DEFAULT 0,
            FOREIGN KEY (EmpresaId) REFERENCES Empresas(Id)
        );

       


        -- ============================
        -- CONDUCTORES
        -- ============================
        CREATE TABLE IF NOT EXISTS Conductores (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Documento TEXT NOT NULL UNIQUE,
            Nombre TEXT NOT NULL,
            Relevante INTEGER NOT NULL DEFAULT 0
        );

        -- ============================
        -- EMPRESA DEL SISTEMA
        -- ============================
        CREATE TABLE IF NOT EXISTS EmpresaSistema (
            Id INTEGER PRIMARY KEY CHECK (Id = 1),
            Nombre TEXT NOT NULL,
            Nit TEXT NOT NULL,
            Direccion TEXT,
            Telefono TEXT,
            MensajeTicket TEXT
        );

        -- ============================
        -- RELACION VEHICULO-CONDUCTORES
        -- ============================
        CREATE TABLE IF NOT EXISTS VehiculoConductores (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehiculoId INTEGER NOT NULL,
            ConductorId INTEGER NOT NULL,
            Activo INTEGER NOT NULL DEFAULT 1,
            UNIQUE (VehiculoId, ConductorId),
            FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id),
            FOREIGN KEY (ConductorId) REFERENCES Conductores(Id)
        );

        -- ============================
        -- INGRESOS
        -- ============================
        CREATE TABLE IF NOT EXISTS Ingresos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehiculoId INTEGER NOT NULL,

            HoraIngreso TEXT NOT NULL,
            HoraConfirmacion TEXT,
            HoraPago TEXT,
            HoraSalida TEXT,

            Cerrado INTEGER NOT NULL DEFAULT 0,
            Origen TEXT NOT NULL DEFAULT 'LECTOR',
            Observacion TEXT,
            UsuarioRegistro TEXT,

            FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id)
        );

        -- ============================
        -- AUDITORIA DE EVENTOS
        -- ============================
        CREATE TABLE IF NOT EXISTS AuditoriaEventos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Fecha TEXT NOT NULL,
            Usuario TEXT NOT NULL,
            Accion TEXT NOT NULL,
            Placa TEXT,
            Motivo TEXT,
            Observacion TEXT
        );


        -- ============================
        -- PAGOS
        -- ============================
        CREATE TABLE IF NOT EXISTS Pagos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehiculoId INTEGER NOT NULL,
            HoraPago TEXT NOT NULL,
            Tiempo1Min INTEGER NOT NULL,
            Tiempo2Min INTEGER NOT NULL,
            AlcoholApto INTEGER NOT NULL,
            AlcoholCodigo TEXT,
            AlcoholOrigen TEXT NOT NULL DEFAULT 'MANUAL',
            AlcoholFechaRegistro TEXT,
            Valor INTEGER NOT NULL,
            Operario TEXT NOT NULL,
            TurnoId INTEGER,
            FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id)
        );

        -- ============================
        -- MULTAS
        -- ============================
        CREATE TABLE IF NOT EXISTS Multas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehiculoId INTEGER NOT NULL,
            Zona INTEGER NOT NULL DEFAULT 1,
            MinutosExcedidos INTEGER NOT NULL,
            Valor INTEGER NOT NULL,
            HoraRegistro TEXT NOT NULL,
            FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id)
        );

        -- ============================
        -- TAGS RFID
        -- ============================
        CREATE TABLE IF NOT EXISTS Tags (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehiculoId INTEGER NOT NULL,
            CodigoWiegand TEXT NOT NULL UNIQUE,
            Tipo TEXT NOT NULL,
            Activo INTEGER NOT NULL DEFAULT 1,
            FechaAsignacion TEXT NOT NULL,
            FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id)
        );

        -- ============================
        -- USUARIOS
        -- ============================
        CREATE TABLE IF NOT EXISTS Usuarios (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Usuario TEXT NOT NULL UNIQUE,
            Password TEXT NOT NULL,
            Rol TEXT NOT NULL,
            Activo INTEGER NOT NULL DEFAULT 1
        );

        -- ============================
        -- CONFIGURACION GENERAL
        -- ============================
        CREATE TABLE IF NOT EXISTS SistemaConfig (
            Id INTEGER PRIMARY KEY CHECK (Id = 1),

            -- Tarifas
            ModoTarifa INTEGER NOT NULL DEFAULT 0,
            ValorFijo INTEGER NOT NULL DEFAULT 2000,
            ValorMinutoT1 INTEGER NOT NULL DEFAULT 100,
            ValorMinutoT2 INTEGER NOT NULL DEFAULT 100,

            -- Controladora
            ControllerIP TEXT NOT NULL DEFAULT '192.168.1.25',
            ControllerPort INTEGER NOT NULL DEFAULT 60000,
            ControllerSN INTEGER NOT NULL DEFAULT 423141843,
            TorniqueteControllerIP TEXT NOT NULL DEFAULT '192.168.1.26',
            TorniqueteControllerPort INTEGER NOT NULL DEFAULT 60000,
            TorniqueteControllerSN INTEGER NOT NULL DEFAULT 423141844,


            -- Reglas generales
            MinutosGracia INTEGER NOT NULL DEFAULT 5,
            MinutosSalida INTEGER NOT NULL DEFAULT 10,

            -- Multas global
            MultasActivas INTEGER NOT NULL DEFAULT 0,

            -- Zona 1
            MultaZona1_Habilitada INTEGER NOT NULL DEFAULT 0,
            MultaZona1_TiempoMax INTEGER NOT NULL DEFAULT 10,
            MultaZona1_Valor INTEGER NOT NULL DEFAULT 5000,

            -- Zona 2
            MultaZona2_Habilitada INTEGER NOT NULL DEFAULT 0,
            MultaZona2_TiempoMax INTEGER NOT NULL DEFAULT 30,
            MultaZona2_Valor INTEGER NOT NULL DEFAULT 10000,

            -- Zona 3
            MultaZona3_Habilitada INTEGER NOT NULL DEFAULT 0,
            MultaZona3_TiempoMax INTEGER NOT NULL DEFAULT 10,
            MultaZona3_Valor INTEGER NOT NULL DEFAULT 5000
        );

        -- ============================
        -- TURNOS OPERARIO
        -- ============================
        CREATE TABLE IF NOT EXISTS TurnosOperario (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Operario TEXT NOT NULL,
            FechaInicio TEXT NOT NULL,
            FechaCierre TEXT,
            Total INTEGER NOT NULL DEFAULT 0,
            Activo INTEGER NOT NULL DEFAULT 1
        );

        -- ============================
        -- CIERRES DE CAJA
        -- ============================
        CREATE TABLE IF NOT EXISTS CierresCaja (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Operario TEXT NOT NULL,
            FechaInicio TEXT NOT NULL,
            FechaCierre TEXT NOT NULL,
            Total INTEGER NOT NULL
        );

        -- ============================
        -- QR EMPRESAS / TORNIQUETES
        -- ============================
        CREATE TABLE IF NOT EXISTS EmpresaQrTickets (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            EmpresaId INTEGER NOT NULL UNIQUE,
            CodigoQr TEXT NOT NULL UNIQUE,
            Activo INTEGER NOT NULL DEFAULT 1,
            FechaCreacion TEXT NOT NULL,
            FOREIGN KEY (EmpresaId) REFERENCES Empresas(Id)
        );

        CREATE TABLE IF NOT EXISTS TorniqueteIngresos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            EmpresaId INTEGER NOT NULL,
            CodigoQr TEXT NOT NULL,
            Torniquete INTEGER NOT NULL,
            FechaIngreso TEXT NOT NULL,
            FOREIGN KEY (EmpresaId) REFERENCES Empresas(Id)
        );

        ";

        command.ExecuteNonQuery();

        EnsureSchemaUpdates(connection);
        SeedDefaults(connection);
    }

    // ============================
    // DATOS POR DEFECTO
    // ============================
    private static void SeedDefaults(SqliteConnection con)
    {
        Execute(con, @"
            INSERT OR IGNORE INTO EmpresaSistema
            (Id, Nombre, Nit, Direccion, Telefono, MensajeTicket)
            VALUES (1, 'PARQUEADERO', 'N/A', 'N/A', 'N/A', 'Gracias por su visita');
        ");

        Execute(con, @"
            INSERT OR IGNORE INTO SistemaConfig
            (Id, ModoTarifa, ValorFijo, ValorMinutoT1, ValorMinutoT2,
             ControllerIP, ControllerPort, ControllerSN,
             TorniqueteControllerIP, TorniqueteControllerPort, TorniqueteControllerSN,
             MinutosGracia, MinutosSalida, MultasActivas,
             MultaZona1_Habilitada, MultaZona1_TiempoMax, MultaZona1_Valor,
             MultaZona2_Habilitada, MultaZona2_TiempoMax, MultaZona2_Valor,
             MultaZona3_Habilitada, MultaZona3_TiempoMax, MultaZona3_Valor)
            VALUES
            (1, 0, 2000, 100, 100,
             '192.168.1.25', 60000, 423141843,
             '192.168.1.26', 60000, 423141844,
             5, 10, 0,
             0, 10, 5000,
             0, 30, 10000,
             0, 10, 5000);

        ");

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT OR IGNORE INTO Usuarios (Usuario, Password, Rol, Activo)
            VALUES ('admin', $password, 'ADMIN', 1);
        ";
        cmd.Parameters.AddWithValue("$password", PasswordService.Hash("admin123"));
        cmd.ExecuteNonQuery();
    }
    private static void EnsureSchemaUpdates(SqliteConnection con)
    {
        AddColumnIfMissing(con, "Conductores", "Relevante", "INTEGER NOT NULL DEFAULT 0");
        AddColumnIfMissing(con, "Ingresos", "Origen", "TEXT NOT NULL DEFAULT 'LECTOR'");
        AddColumnIfMissing(con, "Ingresos", "Observacion", "TEXT");
        AddColumnIfMissing(con, "Ingresos", "UsuarioRegistro", "TEXT");
        AddColumnIfMissing(con, "SistemaConfig", "TorniqueteControllerIP", "TEXT NOT NULL DEFAULT '192.168.1.26'");
        AddColumnIfMissing(con, "SistemaConfig", "TorniqueteControllerPort", "INTEGER NOT NULL DEFAULT 60000");
        AddColumnIfMissing(con, "SistemaConfig", "TorniqueteControllerSN", "INTEGER NOT NULL DEFAULT 423141844");
        AddColumnIfMissing(con, "Pagos", "AlcoholCodigo", "TEXT");
        AddColumnIfMissing(con, "Pagos", "AlcoholOrigen", "TEXT NOT NULL DEFAULT 'MANUAL'");
        AddColumnIfMissing(con, "Pagos", "AlcoholFechaRegistro", "TEXT");
    }

    private static void ConfigureSqlite(SqliteConnection con)
    {
        Execute(con, "PRAGMA journal_mode=WAL;");
        Execute(con, "PRAGMA synchronous=NORMAL;");
        Execute(con, "PRAGMA foreign_keys=ON;");
        Execute(con, "PRAGMA busy_timeout=30000;");
    }

    private static void AddColumnIfMissing(SqliteConnection con, string table, string column, string definition)
    {
        using var check = con.CreateCommand();
        check.CommandText = $"PRAGMA table_info({table});";

        using var reader = check.ExecuteReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(1), column, StringComparison.OrdinalIgnoreCase))
                return;
        }

        using var alter = con.CreateCommand();
        alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition};";
        alter.ExecuteNonQuery();
    }
    private static void Execute(SqliteConnection con, string sql)
    {
        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
}
