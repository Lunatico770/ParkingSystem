using Parking.Server.Data;
using Parking.Server.Services;

namespace Parking.Server.Endpoints;

public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet("/health", (DbConnectionFactory db, UnifiedTagReaderService reader) =>
        {
            bool dbOk = false;
            string dbMessage = "No verificada";

            try
            {
                using var con = db.CreateConnection();
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT 1;";
                dbOk = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                dbMessage = "OK";
            }
            catch (Exception ex)
            {
                dbMessage = ex.Message;
            }

            var readerStatus = reader.GetServiceStatus();
            bool ok = dbOk && readerStatus.IsRunning;

            return Results.Json(new
            {
                ok,
                fecha = DateTime.Now,
                database = new
                {
                    ok = dbOk,
                    mensaje = dbMessage
                },
                lector = new
                {
                    ok = readerStatus.IsRunning,
                    readerStatus.ControllerIP,
                    readerStatus.TurnstileControllerIP,
                    readerStatus.TotalReads,
                    readerStatus.TurnstileReads,
                    readerStatus.ActiveAssignments,
                    uptime = readerStatus.Uptime.ToString()
                }
            }, statusCode: ok ? 200 : 503);
        });
    }
}
