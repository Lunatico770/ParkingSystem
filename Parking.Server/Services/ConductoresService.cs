using Parking.Server.Data;

namespace Parking.Server.Services;

public sealed class ConductoresService
{
    private readonly DbConnectionFactory db;

    public ConductoresService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public List<object> ListarPorPlaca(string placa)
    {
        using var connection = db.CreateConnection();
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT
                C.Id,
                C.Nombre
            FROM Conductores C
            LEFT JOIN VehiculoConductores VC
                ON VC.ConductorId = C.Id
            LEFT JOIN Vehiculos V
                ON V.Id = VC.VehiculoId
            WHERE
                (V.Placa = $placa AND VC.Activo = 1)
                OR C.Relevante = 1
            GROUP BY C.Id
            ORDER BY C.Relevante, C.Nombre;
        ";

        cmd.Parameters.AddWithValue("$placa", placa);

        using var reader = cmd.ExecuteReader();
        var lista = new List<object>();

        while (reader.Read())
        {
            lista.Add(new
            {
                id = reader.GetInt32(0),
                nombre = reader.GetString(1)
            });
        }

        return lista;
    }

    public List<object> ListarPorVehiculo(int vehiculoId)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT C.Id, C.Documento, C.Nombre, V.Placa
            FROM VehiculoConductores VC
            JOIN Conductores C ON C.Id = VC.ConductorId
            JOIN Vehiculos V ON V.Id = VC.VehiculoId
            WHERE VC.VehiculoId = $vid
            ORDER BY C.Nombre;
        ";

        cmd.Parameters.AddWithValue("$vid", vehiculoId);

        using var r = cmd.ExecuteReader();
        var lista = new List<object>();

        while (r.Read())
        {
            lista.Add(new
            {
                id = r.GetInt32(0),
                documento = r.GetString(1),
                nombre = r.GetString(2),
                placa = r.GetString(3)
            });
        }

        return lista;
    }
}
