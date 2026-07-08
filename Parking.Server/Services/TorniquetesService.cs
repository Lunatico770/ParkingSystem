using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;
using System.Collections.Concurrent;

namespace Parking.Server.Services;

public sealed class TorniquetesService
{
    private readonly DbConnectionFactory db;
    private readonly ConcurrentDictionary<int, QrAssignmentSession> asignaciones = new();

    public TorniquetesService(DbConnectionFactory db)
    {
        this.db = db;
    }

    private sealed class QrAssignmentSession
    {
        public int EmpresaId { get; init; }
        public string Usuario { get; init; } = "";
        public DateTime Inicio { get; init; }
    }

    public List<EmpresaQrDto> ListarQrEmpresas()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT E.Id, E.Nombre, IFNULL(Q.CodigoQr, ''), IFNULL(Q.Activo, 0), Q.FechaCreacion
            FROM Empresas E
            LEFT JOIN EmpresaQrTickets Q ON Q.EmpresaId = E.Id
            WHERE E.Activo = 1
            ORDER BY E.Nombre;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<EmpresaQrDto>();

        while (r.Read())
        {
            lista.Add(new EmpresaQrDto
            {
                EmpresaId = r.GetInt32(0),
                Empresa = r.GetString(1),
                CodigoQr = r.GetString(2),
                Activo = r.GetInt32(3) == 1,
                FechaCreacion = r.IsDBNull(4) ? null : DateTime.Parse(r.GetString(4))
            });
        }

