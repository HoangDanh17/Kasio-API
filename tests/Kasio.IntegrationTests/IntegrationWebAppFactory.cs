using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Kasio.IntegrationTests;

/// <summary>
/// Khởi động API thật với PostgreSQL/Mongo/Redis/RabbitMQ local nhưng dùng database test riêng.
/// Hangfire tắt để tránh job nền; CAP vẫn chạy để projection/audit có dữ liệu.
/// </summary>
public sealed class IntegrationWebAppFactory : WebApplicationFactory<Program>
{
    private const string AdminEmail = "admin-it@kasio.local";
    private const string AdminPassword = "Admin123!";

    private readonly string _databaseName = CreateDatabase();
    private readonly string _mongoDatabase = "kasio_it_" + Guid.NewGuid().ToString("N");
    private readonly Dictionary<string, string?> _previousEnvironment = new(StringComparer.Ordinal);
    private bool _disposed;

    public IntegrationWebAppFactory()
    {
        SetEnvironment("ASPNETCORE_ENVIRONMENT", "Development");
        SetEnvironment(
            "ConnectionStrings__WriteDb",
            $"Host=localhost;Port=5432;Database={_databaseName};Username=postgres");
        SetEnvironment("ConnectionStrings__Redis", "localhost:6380,abortConnect=false");
        SetEnvironment("Mongo__ConnectionString", "mongodb://localhost:27017");
        SetEnvironment("Mongo__Database", _mongoDatabase);
        SetEnvironment("RabbitMQ__HostName", "localhost");
        SetEnvironment("RabbitMQ__Port", "5672");
        SetEnvironment("RabbitMQ__UserName", "kasio");
        SetEnvironment("RabbitMQ__Password", "kasio");
        SetEnvironment("Jwt__Secret", "integration-test-signing-key-32-chars-min");
        SetEnvironment("LoginProtection__HashSecret", "integration-test-hmac-secret-32-chars-min");
        SetEnvironment("LoginProtection__RateLimitEnabled", "false");
        SetEnvironment("SeedAdmin__Email", AdminEmail);
        SetEnvironment("SeedAdmin__Password", AdminPassword);
        SetEnvironment("Database__MigrateOnStartup", "true");
        SetEnvironment("Hangfire__Enabled", "false");
        SetEnvironment("Cap__EnableDashboard", "false");
        SetEnvironment("Storage__LocalPath", Path.Combine(Path.GetTempPath(), "kasio-it-storage"));
        SetEnvironment("Smtp__Host", "127.0.0.1");
        SetEnvironment("Smtp__Port", "1025");
        SetEnvironment("Smtp__From", "no-reply@kasio.local");
        SetEnvironment("Smtp__EnableSsl", "false");
        SetEnvironment("Lease__FrontendBaseUrl", "http://localhost:3000");
    }

    private void SetEnvironment(string key, string value)
    {
        _previousEnvironment[key] = Environment.GetEnvironmentVariable(key);
        Environment.SetEnvironmentVariable(key, value);
    }

    public string DatabaseName => _databaseName;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ConnectionStrings:WriteDb"] =
                    $"Host=localhost;Port=5432;Database={_databaseName};Username=postgres",
                ["ConnectionStrings:Redis"] = "localhost:6380,abortConnect=false",
                ["Mongo:ConnectionString"] = "mongodb://localhost:27017",
                ["Mongo:Database"] = _mongoDatabase,
                ["RabbitMQ:HostName"] = "localhost",
                ["RabbitMQ:Port"] = "5672",
                ["RabbitMQ:UserName"] = "kasio",
                ["RabbitMQ:Password"] = "kasio",
                ["Jwt:Secret"] = "integration-test-signing-key-32-chars-min",
                ["LoginProtection:HashSecret"] = "integration-test-hmac-secret-32-chars-min",
                ["LoginProtection:RateLimitEnabled"] = "false",
                ["SeedAdmin:Email"] = AdminEmail,
                ["SeedAdmin:Password"] = AdminPassword,
                ["Database:MigrateOnStartup"] = "true",
                ["Hangfire:Enabled"] = "false",
                ["Cap:EnableDashboard"] = "false",
                ["Serilog:MinimumLevel:Override:Microsoft.AspNetCore.Authentication"] = "Debug",
                ["Storage:LocalPath"] = Path.Combine(Path.GetTempPath(), "kasio-it-storage"),
            });
        });
    }

    public static string AdminTestEmail => AdminEmail;
    public static string AdminTestPassword => AdminPassword;

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (_disposed)
            return;

        _disposed = true;

        foreach (var item in _previousEnvironment)
            Environment.SetEnvironmentVariable(item.Key, item.Value);

        DropDatabase(_databaseName);
    }

    private static string CreateDatabase()
    {
        var name = "kasio_it_" + Guid.NewGuid().ToString("N");

        using var connection = new NpgsqlConnection(
            "Host=localhost;Port=5432;Database=postgres;Username=postgres");
        connection.Open();

        using var command = new NpgsqlCommand($"CREATE DATABASE \"{name}\"", connection);
        command.ExecuteNonQuery();

        return name;
    }

    private static void DropDatabase(string name)
    {
        using var connection = new NpgsqlConnection(
            "Host=localhost;Port=5432;Database=postgres;Username=postgres");
        connection.Open();

        using var command = new NpgsqlCommand(
            $"DROP DATABASE IF EXISTS \"{name}\" WITH (FORCE)", connection);
        command.ExecuteNonQuery();
    }
}
