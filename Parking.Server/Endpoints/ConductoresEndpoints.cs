using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Services;
using System.Text.Json;

public static class ConductoresEndpoints
{
    public static void MapConductoresEndpoints(this WebApplication app)
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "Data", "parking.db");

        // ========================================
        // OBTENER CONDUCTORES POR PLACA (operario)
        // ========================================
        app.MapGet("/conductores/{placa}",
        (string placa, ConductoresService conductores) =>
        {
            try
            {
                var resultado = conductores.ListarPorPlaca(placa);
                return Results.Ok(resultado);
            }
            catch (Exception ex)
            {
                return Results.Json(new { ok = false, mensaje = "Error al obtener conductores", detalle = ex.Message }, statusCode: 500);
            }
        });

        app.MapPost("/admin/conductores/{id}/relevante/{valor}",
        async (int id, int valor, AuditoriaService auditoria) =>
        {
            using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
            await con.OpenAsync();

            var datosCmd = con.CreateCommand();
            datosCmd.CommandText = "SELECT Nombre, Relevante FROM Conductores WHERE Id = $id;";
            datosCmd.Parameters.AddWithValue("$id", id);

            string nombre = "";
            int anterior = 0;
            using (var datos = await datosCmd.ExecuteReaderAsync())
            {
                if (await datos.ReadAsync())
                {
                    nombre = datos.GetString(0);
                    anterior = datos.GetInt32(1);
                }
            }

            var cmd = con.CreateCommand();

            cmd.CommandText =
                "UPDATE Conductores SET Relevante = $v WHERE Id = $id";

            cmd.Parameters.AddWithValue("$v", valor);
            cmd.Parameters.AddWithValue("$id", id);

            await cmd.ExecuteNonQueryAsync();

            if (anterior != valor)
            {
                auditoria.Registrar(
                    "ADMIN",
                    "CAMBIAR_RELEVANCIA_CONDUCTOR",
                    null,
                    "Cambio de relevancia",
                    $"ConductorId: {id}. Nombre: {nombre}. Relevante anterior: {(anterior == 1 ? "Sí" : "No")}. Relevante nuevo: {(valor == 1 ? "Sí" : "No")}");
            }

            return Results.Ok();
        });


        // ========================================
        // OBTENER CONDUCTORES POR VEHÍCULO ID (admin)
        // ========================================
        app.MapGet("/admin/conductores/vehiculo/{vehiculoId}",
        (int vehiculoId, ConductoresService conductores) =>
        {
            try
            {
                var resultado = conductores.ListarPorVehiculo(vehiculoId);
                return Results.Ok(resultado);
            }
            catch (Exception ex)
            {
                return Results.Json(new { ok = false, mensaje = "Error al obtener conductores del vehículo", detalle = ex.Message }, statusCode: 500);
            }
        });

        // ========================================
        // LISTAR TODOS LOS CONDUCTORES (JSON)
        // ========================================
        app.MapGet("/admin/conductores", () =>
        {
            try
            {
                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"
            SELECT
                C.Id,
                C.Documento,
                C.Nombre,
                CASE 
                    WHEN C.Relevante = 1 THEN '—'
                    ELSE IFNULL(V.Placa, '—')
                END AS Placa,
                IFNULL(VC.Activo, 0),
                C.Relevante
            FROM Conductores C
            LEFT JOIN VehiculoConductores VC 
                ON VC.ConductorId = C.Id AND VC.Activo = 1
            LEFT JOIN Vehiculos V 
                ON V.Id = VC.VehiculoId
            GROUP BY C.Id
            ORDER BY C.Relevante, C.Nombre;
        ";

                using var r = cmd.ExecuteReader();
                var lista = new List<object>();

                while (r.Read())
                {
                    lista.Add(new
                    {
                        id = r.GetInt32(0),
                        documento = r.GetString(1),
                        nombre = r.GetString(2),
                        placa = r.GetString(3),
                        activo = r.GetInt32(4) == 1,
                        relevante = r.GetInt32(5) == 1
                    });
                }

                return Results.Ok(lista);
            }
            catch (Exception ex)
            {
                return Results.Json(new
                {
                    ok = false,
                    mensaje = "Error al listar conductores",
                    detalle = ex.Message
                }, statusCode: 500);
            }
        });

        app.MapGet("/admin/exportar/conductores-vehiculos", () =>
        {
            using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"
        SELECT
            C.Nombre,
            C.Documento,
            V.Placa,
            E.Nombre as Empresa,
            V.EsVip
        FROM Conductores C
        LEFT JOIN VehiculoConductores VC 
            ON VC.ConductorId = C.Id AND VC.Activo = 1
        LEFT JOIN Vehiculos V 
            ON V.Id = VC.VehiculoId
        LEFT JOIN Empresas E
            ON E.Id = V.EmpresaId
        ORDER BY E.Nombre, V.Placa;
    ";

            using var r = cmd.ExecuteReader();

            var lista = new List<object>();

            while (r.Read())
            {
                lista.Add(new
                {
                    nombre = r.IsDBNull(0) ? "" : r.GetString(0),
                    documento = r.IsDBNull(1) ? "" : r.GetString(1),
                    placa = r.IsDBNull(2) ? "" : r.GetString(2),
                    empresa = r.IsDBNull(3) ? "" : r.GetString(3),
                    esVip = !r.IsDBNull(4) && r.GetBoolean(4)
                });
            }

            return Results.Ok(lista);
        });

        // ========================================
        // EDITAR NOMBRE DE CONDUCTOR (simple)
        // ========================================
        app.MapPost("/admin/conductores/editar/{id}/{nombre}",
        (int id, string nombre) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                    return Results.BadRequest(new { ok = false, mensaje = "El nombre no puede estar vacío" });

                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Conductores SET Nombre = $n WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$n", nombre);
                cmd.Parameters.AddWithValue("$id", id);

                int afectadas = cmd.ExecuteNonQuery();
                if (afectadas == 0)
                    return Results.NotFound(new { ok = false, mensaje = "Conductor no encontrado" });

                return Results.Ok(new { ok = true, mensaje = "Conductor actualizado" });
            }
            catch (Exception ex)
            {
                return Results.Json(new { ok = false, mensaje = "Error al actualizar conductor", detalle = ex.Message }, statusCode: 500);
            }
        });

        // ========================================
        // CREAR CONDUCTOR + ASIGNAR PLACA (JSON)
        // ========================================
        app.MapPost("/admin/conductores/crear", async (CrearConductorRequest request) =>
        {
            try
            {
                // Validar datos básicos
                if (string.IsNullOrWhiteSpace(request.Documento) ||
                    string.IsNullOrWhiteSpace(request.Nombre))
                {
                    return Results.BadRequest(new
                    {
                        ok = false,
                        mensaje = "Documento y nombre son obligatorios"
                    });
                }

                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                await con.OpenAsync();
                using var tx = await con.BeginTransactionAsync();

                // 1️⃣ Verificar si el documento ya existe
                var cmdCheckDoc = con.CreateCommand();
                cmdCheckDoc.CommandText =
                    "SELECT Id FROM Conductores WHERE Documento = $doc";
                cmdCheckDoc.Parameters.AddWithValue("$doc", request.Documento);

                var docExistente = await cmdCheckDoc.ExecuteScalarAsync();
                if (docExistente != null)
                {
                    return Results.BadRequest(new
                    {
                        ok = false,
                        mensaje = "Ya existe un conductor con ese documento"
                    });
                }

                // 2️⃣ Crear conductor
                var cmdInsertConductor = con.CreateCommand();
                cmdInsertConductor.CommandText = @"
            INSERT INTO Conductores (Documento, Nombre, Relevante)
            VALUES ($doc, $nom, $rel);
            SELECT last_insert_rowid();
        ";

                cmdInsertConductor.Parameters.AddWithValue("$doc", request.Documento);
                cmdInsertConductor.Parameters.AddWithValue("$nom", request.Nombre);
                cmdInsertConductor.Parameters.AddWithValue("$rel", request.Relevante ? 1 : 0);

                int conductorId = Convert.ToInt32(await cmdInsertConductor.ExecuteScalarAsync());

                int vehiculoId = 0;

                // 3️⃣ Si NO es relevante, asignar vehículo
                if (!request.Relevante)
                {
                    if (string.IsNullOrWhiteSpace(request.Placa))
                    {
                        return Results.BadRequest(new { ok = false, mensaje = "Debe indicar una placa" });
                    }

                    var cmdVehiculo = con.CreateCommand();
                    cmdVehiculo.CommandText =
                        "SELECT Id FROM Vehiculos WHERE Placa = $placa AND Activo = 1";

                    cmdVehiculo.Parameters.AddWithValue("$placa", request.Placa);

                    var vehiculoIdObj = await cmdVehiculo.ExecuteScalarAsync();

                    if (vehiculoIdObj == null)
                    {
                        return Results.BadRequest(new
                        {
                            ok = false,
                            mensaje = "La placa no existe o está inactiva"
                        });
                    }

                    vehiculoId = Convert.ToInt32(vehiculoIdObj);

                    var cmdAsignar = con.CreateCommand();
                    cmdAsignar.CommandText = @"
                INSERT INTO VehiculoConductores (VehiculoId, ConductorId, Activo)
                VALUES ($vid, $cid, 1)
                ON CONFLICT(VehiculoId, ConductorId)
                DO UPDATE SET Activo = 1;
            ";

                    cmdAsignar.Parameters.AddWithValue("$vid", vehiculoId);
                    cmdAsignar.Parameters.AddWithValue("$cid", conductorId);

                    await cmdAsignar.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();

                return Results.Ok(new
                {
                    ok = true,
                    mensaje = request.Relevante
                        ? "Conductor relevante creado correctamente"
                        : "Conductor creado y asignado al vehículo",
                    conductorId,
                    vehiculoId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error creando conductor: {ex.Message}");

                return Results.Json(new
                {
                    ok = false,
                    mensaje = "Error interno del servidor",
                    detalle = ex.Message
                }, statusCode: 500);
            }
        });

        // ========================================
        // BUSCAR CONDUCTORES (JSON)
        // ========================================
        app.MapGet("/admin/conductores/buscar", async (string? texto, string? placa, int? activo) =>
        {
            try
            {
                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                await con.OpenAsync();

                var sql = @"
                    SELECT
                        C.Id,
                        C.Documento,
                        C.Nombre,
                        CASE 
                            WHEN C.Relevante = 1 THEN '—'
                            ELSE IFNULL(V.Placa, '—')
                        END,
                        IFNULL(VC.Activo, 0),
                        C.Relevante
                    FROM Conductores C
                    LEFT JOIN VehiculoConductores VC 
                        ON VC.ConductorId = C.Id AND VC.Activo = 1
                    LEFT JOIN Vehiculos V 
                        ON V.Id = VC.VehiculoId
                    WHERE 1 = 1
                    GROUP BY C.Id
                ";

                var cmd = con.CreateCommand();

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    sql += " AND (C.Documento LIKE $texto OR C.Nombre LIKE $texto) ";
                    cmd.Parameters.AddWithValue("$texto", $"%{texto}%");
                }

                if (!string.IsNullOrWhiteSpace(placa))
                {
                    sql += " AND V.Placa LIKE $placa ";
                    cmd.Parameters.AddWithValue("$placa", $"%{placa}%");
                }

                if (activo.HasValue)
                {
                    sql += " AND VC.Activo = $activo ";
                    cmd.Parameters.AddWithValue("$activo", activo.Value);
                }

                sql += " ORDER BY C.Nombre;";
                cmd.CommandText = sql;

                using var r = await cmd.ExecuteReaderAsync();
                var lista = new List<object>();

                while (await r.ReadAsync())
                {
                    lista.Add(new
                    {
                        id = r.GetInt32(0),
                        documento = r.GetString(1),
                        nombre = r.GetString(2),
                        placa = r.GetString(3),
                        activo = r.GetInt32(4) == 1,
                        relevante = r.GetInt32(5) == 1
                    });
                }

                return Results.Ok(lista);
            }
            catch (Exception ex)
            {
                return Results.Json(new { ok = false, mensaje = "Error en búsqueda de conductores", detalle = ex.Message }, statusCode: 500);
            }
        });

        // ========================================
        // EDITAR CONDUCTOR COMPLETO + REASIGNAR PLACA (JSON)
        // ========================================
        app.MapPost("/admin/conductores/editar/completo", async (EditarConductorRequest request) =>
        {
            try
            {
                if (request.Id <= 0 ||
                string.IsNullOrWhiteSpace(request.Documento) ||
                string.IsNullOrWhiteSpace(request.Nombre))
                {
                    return Results.BadRequest(new { ok = false, mensaje = "Documento y nombre son obligatorios" });
                }
                if (!request.Relevante && string.IsNullOrWhiteSpace(request.Placa))
                {
                    return Results.BadRequest(new { ok = false, mensaje = "Debe indicar una placa" });
                }

                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                await con.OpenAsync();
                using var tx = await con.BeginTransactionAsync();

                // 1️⃣ Actualizar datos del conductor
                var upd = con.CreateCommand();
                upd.CommandText = @"
                    UPDATE Conductores
                    SET Documento = $doc,
                        Nombre = $nom,
                        Relevante = $rel
                    WHERE Id = $id;
                ";
                upd.Parameters.AddWithValue("$doc", request.Documento);
                upd.Parameters.AddWithValue("$nom", request.Nombre);
                upd.Parameters.AddWithValue("$id", request.Id);
                upd.Parameters.AddWithValue("$rel", request.Relevante ? 1 : 0);

                int afectadas = await upd.ExecuteNonQueryAsync();
                if (afectadas == 0)
                {
                    return Results.NotFound(new { ok = false, mensaje = "Conductor no encontrado" });
                }

                if (!request.Relevante)
                {
                    var getVeh = con.CreateCommand();
                    getVeh.CommandText = "SELECT Id FROM Vehiculos WHERE Placa = $placa AND Activo = 1";
                    getVeh.Parameters.AddWithValue("$placa", request.Placa);

                    var vehiculoIdObj = await getVeh.ExecuteScalarAsync();
                    if (vehiculoIdObj == null)
                    {
                        return Results.BadRequest(new { ok = false, mensaje = "La placa no existe o está inactiva" });
                    }

                    int vehiculoId = Convert.ToInt32(vehiculoIdObj);

                    var rel = con.CreateCommand();
                    rel.CommandText = @"
                        INSERT INTO VehiculoConductores (VehiculoId, ConductorId, Activo)
                        VALUES ($vehiculoId, $conductorId, 1)
                        ON CONFLICT(VehiculoId, ConductorId) DO UPDATE SET Activo = 1;
                    ";

                    rel.Parameters.AddWithValue("$vehiculoId", vehiculoId);
                    rel.Parameters.AddWithValue("$conductorId", request.Id);

                    await rel.ExecuteNonQueryAsync();
                }
                else
                {
                    // eliminar relaciones si pasa a ser relevante
                    var del = con.CreateCommand();
                    del.CommandText = "DELETE FROM VehiculoConductores WHERE ConductorId = $id";
                    del.Parameters.AddWithValue("$id", request.Id);
                    await del.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
                return Results.Ok(new { ok = true, mensaje = "Conductor actualizado y reasignado correctamente" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error editando conductor: {ex.Message}");
                return Results.Json(new { ok = false, mensaje = "Error interno del servidor", detalle = ex.Message }, statusCode: 500);
            }
        });

        // ========================================
        // ACTIVAR / DESACTIVAR RELACIÓN VEHÍCULO-CONDUCTOR
        // ========================================
        app.MapPost("/admin/vehiculos/{vehiculoId}/conductores/{conductorId}/toggle", async (int vehiculoId, int conductorId) =>
        {
            try
            {
                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
                await con.OpenAsync();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"
                    UPDATE VehiculoConductores
                    SET Activo = CASE WHEN Activo = 1 THEN 0 ELSE 1 END
                    WHERE VehiculoId = $vehiculoId AND ConductorId = $conductorId;
                ";
                cmd.Parameters.AddWithValue("$vehiculoId", vehiculoId);
                cmd.Parameters.AddWithValue("$conductorId", conductorId);

                int afectadas = await cmd.ExecuteNonQueryAsync();
                if (afectadas == 0)
                    return Results.NotFound(new { ok = false, mensaje = "Relación no encontrada" });

                return Results.Ok(new { ok = true, mensaje = "Relación actualizada" });
            }
            catch (Exception ex)
            {
                return Results.Json(new { ok = false, mensaje = "Error al cambiar estado", detalle = ex.Message }, statusCode: 500);
            }
        });
        app.MapDelete("/admin/conductores/{id:int}", async (int id) =>
        {
            using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(dbPath));
            await con.OpenAsync();

            // eliminar relaciones primero
            var rel = con.CreateCommand();
            rel.CommandText = "DELETE FROM VehiculoConductores WHERE ConductorId = $id;";
            rel.Parameters.AddWithValue("$id", id);
            await rel.ExecuteNonQueryAsync();

            // eliminar conductor
            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Conductores WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);

            int filas = await cmd.ExecuteNonQueryAsync();
            if (filas == 0)
                return Results.NotFound("No existe");

            return Results.Ok("Conductor eliminado");
        });


    }
}

// ========================================
// DTOs para peticiones (fuera del método)
// ========================================
public class CrearConductorRequest
{
    public string Placa { get; set; } = "";
    public string Documento { get; set; } = "";
    public string Nombre { get; set; } = "";

    public bool Relevante { get; set; }
}

public class EditarConductorRequest
{
    public int Id { get; set; }
    public string Documento { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Placa { get; set; } = "";

    public bool Relevante { get; set; }
}


