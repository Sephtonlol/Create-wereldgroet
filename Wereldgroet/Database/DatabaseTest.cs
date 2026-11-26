using Microsoft.Data.Sqlite;

namespace Wereldgroet.Database;

public class DatabaseTest
{
    public static void TestConnection()
    {
        Console.WriteLine("Databaseverbinding testen...");

        try
        {
            using var connection = new DatabaseManager().GetConnection();

            connection.Open();

            Console.WriteLine("Databaseverbinding succesvol!");
            Console.WriteLine($"SQLite-versie: {connection.ServerVersion}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Databaseverbinding mislukt!");
            Console.WriteLine($"Foutmelding: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Druk op een toets om verder te gaan...");
        Console.ReadKey();
    }
}