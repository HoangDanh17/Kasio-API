using Xunit;

namespace Kasio.IntegrationTests;

/// <summary>
/// Chỉ chạy khi có hạ tầng local: <c>docker compose up -d --wait</c> và
/// <c>KASIO_INTEGRATION=1 dotnet test tests/Kasio.IntegrationTests</c>.
/// </summary>
public sealed class IntegrationFactAttribute : FactAttribute
{
    public IntegrationFactAttribute()
    {
        if (!string.Equals(
                Environment.GetEnvironmentVariable("KASIO_INTEGRATION"),
                "1",
                StringComparison.Ordinal))
        {
            Skip = "Set KASIO_INTEGRATION=1 and start docker compose (Postgres/Mongo/Redis/RabbitMQ).";
        }
    }
}
