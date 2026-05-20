using Microsoft.Data.Sqlite;

namespace SolarTracker.Tests.IntegrationTests.Common;

public sealed class TemporarySqliteDatabase : IAsyncDisposable
{
    private readonly string databasePath;

    public TemporarySqliteDatabase()
    {
        databasePath = Path.Combine(Path.GetTempPath(), $"solartracker-tests-{Guid.NewGuid():N}.db");
    }

    public string ConnectionString => $"Data Source={databasePath}";

    public void DeleteDatabaseFile()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(databasePath))
            File.Delete(databasePath);
    }

    public ValueTask DisposeAsync()
    {
        DeleteDatabaseFile();
        return ValueTask.CompletedTask;
    }
}
