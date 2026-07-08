using Parking.Server.Services;
using Parking.Server.Models;

public static class EmpresasEndpoints
{
    public static void MapEmpresasEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/admin/empresas");

        // ✅ Crear empresa (POST con JSON)
        group.MapPost("/", (EmpresaCrearDto dto, EmpresasService empresas) =>
        {
            empresas.Crear(dto.Nombre.Trim());
            return Results.Ok(new { ok = true, mensaje = "Empresa creada" });
        });


        // ✅ Listar todas las empresas
        group.MapGet("/", (EmpresasService empresas) =>
        {
            return Results.Ok(empresas.Listar(false));
        });

        // ✅ Listar solo activas
        group.MapGet("/activas", (EmpresasService empresas) =>
        {
            return Results.Ok(empresas.Listar(true));
        });

        // ✅ Activar / desactivar empresa
        group.MapPut("/{id:int}/estado", (int id, EstadoDto dto, EmpresasService empresas) =>
        {
            empresas.CambiarEstado(id, dto.Activo);

            return Results.Ok(new
            {
                ok = true,
                mensaje = "Estado actualizado"
            });
        });

        // ✅ Editar nombre empresa
        group.MapPut("/{id:int}", (int id, EmpresaEditarDto dto, EmpresasService empresas) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Results.BadRequest(new { ok = false, mensaje = "Nombre inválido" });

            empresas.Editar(id, dto.Nombre.Trim());

            return Results.Ok(new
            {
                ok = true,
                mensaje = "Empresa actualizada"
            });
        });
    }
}
