using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;
using System.Text;

namespace Parking.Server.Services;

public sealed class CajaService
{
    private readonly DbConnectionFactory db;

    public CajaService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public string ObtenerResumenDia()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                P.HoraPago,
                V.Placa,
                CASE WHEN IFNULL(V.EsVip,0)=1 THEN 'VIP' ELSE 'Normal' END AS Tipo,
                P.Valor
            FROM Pagos P
            JOIN Vehiculos V ON V.Id = P.VehiculoId
            WHERE date(P.HoraPago) = date('now','localtime')
            ORDER BY P.HoraPago;
        ";

        using var r = cmd.ExecuteReader();
        var sb = new StringBuilder();

        while (r.Read())
        {
            sb.AppendLine($"{r.GetString(0)}|{r.GetString(1)}|{r.GetString(2)}|{r.GetInt32(3)}");
        }

        return sb.ToString();
    }

    public int ObtenerTotalDia()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT IFNULL(SUM(Valor),0)
            FROM Pagos
            WHERE date(HoraPago) = date('now','localtime');
        ";

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void RegistrarCierreDia(string operario)
    {
        using var con = db.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var totalCmd = con.CreateCommand();
        totalCmd.Transaction = tx;
        totalCmd.CommandText = @"
            SELECT IFNULL(SUM(Valor),0)
            FROM Pagos
            WHERE date(HoraPago) = date('now','localtime');
        ";
        int total = Convert.ToInt32(totalCmd.ExecuteScalar());
        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var ins = con.CreateCommand();
        ins.Transaction = tx;
        ins.CommandText = @"
            INSERT INTO CierresCaja (Operario, FechaInicio, FechaCierre, Total)
            VALUES ($op, date('now','localtime'), $cierre, $total);
        ";

        ins.Parameters.AddWithValue("$op", operario);
        ins.Parameters.AddWithValue("$cierre", ahora);
        ins.Parameters.AddWithValue("$total", total);
        ins.ExecuteNonQuery();

        Auditar(con, tx, ahora, operario, "CIERRE_CAJA_DIA", null, "Cierre administrativo diario", $"Total: {total}");

        tx.Commit();
    }

    public (bool ok, string mensaje, int turnoId, bool reutilizado) IniciarTurno(string operario)
    {
        using var con = db.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var activo = con.CreateCommand();
        activo.Transaction = tx;
        activo.CommandText = @"
            SELECT Id
            FROM TurnosOperario
            WHERE Operario = $op AND Activo = 1
            ORDER BY Id DESC
            LIMIT 1;
        ";
        activo.Parameters.AddWithValue("$op", operario);

        var turnoActivo = activo.ExecuteScalar();
        if (turnoActivo != null)
        {
            int turnoIdActivo = Convert.ToInt32(turnoActivo);
            tx.Commit();
            return (true, $"Turno activo reutilizado. Id: {turnoIdActivo}", turnoIdActivo, true);
        }

        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var crear = con.CreateCommand();
        crear.Transaction = tx;
        crear.CommandText = @"
            INSERT INTO TurnosOperario (Operario, FechaInicio, Activo)
            VALUES ($op, $inicio, 1);
            SELECT last_insert_rowid();
        ";
        crear.Parameters.AddWithValue("$op", operario);
        crear.Parameters.AddWithValue("$inicio", ahora);

        int turnoId = Convert.ToInt32(crear.ExecuteScalar());

        Auditar(con, tx, ahora, operario, "INICIAR_TURNO", null, "Inicio de turno", $"TurnoId: {turnoId}");

        tx.Commit();

        return (true, $"Turno iniciado. Id: {turnoId}", turnoId, false);
    }

    public (bool ok, string mensaje, int total, int turnoId) CerrarTurno(string operario)
    {
        using var con = db.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var buscar = con.CreateCommand();
        buscar.Transaction = tx;
        buscar.CommandText = @"
            SELECT Id
            FROM TurnosOperario
            WHERE Operario = $op AND Activo = 1
            ORDER BY Id DESC
            LIMIT 1;
        ";
        buscar.Parameters.AddWithValue("$op", operario);

        var turnoIdObj = buscar.ExecuteScalar();
        if (turnoIdObj == null)
            return (false, "No hay turno activo.", 0, 0);

        int turnoId = Convert.ToInt32(turnoIdObj);

        var totalCmd = con.CreateCommand();
        totalCmd.Transaction = tx;
        totalCmd.CommandText = @"
            SELECT IFNULL(SUM(Valor), 0)
            FROM Pagos
            WHERE TurnoId = $tid;
        ";
        totalCmd.Parameters.AddWithValue("$tid", turnoId);

        int total = Convert.ToInt32(totalCmd.ExecuteScalar());
        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var cerrar = con.CreateCommand();
        cerrar.Transaction = tx;
        cerrar.CommandText = @"
            UPDATE TurnosOperario
            SET FechaCierre = $fc,
                Total = $total,
                Activo = 0
            WHERE Id = $id;
        ";
        cerrar.Parameters.AddWithValue("$fc", ahora);
        cerrar.Parameters.AddWithValue("$total", total);
        cerrar.Parameters.AddWithValue("$id", turnoId);
        cerrar.ExecuteNonQuery();

        Auditar(con, tx, ahora, operario, "CERRAR_TURNO", null, "Cierre de turno", $"TurnoId: {turnoId}. Total: {total}");

        tx.Commit();

        return (true, $"Turno cerrado correctamente. Total: ${total:N0}", total, turnoId);
    }

    public string ObtenerResumenOperario(string operario)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT P.HoraPago, V.Placa, E.Nombre, P.Valor
            FROM Pagos P
            JOIN Vehiculos V ON V.Id = P.VehiculoId
            JOIN Empresas E ON E.Id = V.EmpresaId
            JOIN TurnosOperario T ON T.Id = P.TurnoId
            WHERE T.Operario = $op
              AND T.Activo = 1
            ORDER BY P.HoraPago DESC;
        ";

        cmd.Parameters.AddWithValue("$op", operario);

        using var r = cmd.ExecuteReader();
        var sb = new StringBuilder();

        while (r.Read())
        {
            sb.AppendLine($"{r.GetString(0)}|{r.GetString(1)}|{r.GetString(2)}|{r.GetInt32(3)}");
        }

        return sb.ToString();
    }

    public int ObtenerTotalOperario(string operario)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT IFNULL(SUM(P.Valor),0)
            FROM Pagos P
            JOIN TurnosOperario T ON T.Id = P.TurnoId
            WHERE T.Operario = $op
              AND T.Activo = 1;
        ";

        cmd.Parameters.AddWithValue("$op", operario);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<object> ListarCajasPorOperario()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                T.Id,
                T.Operario,
                T.FechaInicio,
                IFNULL(T.FechaCierre,''),
                T.Activo,
                IFNULL(SUM(P.Valor),0) AS Total,
                COUNT(P.Id) AS CantidadPagos
            FROM TurnosOperario T
            LEFT JOIN Pagos P ON P.TurnoId = T.Id
            GROUP BY T.Id
            ORDER BY T.Id DESC;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<object>();

        while (r.Read())
        {
            lista.Add(new
            {
                turnoId = r.GetInt32(0),
                operario = r.GetString(1),
                inicio = DateTime.Parse(r.GetString(2)),
                fin = r.GetString(3),
                activo = r.GetInt32(4) == 1,
                total = r.GetInt32(5),
                pagos = r.GetInt32(6)
            });
        }

        return lista;
    }

    public List<CajaDto> ListarCajas()
        => ListarCajas(null, null);

    public List<CajaDto> ListarCajas(string? desde, string? hasta)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        var where = "";
        if (!string.IsNullOrWhiteSpace(desde) && !string.IsNullOrWhiteSpace(hasta))
        {
            where = "WHERE date(COALESCE(T.FechaCierre, T.FechaInicio)) BETWEEN date($d) AND date($h)";
            cmd.Parameters.AddWithValue("$d", desde);
            cmd.Parameters.AddWithValue("$h", hasta);
        }

        cmd.CommandText = $@"
            SELECT
                T.Id,
                T.Operario,
                T.FechaInicio,
                IFNULL(T.FechaCierre,''),
                COUNT(P.Id) AS Pagos,
                IFNULL(SUM(P.Valor),0) AS Total,
                CASE WHEN T.Activo = 1 THEN 'Abierta'
                     ELSE 'Cerrada'
                END AS Estado
            FROM TurnosOperario T
            LEFT JOIN Pagos P ON P.TurnoId = T.Id
            {where}
            GROUP BY T.Id
            ORDER BY T.Id DESC;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<CajaDto>();

        while (r.Read())
        {
            lista.Add(new CajaDto
            {
                turnoId = r.GetInt32(0),
                operario = r.GetString(1),
                inicio = DateTime.Parse(r.GetString(2)),
                fin = string.IsNullOrEmpty(r.GetString(3)) ? null : DateTime.Parse(r.GetString(3)),
                pagos = r.GetInt32(4),
                total = Convert.ToInt32(r.GetDouble(5)),
                estado = r.GetString(6)
            });
        }

        return lista;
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
        auditar.Parameters.AddWithValue("$usuario", usuario);
        auditar.Parameters.AddWithValue("$accion", accion);
        auditar.Parameters.AddWithValue("$placa", string.IsNullOrWhiteSpace(placa) ? DBNull.Value : placa);
        auditar.Parameters.AddWithValue("$motivo", motivo);
        auditar.Parameters.AddWithValue("$observacion", observacion);
        auditar.ExecuteNonQuery();
    }
}
