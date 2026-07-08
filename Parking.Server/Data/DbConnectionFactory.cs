using Microsoft.Data.Sqlite;

namespace Parking.Server.Data;

public sealed class DbConnectionFactory
{
    private readonly string dbPath;

    public DbConnectionFactory(string dbPath)
    {
        this.dbPath = dbPath;
    }

    public string DbPath => dbPath;

    public SqliteConnection CreateConnection()
        => new(SqliteConnectionHelper.BuildConnectionString(dbPath));
}
