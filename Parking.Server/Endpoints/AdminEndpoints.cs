using Parking.Server.Models;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        app.MapGet("/admin/sistema/config", (SistemaService sistema) =>
        {
            var config = sistema.ObtenerConfig();
            return config == null ? Results.NotFound() : Results.Ok(config);
        });

        app.MapPut("/admin/sistema/config", (SistemaConfigDto dto, SistemaService sistema) =>
        {
            try
            {
                var result = sistema.GuardarConfig(dto);
                if (!result.ok)
                    return Results.BadRequest(new { ok = false, mensaje = result.mensaje });

                return Results.Ok(new
                {
                    ok = true,
                    mensaje = result.mensaje,
                    filasActualizadas = result.filasActualizadas
                });
            }
            catch (Exception ex)
            {
                return Results.Json(new
                {
                    ok = false,
                    mensaje = "Error interno guardando configuración",
                    detalle = ex.Message,
                    tipo = ex.GetType().Name
                }, statusCode: 500);
            }
        });

        app.MapGet("/admin/contabilidad/pagos/{desde}/{hasta}",
        (string desde, string hasta, ReportesService reportes) =>
        {
            return Results.Ok(reportes.ListarPagos(desde, hasta));
        });

        app.MapGet("/admin/contabilidad/multas/{desde}/{hasta}", (string desde, string hasta, ReportesService reportes) =>
        {
            return Results.Ok(reportes.ListarMultas(desde, hasta));
        });

        app.MapGet("/admin/cajas/{desde}/{hasta}",
        (string desde, string hasta, ReportesService reportes) =>
        {
            return Results.Ok(reportes.ListarCajas(desde, hasta));
        });

        app.MapGet("/admin/cajas", (ReportesService reportes) =>
        {
            return Results.Ok(reportes.ListarCajas());
        });

        app.MapGet("/admin/auditoria",
        (string? desde, string? hasta, string? usuario, string? accion, AuditoriaService auditoria) =>
        {
            return Results.Ok(auditoria.Buscar(desde, hasta, usuario, accion));
        });

        app.MapPost("/admin/auditoria/evento",
        (AuditoriaRegistroDto dto, AuditoriaService auditoria) =>
        {
            auditoria.Registrar(
                dto.Usuario,
                dto.Accion,
                dto.Placa,
                dto.Motivo,
                dto.Observacion);

            return Results.Ok(new { ok = true });
        });

        app.MapPost("/admin/sistema/empresa", (EmpresaSistemaDto dto, SistemaService sistema) =>
        {
            var error = sistema.GuardarEmpresa(dto);
            return error == null
                ? Results.Ok(new { ok = true, mensaje = "Empresa actualizada" })
                : Results.BadRequest(new { ok = false, mensaje = error });
        });

        app.MapGet("/admin/sistema/empresa", (SistemaService sistema) =>
        {
            var empresa = sistema.ObtenerEmpresa();
            return empresa == null ? Results.NotFound() : Results.Ok(empresa);
        });
    }
}

public record AuditoriaRegistroDto(
    string Usuario,
    string Accion,
    string? Placa,
    string Motivo,
    string Observacion);
