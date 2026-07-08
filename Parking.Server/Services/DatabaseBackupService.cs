using Microsoft.Data.Sqlite;
using Parking.Server.Data;

namespace Parking.Server.Services;

public sealed class DatabaseBackupService : BackgroundService
{
    private readonly DbConnectionFactory db;
    private readonly ILogger<DatabaseBackupService> logger;

    public DatabaseBackupService(DbConnectionFactory db, ILogger<DatabaseBackupService> logger)
    {
        this.db = db;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        await CrearBackupSeguro(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(24));
        while (await timer.WaitForNextTickAsync(stoppingToken))
            await CrearBackupSeguro(stoppingToken);
    }

    private Task CrearBackupSeguro(CancellationToken stoppingToken)
    {
        try
        {
            stoppingToken.ThrowIfCancellationRequested();

            string backupDir = Path.Combine(AppContext.BaseDirectory, "Backups");
            Directory.CreateDirectory(backupDir);

            string backupPath = Path.Combine(
                backupDir,
                $"parking_{DateTime.Now:yyyyMMdd_HHmmss}.db");

            using var source = db.CreateConnection();
            using var destination = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(backupPath));

            source.Open();
            destination.Open();
            source.BackupDatabase(destination);

            LimpiarBackupsAntiguos(backupDir, 14);
            logger.LogWarning("Backup de base de datos creado: {BackupPath}", backupPath);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo crear backup de base de datos");
        }

        return Task.CompletedTask;
    }

    private static void LimpiarBackupsAntiguos(string backupDir, int diasRetencion)
    {
        DateTime limite = DateTime.Now.AddDays(-diasRetencion);
        foreach (var file in Directory.GetFiles(backupDir, "parking_*.db"))
        {
            var info = new FileInfo(file);
            if (info.CreationTime < limite)
                info.Delete();
        }
    }
}
