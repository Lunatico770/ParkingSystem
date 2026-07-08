using Parking.Server.Models;
using Parking.Server.Services;

public static class VehiculosEndpoints
{
    public static void MapVehiculosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/admin/vehiculos");

        group.MapGet("/", (VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.Listar());
        });

        group.MapPost("/", (VehiculoCrearDto dto, VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.Crear(dto));
        });

        group.MapPut("/{id:int}/estado",
        (int id, EstadoDto dto, VehiculosService vehiculos) =>
        {
            vehiculos.CambiarEstado(id, dto.Activo);
            return Results.Ok(new { ok = true });
        });

        group.MapPut("/{id:int}", (int id, VehiculoEditarDto dto, VehiculosService vehiculos) =>
        {
            vehiculos.Editar(id, dto);
            return Results.Ok(new { ok = true, mensaje = "Vehículo actualizado" });
        });

        group.MapGet("/buscar",
        (string? placa, int? empresaId, int? activo, VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.Buscar(placa, empresaId, activo));
        });

        group.MapGet("/presentes", (VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.ListarPresentes());
        });

        group.MapPost("/presentes/limpiar",
        (LimpiarVehiculosPresentesRequest request, VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.LimpiarPresentes(request.Usuario, request.Motivo));
        });

        group.MapGet("/combo", (VehiculosService vehiculos) =>
        {
            return Results.Ok(vehiculos.ListarCombo());
        });
    }
}
