using Npgsql;

namespace WebApplication1;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration config)
    {
        // 🔥 Pobranie connection stringa z appsettings.json
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new Exception("Brak connection stringa 'DefaultConnection' w appsettings.json");
    }

    // 🔥 Tworzy połączenie dla Dappera
    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}
