using Microsoft.Extensions.Configuration;

namespace ado.net.console.employees.Configs;

public class ConfigurationProgram
{
    private readonly string _connectionString;

    public ConfigurationProgram()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();
        _connectionString = config["ConnectionString"];
    }

    public string GetConnectionString() => _connectionString;
}