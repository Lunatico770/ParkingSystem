using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class TagsAdminEndpoints
{
    public static void MapTagsAdminEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/admin/tags");

        group.MapGet("/", (TagsService tags) =>
        {
            return Results.Ok(tags.Listar());
        });
    }
}
