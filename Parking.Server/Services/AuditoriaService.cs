using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class AuditoriaService
{
    private readonly DbConnectionFactory db;

    public AuditoriaService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public void Registrar(
        string usuario,
        string accion,
        string? placa,
        string motivo,
        string observacion)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO AuditoriaEventos
                (Fecha, Usuario, Accion, Placa, Motivo, Observacion)
            VALUES
                ($fecha, $usuario, $accion, $placa, $motivo, $observacion);
        ";
        cmd.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.Parameters.AddWithValue("$usuario", string.IsNullOrWhiteSpace(usuario) ? "SISTEMA" : usuario.Trim());
        cmd.Parameters.AddWithValue("$accion", accion);
        cmd.Parameters.AddWithValue("$placa", string.IsNullOrWhiteSpace(placa) ? DBNull.Value : placa.Trim());
        cmd.Parameters.AddWithValue("$motivo", motivo);
        cmd.Parameters.AddWithValue("$observacion", observacion);
        cmd.ExecuteNonQuery();
    }

    public List<AuditoriaEventoDto> Buscar(string? desde, string? hasta, string? usuario, string? accion)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        var sql = @"
            SELECT Id, Fecha, Usuario, Accion, IFNULL(Placa,''), IFNULL(Motivo,''), IFNULL(Observacion,'')
            FROM AuditoriaEventos
            WHERE 1 = 1
        ";

        if (!string.IsNullOrWhiteSpace(desde))
        {
            sql += " AND date(Fecha) >= date($desde) ";
            cmd.Parameters.AddWithValue("$desde", desde);
        }

        if (!string.IsNullOrWhiteSpace(hasta))
        {
            sql += " AND date(Fecha) <= date($hasta) ";
            cmd.Parameters.AddWithValue("$hasta", hasta);
        }

        if (!string.IsNullOrWhiteSpace(usuario))
        {
            sql += " AND Usuario LIKE $usuario ";
            cmd.Parameters.AddWithValue("$usuario", $"%{usuario.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(accion))
        {
            sql += " AND Accion LIKE $accion ";
            cmd.Parameters.AddWithValue("$accion", $"%{accion.Trim()}%");
        }

        sql += " ORDER BY datetime(Fecha) DESC, Id DESC LIMIT 1000;";
        cmd.CommandText = sql;

        using var r = cmd.ExecuteReader();
        var lista = new List<AuditoriaEventoDto>();

        while (r.Read())
        {
            lista.Add(new AuditoriaEventoDto
            {
                Id = r.GetInt32(0),
                Fecha = DateTime.Parse(r.GetString(1)),
                Usuario = r.GetString(2),
                Accion = r.GetString(3),
                Placa = r.GetString(4),
                Motivo = r.GetString(5),
                Observacion = r.GetString(6)
            });
        }

        return lista;
    }
}
