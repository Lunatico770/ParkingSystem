using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Parking.Server.Services;

public static class TagEndpoints
{
    public static void MapTagEndpoints(this WebApplication app)
    {
        // Iniciar asignación de tag
        app.MapPost("/tags/asignar/iniciar", async (
            [FromBody] StartAssignmentRequest request,
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                logger.LogDebug($"Iniciando asignación - Vehículo: {request.VehicleId}, Lector: {request.Reader}");

                bool success = tagReader.StartTagAssignment(request.VehicleId, request.Reader);

                if (!success)
                    return Results.BadRequest("No se pudo iniciar la asignación. Verifique el lector.");

                return Results.Ok(new
                {
                    success = true,
                    message = $"Modo asignación activo. Pase el tag por el lector {request.Reader} dentro de 30 segundos."
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error iniciando asignación");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });

        // Cancelar asignación
        app.MapPost("/tags/asignar/cancelar/{reader}", (
            string reader,
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                tagReader.CancelTagAssignment(reader);
                logger.LogDebug($"Asignación cancelada para lector: {reader}");
                return Results.Ok("Asignación cancelada");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error cancelando asignación para lector: {reader}");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });

        // Obtener estado de asignaciones activas
        app.MapGet("/tags/asignar/estado", (
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                var sessions = tagReader.GetAssignmentSessions();
                var status = tagReader.GetServiceStatus();

                logger.LogDebug($"📊 Consultando estado - Sesiones activas: {sessions.Count}");

                return Results.Ok(new
                {
                    serviceStatus = status,
                    activeSessions = sessions
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error obteniendo estado de asignaciones");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });

        // Obtener estado del servicio
        app.MapGet("/tags/servicio/estado", (
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                var status = tagReader.GetServiceStatus();
                logger.LogDebug($"📡 Estado del servicio: {(status?.IsRunning == true ? "Activo" : "Inactivo")}");
                return Results.Ok(status);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error obteniendo estado del servicio");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });

        // Endpoint para forzar limpieza de sesiones expiradas
        app.MapPost("/tags/asignar/limpiar", (
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                // La limpieza ya se hace automáticamente, pero este endpoint fuerza una limpieza
                logger.LogDebug("Forzando limpieza de sesiones expiradas");

                // Como no hay un método público para limpiar, simplemente llamamos a GetAssignmentSessions
                // que ya invoca la limpieza interna
                var sessions = tagReader.GetAssignmentSessions();

                return Results.Ok(new
                {
                    message = "Limpieza completada",
                    sesionesRestantes = sessions.Count
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en limpieza de sesiones");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });

        app.MapGet("/admin/exportar/vehiculos-tags", (TagsService tags) =>
        {
            return tags.ExportarVehiculosTags();
        });

        // Test de conexión con la controladora
        app.MapGet("/tags/servicio/test-conexion", (
            [FromServices] UnifiedTagReaderService tagReader,
            [FromServices] ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("TagEndpoints");

            try
            {
                var status = tagReader.GetServiceStatus();
                bool isConnected = status?.IsRunning == true;

                logger.LogDebug($"Test conexión: {(isConnected ? "CONECTADO" : "DESCONECTADO")}");

                return Results.Ok(new
                {
                    conectado = isConnected,
                    ip = status?.ControllerIP,
                    uptime = status?.Uptime.ToString("hh\\:mm\\:ss"),
                    lecturasTotales = status?.TotalReads,
                    asignacionesActivas = status?.ActiveAssignments
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en test de conexión");
                return Results.Problem($"Error interno: {ex.Message}");
            }
        });
    }
}

public class StartAssignmentRequest
{
    public int VehicleId { get; set; }
    public string Reader { get; set; } = string.Empty; // "ingreso", "confirmacion", "salida"
}
