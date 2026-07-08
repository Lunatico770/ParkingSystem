using Parking.Server.Models;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class UsuariosEndpoints
{
    public static void MapUsuariosEndpoints(this WebApplication app)
    {
        app.MapGet("/admin/usuarios", (UsuariosService usuarios) =>
        {
            return Results.Ok(usuarios.Listar());
        });

        app.MapPost("/admin/usuarios", (UsuarioCrearDto dto, UsuariosService usuarios) =>
        {
            var error = usuarios.Crear(dto);
            return error == null
                ? Results.Ok("Usuario creado correctamente")
                : Results.BadRequest(error);
        });

        app.MapPut("/admin/usuarios/{id:int}/estado",
        (int id, EstadoDto dto, UsuariosService usuarios) =>
        {
            usuarios.CambiarEstado(id, dto.Activo);
            return Results.Ok(new { ok = true, mensaje = "Estado actualizado" });
        });

        app.MapPost("/admin/usuarios/rol/{id}/{rol}",
        (int id, string rol, UsuariosService usuarios) =>
        {
            usuarios.CambiarRol(id, rol);
            return Results.Ok("Rol actualizado");
        });

        app.MapPost("/admin/usuario/cambiar-clave",
        (CambiarClaveRequest req, UsuariosService usuarios) =>
        {
            var error = usuarios.CambiarClave(req);
            return error == null
                ? Results.Ok("Clave actualizada correctamente")
                : Results.BadRequest(error);
        });
    }
}
