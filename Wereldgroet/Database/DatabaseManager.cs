using Microsoft.Data.Sqlite;

namespace Wereldgroet.Database;

public class DatabaseManager
{
    private readonly string _connectionString;

    public DatabaseManager()
    {
        string databasePath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../wereldgroet.db"
            )
        );

        Console.WriteLine($"Database locatie: {databasePath}");

        _connectionString = $"Data Source={databasePath}";
    }

    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(_connectionString);
    }
}