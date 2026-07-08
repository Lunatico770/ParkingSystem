
using Parking.Server.Endpoints;
using Parking.Server.Services;
using Parking.Server.Data;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
builder.Logging.AddFilter("UnifiedTagReaderService", LogLevel.Warning);
builder.Logging.AddFilter("Parking.Server", LogLevel.Warning);

// DB
string dbPath = Path.Combine(AppContext.BaseDirectory, "Data", "parking.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
DatabaseInitializer.Initialize(dbPath);

// Servicios
builder.Services.AddSingleton(new DbConnectionFactory(dbPath));
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<EmpresasService>();
builder.Services.AddSingleton<UsuariosService>();
builder.Services.AddSingleton<VehiculosService>();
builder.Services.AddSingleton<TagsService>();
builder.Services.AddSingleton<SistemaService>();
builder.Services.AddSingleton<ParkingEngine>(provider =>
{
    return new ParkingEngine(dbPath);
});
builder.Services.AddSingleton<PagosService>();
builder.Services.AddSingleton<ReportesService>();
builder.Services.AddSingleton<RegularizacionService>();
builder.Services.AddSingleton<CajaService>();
builder.Services.AddSingleton<ConductoresService>();
builder.Services.AddSingleton<AuditoriaService>();
builder.Services.AddSingleton<TorniquetesService>();

builder.Services.AddSingleton<UnifiedTagReaderService>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<UnifiedTagReaderService>());
builder.Services.AddHostedService<DatabaseBackupService>();

// URL servidor
builder.WebHost.UseUrls("http://0.0.0.0:5000");

var app = builder.Build();

// Endpoints
app.MapHealthEndpoints();
app.MapAuthEndpoints();
app.MapLectoresEndpoints();
app.MapOperarioEndpoints();
app.MapUsuariosEndpoints();
app.MapEmpresasEndpoints();
app.MapVehiculosEndpoints();
app.MapConductoresEndpoints();
app.MapPagosEndpoints();
app.MapTagsAdminEndpoints();
app.MapTagEndpoints();
app.MapAdminEndpoints();
app.MapTorniquetesEndpoints();

app.MapGet("/debug/routes", (IEnumerable<EndpointDataSource> sources) =>
{
    return sources
        .SelectMany(s => s.Endpoints)
        .Select(e => e.DisplayName);
});

app.Run();

