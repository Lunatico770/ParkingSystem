using Parking.Server.Models;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class PagosEndpoints
{
    public static void MapPagosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/admin/pagos");

        group.MapGet("/consulta/{placa}", (string placa, PagosService pagos) =>
        {
            var info = pagos.ConsultarPago(placa);
            if (info == null)
                return Results.NotFound(new { ok = false, mensaje = "No hay ingreso activo" });

            return Results.Ok(info);
        });

        group.MapPost("/", (PagoRegistrarDto dto, PagosService pagos) =>
        {
            return Results.Ok(pagos.RegistrarPago(dto));
        });

        group.MapGet("/comprobante/{placa}", (string placa, PagosService pagos) =>
        {
            var texto = pagos.GenerarComprobante(placa);
            if (texto == null)
                return Results.NotFound("No hay pago registrado");

            return Results.Text(texto);
        });

        group.MapPost("/preview", (PagoPreviewRequestDto dto, PagosService pagos) =>
        {
            return Results.Ok(pagos.GenerarPreview(dto));
        });

        app.MapGet("/admin/multas/{desde}/{hasta}", (string desde, string hasta, PagosService pagos) =>
        {
            return Results.Ok(pagos.ListarMultas(
                DateTime.Parse(desde),
                DateTime.Parse(hasta)));
        });
    }
}
