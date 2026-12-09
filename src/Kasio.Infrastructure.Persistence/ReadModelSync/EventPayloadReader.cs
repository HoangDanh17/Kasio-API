using System.Globalization;
using System.Text.Json;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>
/// CAP serialize domain event bằng System.Text.Json; tên property có thể là PascalCase
/// hoặc camelCase, và Id là value object nên có thể là object {"Value": "..."}.
/// </summary>
internal static class EventPayloadReader
{
    public static Guid? ReadId(JsonElement content, string propertyName)
    {
        if (content.ValueKind != JsonValueKind.Object)
            return null;

        if (!TryGetProperty(content, propertyName, out var value))
            return null;

        if (value.ValueKind == JsonValueKind.String)
            return ParseGuid(value.GetString());

        if (value.ValueKind == JsonValueKind.Object
            && TryGetProperty(value, "Value", out var nested)
            && nested.ValueKind == JsonValueKind.String)
            return ParseGuid(nested.GetString());

        return null;
    }

    public static DateTime? ReadDateTime(JsonElement content, string propertyName)
    {
        if (content.ValueKind != JsonValueKind.Object
            || !TryGetProperty(content, propertyName, out var value)
            || value.ValueKind != JsonValueKind.String)
            return null;

        if (!DateTime.TryParse(
                value.GetString(),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var parsed))
            return null;

        return parsed.Kind == DateTimeKind.Utc ? parsed : parsed.ToUniversalTime();
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;
}