        return lista;
    }

    public (bool ok, string mensaje) IniciarAsignacionQr(int empresaId, int torniquete, string usuario)
    {
        if (torniquete is < 1 or > 2)
            return (false, "Torniquete inválido.");

        using var con = db.CreateConnection();
        con.Open();

        var empresaCmd = con.CreateCommand();
        empresaCmd.CommandText = "SELECT Nombre FROM Empresas WHERE Id = $id AND Activo = 1;";
        empresaCmd.Parameters.AddWithValue("$id", empresaId);

        if (empresaCmd.ExecuteScalar() == null)
            return (false, "Empresa no existe o está inactiva.");

        asignaciones[torniquete] = new QrAssignmentSession
        {
            EmpresaId = empresaId,
            Usuario = usuario,
            Inicio = DateTime.Now
        };

        return (true, $"Modo asignación activo. Pase el QR por el lector del torniquete {torniquete} dentro de 30 segundos.");
    }

    public (bool ok, string mensaje, string codigoQr) AsignarQrEmpresa(int empresaId, string codigoWiegand, string usuario)
    {
        codigoWiegand = (codigoWiegand ?? "").Trim();

        if (string.IsNullOrWhiteSpace(codigoWiegand))
            return (false, "Código Wiegand requerido.", "");

        using var con = db.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var empresaCmd = con.CreateCommand();
        empresaCmd.Transaction = tx;
        empresaCmd.CommandText = "SELECT Nombre FROM Empresas WHERE Id = $id AND Activo = 1;";
        empresaCmd.Parameters.AddWithValue("$id", empresaId);

        var empresaObj = empresaCmd.ExecuteScalar();
        if (empresaObj == null)
            return (false, "Empresa no existe o está inactiva.", "");

        string empresa = empresaObj.ToString() ?? "";
        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var cmd = con.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO EmpresaQrTickets (EmpresaId, CodigoQr, Activo, FechaCreacion)
            VALUES ($empresaId, $codigo, 1, $fecha)
            ON CONFLICT(EmpresaId)
            DO UPDATE SET CodigoQr = excluded.CodigoQr,
                          Activo = 1,
                          FechaCreacion = excluded.FechaCreacion;
        ";
        cmd.Parameters.AddWithValue("$empresaId", empresaId);
        cmd.Parameters.AddWithValue("$codigo", codigoWiegand);
        cmd.Parameters.AddWithValue("$fecha", ahora);
        cmd.ExecuteNonQuery();

        Auditar(con, tx, ahora, usuario, "ASIGNAR_QR_EMPRESA", null, empresa, $"EmpresaId: {empresaId}. CodigoWiegand: {codigoWiegand}");

        tx.Commit();

        return (true, "QR asignado correctamente.", codigoWiegand);
    }

    public (bool ok, string accion, string mensaje, string empresa) ProcesarLecturaWiegand(string codigoWiegand, int torniquete)
    {
        LimpiarAsignacionesExpiradas();

        if (asignaciones.TryRemove(torniquete, out var session))
        {
            var asignacion = AsignarQrEmpresa(session.EmpresaId, codigoWiegand, session.Usuario);
            return asignacion.ok
                ? (true, "asignar", asignacion.mensaje, "")
                : (false, "denegar", asignacion.mensaje, "");
        }

        var ingreso = RegistrarIngresoQr(codigoWiegand, torniquete);
        return ingreso.ok
            ? (true, "abrir", ingreso.mensaje, ingreso.empresa)
            : (false, "denegar", ingreso.mensaje, "");
    }

    public (bool ok, string mensaje, string empresa) RegistrarIngresoQr(string codigoQr, int torniquete)
    {
        codigoQr = (codigoQr ?? "").Trim();

        if (string.IsNullOrWhiteSpace(codigoQr))
            return (false, "Código QR requerido.", "");

        if (torniquete is < 1 or > 2)
            return (false, "Torniquete inválido.", "");

        using var con = db.CreateConnection();
        con.Open();

        var buscar = con.CreateCommand();
        buscar.CommandText = @"
            SELECT Q.EmpresaId, E.Nombre
            FROM EmpresaQrTickets Q
            JOIN Empresas E ON E.Id = Q.EmpresaId
            WHERE Q.CodigoQr = $codigo
              AND Q.Activo = 1
              AND E.Activo = 1;
        ";
        buscar.Parameters.AddWithValue("$codigo", codigoQr);

        using var r = buscar.ExecuteReader();
        if (!r.Read())
            return (false, "QR no registrado o inactivo.", "");

        int empresaId = r.GetInt32(0);
        string empresa = r.GetString(1);
        r.Close();

        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var insertar = con.CreateCommand();
        insertar.CommandText = @"
            INSERT INTO TorniqueteIngresos (EmpresaId, CodigoQr, Torniquete, FechaIngreso)
            VALUES ($empresaId, $codigo, $torniquete, $fecha);
        ";
        insertar.Parameters.AddWithValue("$empresaId", empresaId);
        insertar.Parameters.AddWithValue("$codigo", codigoQr);
        insertar.Parameters.AddWithValue("$torniquete", torniquete);
        insertar.Parameters.AddWithValue("$fecha", ahora);
        insertar.ExecuteNonQuery();

        return (true, $"Ingreso registrado para {empresa}.", empresa);
    }

    public List<TorniqueteConteoDto> ObtenerConteos(string desde, string hasta)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                date(T.FechaIngreso) AS Fecha,
                E.Nombre,
                SUM(CASE WHEN T.Torniquete = 1 THEN 1 ELSE 0 END) AS T1,
                SUM(CASE WHEN T.Torniquete = 2 THEN 1 ELSE 0 END) AS T2,
                COUNT(T.Id) AS Total
            FROM TorniqueteIngresos T
            JOIN Empresas E ON E.Id = T.EmpresaId
            WHERE date(T.FechaIngreso) BETWEEN date($desde) AND date($hasta)
            GROUP BY date(T.FechaIngreso), E.Id, E.Nombre
            ORDER BY date(T.FechaIngreso) DESC, E.Nombre;
        ";
        cmd.Parameters.AddWithValue("$desde", desde);
        cmd.Parameters.AddWithValue("$hasta", hasta);

        using var r = cmd.ExecuteReader();
        var lista = new List<TorniqueteConteoDto>();

        while (r.Read())
        {
            lista.Add(new TorniqueteConteoDto
            {
                Fecha = r.GetString(0),
                Empresa = r.GetString(1),
                Torniquete1 = r.GetInt32(2),
                Torniquete2 = r.GetInt32(3),
                Total = r.GetInt32(4)
            });
        }

        return lista;
    }

    private void LimpiarAsignacionesExpiradas()
    {
        var limite = DateTime.Now.AddSeconds(-30);
        foreach (var kvp in asignaciones)
        {
            if (kvp.Value.Inicio < limite)
                asignaciones.TryRemove(kvp.Key, out _);
        }
    }

    private static void Auditar(
        SqliteConnection con,
        SqliteTransaction tx,
        string fecha,
        string usuario,
        string accion,
        string? placa,
        string motivo,
        string observacion)
    {
        var auditar = con.CreateCommand();
        auditar.Transaction = tx;
        auditar.CommandText = @"
            INSERT INTO AuditoriaEventos
                (Fecha, Usuario, Accion, Placa, Motivo, Observacion)
            VALUES
                ($fecha, $usuario, $accion, $placa, $motivo, $observacion);
        ";
        auditar.Parameters.AddWithValue("$fecha", fecha);
        auditar.Parameters.AddWithValue("$usuario", string.IsNullOrWhiteSpace(usuario) ? "SISTEMA" : usuario);
        auditar.Parameters.AddWithValue("$accion", accion);
        auditar.Parameters.AddWithValue("$placa", string.IsNullOrWhiteSpace(placa) ? DBNull.Value : placa);
        auditar.Parameters.AddWithValue("$motivo", motivo);
        auditar.Parameters.AddWithValue("$observacion", observacion);
        auditar.ExecuteNonQuery();
    }
}
