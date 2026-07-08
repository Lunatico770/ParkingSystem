namespace Parking.Server.Endpoints;

using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Services;

public static class LectoresEndpoints
{
    public static void MapLectoresEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/lectores");

        // ============================
        // LECTOR 1 → INGRESO
        // ============================
        grupo.MapPost("/ingreso/{placa}", (string placa) =>
        {
            using var connection = OpenDb();
            connection.Open();

            // Buscar vehículo
            var buscarVehiculo = connection.CreateCommand();
            buscarVehiculo.CommandText =
                "SELECT Id, Estado FROM Vehiculos WHERE Placa = $placa";
            buscarVehiculo.Parameters.AddWithValue("$placa", placa);

            using var reader = buscarVehiculo.ExecuteReader();

            if (!reader.Read())
                return Results.Ok(new { ok = false, mensaje = $"Vehículo {placa} no existe" });

            int vehiculoId = reader.GetInt32(0);
            int estadoActual = reader.GetInt32(1);
            reader.Close();

            // Estado debe ser FUERA (0)
            if (estadoActual != 0)
                return Results.Ok(new
                {
                    ok = false,
                    mensaje = $"Vehículo {placa} no puede ingresar. Estado actual: {estadoActual}"
                });

            // Registrar ingreso
            var insertarIngreso = connection.CreateCommand();
            insertarIngreso.CommandText =
            @"
                INSERT INTO Ingresos (VehiculoId, HoraIngreso)
                VALUES ($vehiculoId, $hora);
            ";
            insertarIngreso.Parameters.AddWithValue("$vehiculoId", vehiculoId);
            insertarIngreso.Parameters.AddWithValue("$hora",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            insertarIngreso.ExecuteNonQuery();

            // Cambiar estado → ENTRANDO (1)
            var actualizarEstado = connection.CreateCommand();
            actualizarEstado.CommandText =
                "UPDATE Vehiculos SET Estado = 1 WHERE Id = $id";
            actualizarEstado.Parameters.AddWithValue("$id", vehiculoId);
            actualizarEstado.ExecuteNonQuery();

            return Results.Ok(new { ok = true, accion = "abrir", mensaje = $"Ingreso registrado para {placa}" });
        });

        // ============================
        // LECTOR 2 → CONFIRMACIÓN
        // ============================
        grupo.MapPost("/confirmacion/{placa}", (string placa) =>
        {
            using var connection = OpenDb();
            connection.Open();

            // Buscar vehículo
            var buscarVehiculo = connection.CreateCommand();
            buscarVehiculo.CommandText =
                "SELECT Id, Estado FROM Vehiculos WHERE Placa = $placa";
            buscarVehiculo.Parameters.AddWithValue("$placa", placa);

            using var reader = buscarVehiculo.ExecuteReader();

            if (!reader.Read())
                return Results.Ok(new
                {
                    ok = false,
                    accion = "denegar",
                    mensaje = $"Vehículo {placa} no existe"
                });

            int vehiculoId = reader.GetInt32(0);
            int estadoActual = reader.GetInt32(1);
            reader.Close();

            // Debe estar ENTRANDO
            if (estadoActual != 1)
                return Results.Ok(new
                {
                    ok = false,
                    accion = "denegar",
                    mensaje = $"Vehículo {placa} no puede confirmar. Estado actual: {estadoActual}"
                });

            // Buscar ingreso pendiente
            var buscarIngreso = connection.CreateCommand();
            buscarIngreso.CommandText =
            @"
                SELECT Id
                FROM Ingresos
                WHERE VehiculoId = $vehiculoId
                  AND Cerrado = 0
                  AND HoraConfirmacion IS NULL
                ORDER BY Id DESC
                LIMIT 1;
            ";
            buscarIngreso.Parameters.AddWithValue("$vehiculoId", vehiculoId);

            var ingresoIdObj = buscarIngreso.ExecuteScalar();

            if (ingresoIdObj == null)
                return Results.Ok(new
                {
                    ok = false,
                    accion = "denegar",
                    mensaje = $"No hay ingreso pendiente para {placa}"
                });

            long ingresoId = Convert.ToInt64(ingresoIdObj);

            // Confirmar ingreso
            var actualizarIngreso = connection.CreateCommand();
            actualizarIngreso.CommandText =
            @"
                UPDATE Ingresos
                SET HoraConfirmacion = $hora
                WHERE Id = $id;
            ";
            actualizarIngreso.Parameters.AddWithValue("$hora",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            actualizarIngreso.Parameters.AddWithValue("$id", ingresoId);
            actualizarIngreso.ExecuteNonQuery();

            // Estado → DENTRO
            var actualizarEstado = connection.CreateCommand();
            actualizarEstado.CommandText =
                "UPDATE Vehiculos SET Estado = 2 WHERE Id = $id";
            actualizarEstado.Parameters.AddWithValue("$id", vehiculoId);
            actualizarEstado.ExecuteNonQuery();

            return Results.Ok(new
            {
                ok = true,
                accion = "abrir",
                mensaje = $"Entrada confirmada para {placa}"
            });
        });


        // ============================
        // LECTOR 3 → SALIDA
        // ============================
        grupo.MapPost("/salida/{placa}", (string placa) =>
        {
            using var connection = OpenDb();
            connection.Open();

            // Buscar vehículo
            var vehiculoCmd = connection.CreateCommand();
            vehiculoCmd.CommandText = @"
                SELECT Id, Estado, EsVip
                FROM Vehiculos
                WHERE Placa = $placa;
            ";
            vehiculoCmd.Parameters.AddWithValue("$placa", placa);

            using var v = vehiculoCmd.ExecuteReader();
            if (!v.Read())
                return Results.Ok(new { ok = false, accion = "denegar", mensaje = "Vehículo no existe" });

            int vehiculoId = v.GetInt32(0);
            int estado = v.GetInt32(1);
            bool esVip = v.GetInt32(2) == 1;
            v.Close();

            // VIP → salida directa
            if (esVip)
            {
                var updVip = connection.CreateCommand();
                updVip.CommandText = "UPDATE Vehiculos SET Estado = 0 WHERE Id = $id";
                updVip.Parameters.AddWithValue("$id", vehiculoId);
                updVip.ExecuteNonQuery();

                return Results.Ok(new { ok = true, accion = "abrir", mensaje = "Salida VIP" });
            }

            // Debe estar PAGADO
            if (estado != 3)
                return Results.Ok(new { ok = false, accion = "denegar", mensaje = "Vehículo no tiene pago válido" });

            // Obtener último pago
            var pagoCmd = connection.CreateCommand();
            pagoCmd.CommandText = @"
                SELECT HoraPago
                FROM Pagos
                WHERE VehiculoId = $vid
                ORDER BY Id DESC
                LIMIT 1;
            ";
            pagoCmd.Parameters.AddWithValue("$vid", vehiculoId);

            using var p = pagoCmd.ExecuteReader();
            if (!p.Read())
                return Results.Ok(new { ok = false, accion = "denegar", mensaje = "Pago no encontrado" });

            DateTime horaPago = DateTime.Parse(p.GetString(0));
            p.Close();

            DateTime ahora = DateTime.Now;
            int minutosSalida = (int)Math.Floor((ahora - horaPago).TotalMinutes);

            // Multa
            if (minutosSalida > 10)
            {
                var multaCmd = connection.CreateCommand();
                multaCmd.CommandText = @"
                    INSERT INTO Multas (VehiculoId, HoraSalida, MinutosExcedidos)
                    VALUES ($vid, $hora, $min);
                ";
                multaCmd.Parameters.AddWithValue("$vid", vehiculoId);
                multaCmd.Parameters.AddWithValue("$hora", ahora.ToString("yyyy-MM-dd HH:mm:ss"));
                multaCmd.Parameters.AddWithValue("$min", minutosSalida - 10);
                multaCmd.ExecuteNonQuery();
            }

            // Cerrar solo último ingreso abierto
            var cerrarIngreso = connection.CreateCommand();
            cerrarIngreso.CommandText = @"
                UPDATE Ingresos
                SET Cerrado = 1
                WHERE Id = (
                    SELECT Id FROM Ingresos
                    WHERE VehiculoId = $id AND Cerrado = 0
                    ORDER BY Id DESC LIMIT 1
                );
            ";
            cerrarIngreso.Parameters.AddWithValue("$id", vehiculoId);
            cerrarIngreso.ExecuteNonQuery();

            // Estado → FUERA
            var updEstado = connection.CreateCommand();
            updEstado.CommandText = "UPDATE Vehiculos SET Estado = 0 WHERE Id = $id";
            updEstado.Parameters.AddWithValue("$id", vehiculoId);
            updEstado.ExecuteNonQuery();

            return Results.Ok(new
            {
                ok = true,
                accion = "abrir",
                mensaje = minutosSalida > 10
                    ? $"Salida permitida con multa ({minutosSalida - 10} min)"
                    : "Salida permitida correctamente"
            });
        });
        app.MapPost("/lector/{codigo}/{origen}",
            (string codigo, string origen, ParkingEngine engine) =>
            {
                return engine.ProcesarLectura(codigo, origen);
            });

        // ✅ Última lectura (opcional)
        app.MapGet("/lector/ultimo",
            (ParkingEngine engine) =>
            {
                return engine.ObtenerUltimaLectura();
            });


    }


    // ============================
    // Helper DB (centralizado)
    // ============================
    private static SqliteConnection OpenDb()
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "Data", "parking.db");
        return new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
    }
}


