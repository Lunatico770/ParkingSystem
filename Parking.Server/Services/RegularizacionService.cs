using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class RegularizacionService
{
    private readonly DbConnectionFactory dbFactory;

    public RegularizacionService(DbConnectionFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    public (bool Ok, string Mensaje) RegularizarIngreso(RegularizarIngresoRequest request)
    {
        string placa = (request.Placa ?? "").Trim().ToUpperInvariant();
        string usuario = (request.Usuario ?? "").Trim();
        string motivo = (request.Motivo ?? "").Trim();
        string observacion = (request.Observacion ?? "").Trim();

        if (string.IsNullOrWhiteSpace(placa))
            return (false, "La placa es obligatoria.");

        if (string.IsNullOrWhiteSpace(usuario))
            return (false, "El usuario es obligatorio.");

        if (string.IsNullOrWhiteSpace(motivo))
            return (false, "El motivo es obligatorio.");

        using var con = dbFactory.CreateConnection();
        con.Open();

        using var tx = con.BeginTransaction();

        int vehiculoId;
        using (var buscar = con.CreateCommand())
        {
            buscar.Transaction = tx;
            buscar.CommandText = @"
                SELECT Id
                FROM Vehiculos
                WHERE Placa = $placa AND Activo = 1
                LIMIT 1;
            ";
            buscar.Parameters.AddWithValue("$placa", placa);

            var idObj = buscar.ExecuteScalar();
            if (idObj == null)
                return (false, "La placa no existe o está inactiva.");

            vehiculoId = Convert.ToInt32(idObj);
        }

        using (var verificar = con.CreateCommand())
        {
            verificar.Transaction = tx;
            verificar.CommandText = @"
                SELECT COUNT(*)
                FROM Ingresos
                WHERE VehiculoId = $vehiculoId AND Cerrado = 0;
            ";
            verificar.Parameters.AddWithValue("$vehiculoId", vehiculoId);

            int abiertos = Convert.ToInt32(verificar.ExecuteScalar());
            if (abiertos > 0)
                return (false, "El vehículo ya tiene un ingreso activo.");
        }

        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string detalle = string.IsNullOrWhiteSpace(observacion)
            ? motivo
            : $"{motivo}. {observacion}";

        using (var insertar = con.CreateCommand())
        {
            insertar.Transaction = tx;
            insertar.CommandText = @"
                INSERT INTO Ingresos
                    (VehiculoId, HoraIngreso, HoraConfirmacion, Cerrado, Origen, Observacion, UsuarioRegistro)
                VALUES
                    ($vehiculoId, $ahora, $ahora, 0, 'REGULARIZACION', $observacion, $usuario);
            ";
            insertar.Parameters.AddWithValue("$vehiculoId", vehiculoId);
            insertar.Parameters.AddWithValue("$ahora", ahora);
            insertar.Parameters.AddWithValue("$observacion", detalle);
            insertar.Parameters.AddWithValue("$usuario", usuario);
            insertar.ExecuteNonQuery();
        }

        using (var actualizar = con.CreateCommand())
        {
            actualizar.Transaction = tx;
            actualizar.CommandText = "UPDATE Vehiculos SET Estado = 2 WHERE Id = $vehiculoId;";
            actualizar.Parameters.AddWithValue("$vehiculoId", vehiculoId);
            actualizar.ExecuteNonQuery();
        }

        using (var auditar = con.CreateCommand())
        {
            auditar.Transaction = tx;
            auditar.CommandText = @"
                INSERT INTO AuditoriaEventos
                    (Fecha, Usuario, Accion, Placa, Motivo, Observacion)
                VALUES
                    ($fecha, $usuario, 'REGULARIZAR_INGRESO', $placa, $motivo, $observacion);
            ";
            auditar.Parameters.AddWithValue("$fecha", ahora);
            auditar.Parameters.AddWithValue("$usuario", usuario);
            auditar.Parameters.AddWithValue("$placa", placa);
            auditar.Parameters.AddWithValue("$motivo", motivo);
            auditar.Parameters.AddWithValue("$observacion", observacion);
            auditar.ExecuteNonQuery();
        }

        tx.Commit();

        return (true, "Ingreso regularizado correctamente.");
    }
}
