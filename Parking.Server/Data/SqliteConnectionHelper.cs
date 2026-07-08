namespace Parking.Server.Data;

public static class SqliteConnectionHelper
{
    public static string BuildConnectionString(string dbPath)
        => $"Data Source={dbPath};Mode=ReadWriteCreate;Cache=Shared;Pooling=True;Default Timeout=30;Foreign Keys=True";
}
