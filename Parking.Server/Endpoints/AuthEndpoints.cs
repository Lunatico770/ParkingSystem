using Parking.Server.Models;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/login",
        (LoginRequest req, AuthService auth) =>
        {
            var result = auth.Login(req);

            return Results.Ok(new
            {
                ok = result.Ok,
                mensaje = result.Mensaje,
                rol = result.Rol
            });
        });
    }
}
