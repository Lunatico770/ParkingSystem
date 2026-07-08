using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;
using Parking.Server.Services;
using System.Text;
using System.Text.Json;

namespace Parking.Server.Endpoints;

public static class OperarioEndpoints
{
    public static void MapOperarioEndpoints(this WebApplication app)
    {
        // ================================
        // 📌 RESUMEN DE CAJA DEL DÍA
        // ================================
        app.MapGet("/operario/caja/resumen", (CajaService caja) =>
        {
            return caja.ObtenerResumenDia();
        });
        app.MapGet("/operario/caja/resumen/{operario}", (string operario, CajaService caja) =>
        {
            return caja.ObtenerResumenOperario(operario);
        });


        // ================================
        // 📌 TOTAL RECAUDADO HOY
        // ================================
        app.MapGet("/operario/caja/total", (CajaService caja) =>
        {
            return caja.ObtenerTotalDia().ToString();
        });
        app.MapGet("/operario/caja/total/{operario}", (string operario, CajaService caja) =>
        {
            return caja.ObtenerTotalOperario(operario);
        });


        // ================================
        // 📌 CIERRE DE CAJA
        // ================================
        app.MapPost("/operario/caja/cerrar", (string operario, CajaService caja) =>
        {
            caja.RegistrarCierreDia(operario);
            return Results.Ok("Cierre registrado");
        });


        app.MapPost("/operario/turno/iniciar/{operario}", (string operario, CajaService caja) =>
        {
            var result = caja.IniciarTurno(operario);
            return Results.Ok(new
            {
                ok = result.ok,
                mensaje = result.mensaje,
                turnoId = result.turnoId,
                reutilizado = result.reutilizado
            });
        });


        app.MapPost("/operario/turno/cerrar/{operario}", (string operario, CajaService caja) =>
        {
            var result = caja.CerrarTurno(operario);
            if (!result.ok)
                return Results.BadRequest(result.mensaje);

            return Results.Ok(result.mensaje);
        });


        // ================================
        // 🚧 APERTURA MANUAL (PENDIENTE)
        // ================================
        // En OperarioEndpoints.cs
        app.MapPost("/operario/apertura/manual/{origen}/{operario}",
        (string origen, string operario, [FromServices] UnifiedTagReaderService tagReader, [FromServices] AuditoriaService auditoria, [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("OperarioEndpoints");

            try
            {
                logger.LogDebug($"Apertura manual solicitada: {origen} por {operario}");

                bool ok = tagReader.AbrirPuerta(origen);

                if (!ok)
                {
                    auditoria.Registrar(
                        operario,
                        "APERTURA_MANUAL_FALLIDA",
                        null,
                        "Apertura manual",
                        $"Origen: {origen}. No se pudo abrir la puerta físicamente.");
                    return Results.Problem("No se pudo abrir la puerta físicamente", statusCode: 500);
                }

                auditoria.Registrar(
                    operario,
                    "APERTURA_MANUAL",
                    null,
                    "Apertura manual",
                    $"Origen: {origen}");

                return Results.Ok("Puerta abierta correctamente");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en apertura manual");
                return Results.Problem($"Error interno: {ex.Message}", statusCode: 500);
            }
        });


        app.MapPost("/operario/regularizar-ingreso",
        (RegularizarIngresoRequest request, [FromServices] RegularizacionService service) =>
        {
            var result = service.RegularizarIngreso(request);

            if (!result.Ok)
                return Results.BadRequest(new { ok = false, mensaje = result.Mensaje });

            return Results.Ok(new { ok = true, mensaje = result.Mensaje });
        });


        app.MapPost("/operario/cambiar-clave", async (HttpContext ctx, AuditoriaService auditoria) =>
        {
            try
            {
                var body = await JsonSerializer.DeserializeAsync<JsonElement>(ctx.Request.Body);

                if (!body.TryGetProperty("Usuario", out var u) ||
                    !body.TryGetProperty("ClaveNueva", out var cn))
                {
                    return Results.BadRequest("Datos incompletos");
                }

                string usuario = u.GetString() ?? "";
                string claveNueva = cn.GetString() ?? "";

                if (string.IsNullOrWhiteSpace(claveNueva))
                    return Results.BadRequest("La nueva contraseña es inválida");

                using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(Path.Combine(AppContext.BaseDirectory, "Data", "parking.db")));
                con.Open();

                // 🔒 Validar rol
                var rolCmd = con.CreateCommand();
                rolCmd.CommandText = "SELECT Rol FROM Usuarios WHERE Usuario = $u;";
                rolCmd.Parameters.AddWithValue("$u", usuario);

                var rolObj = rolCmd.ExecuteScalar();
                if (rolObj == null)
                    return Results.BadRequest("Usuario no existe");

                string rol = rolObj.ToString() ?? "";
                if (rol == "ADMIN")
                    return Results.BadRequest(
                        "El administrador solo puede cambiar su contraseña con clave actual"
                    );

                // 🔁 Actualizar clave
                var upd = con.CreateCommand();
                upd.CommandText = @"
            UPDATE Usuarios
            SET Password = $p
            WHERE Usuario = $u AND Activo = 1;
        ";
                upd.Parameters.AddWithValue("$p", PasswordService.Hash(claveNueva));
                upd.Parameters.AddWithValue("$u", usuario);

                int rows = upd.ExecuteNonQuery();

                if (rows == 0)
                    return Results.BadRequest("No se pudo actualizar la contraseña");

                auditoria.Registrar(
                    usuario,
                    "CAMBIAR_CLAVE",
                    null,
                    "Cambio de contraseña",
                    $"Usuario: {usuario}. Cambio realizado por flujo operario.");

                return Results.Ok("Contraseña actualizada correctamente");
            }
            catch (Exception ex)
            {
                // 🔥 NUNCA devolver error vacío
                return Results.Problem("Error interno: " + ex.Message);
            }
        });
    }
}


