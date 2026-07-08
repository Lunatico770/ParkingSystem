using Parking.Server.Models;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class TorniquetesEndpoints
{
    public static void MapTorniquetesEndpoints(this WebApplication app)
    {
        var admin = app.MapGroup("/admin/torniquetes");

        admin.MapGet("/qrs", (TorniquetesService torniquetes) =>
        {
            return Results.Ok(torniquetes.ListarQrEmpresas());
        });

        admin.MapPost("/qrs/{empresaId:int}/asignar/iniciar",
        (int empresaId, int torniquete, string? usuario, TorniquetesService torniquetes) =>
        {
            var result = torniquetes.IniciarAsignacionQr(empresaId, torniquete, usuario ?? "ADMIN");
            if (!result.ok)
                return Results.BadRequest(new { ok = false, mensaje = result.mensaje });

            return Results.Ok(new { ok = true, mensaje = result.mensaje });
        });

        admin.MapGet("/conteos/{desde}/{hasta}", (string desde, string hasta, TorniquetesService torniquetes) =>
        {
            return Results.Ok(torniquetes.ObtenerConteos(desde, hasta));
        });

        app.MapPost("/torniquetes/leer", (RegistrarQrRequest request, TorniquetesService torniquetes) =>
        {
            var result = torniquetes.ProcesarLecturaWiegand(request.CodigoQr, request.Torniquete);
            if (!result.ok)
                return Results.BadRequest(new { ok = false, accion = "denegar", mensaje = result.mensaje });

            return Results.Ok(new { ok = true, accion = result.accion, mensaje = result.mensaje, empresa = result.empresa });
        });

        app.MapPost("/torniquetes/leer/{torniquete:int}/{codigoQr}", (int torniquete, string codigoQr, TorniquetesService torniquetes) =>
        {
            var result = torniquetes.ProcesarLecturaWiegand(codigoQr, torniquete);
            if (!result.ok)
                return Results.BadRequest(new { ok = false, accion = "denegar", mensaje = result.mensaje });

            return Results.Ok(new { ok = true, accion = result.accion, mensaje = result.mensaje, empresa = result.empresa });
        });
    }
}
