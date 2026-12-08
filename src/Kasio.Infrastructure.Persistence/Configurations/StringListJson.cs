using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Kasio.Infrastructure.Persistence.Configurations;

/// <summary>Chuyển List&lt;string&gt; sang jsonb và so sánh đúng cho EF change tracking.</summary>
internal static class StringListJson
{
    public static readonly ValueConverter<IReadOnlyList<string>, string> Converter = new(
        value => ToJson(value),
        value => FromJson(value));

    public static readonly ValueComparer<IReadOnlyList<string>> Comparer = new(
        (left, right) => Equal(left, right),
        list => Hash(list),
        list => Snapshot(list));

    private static string ToJson(IReadOnlyList<string> value) => JsonSerializer.Serialize(value);

    private static IReadOnlyList<string> FromJson(string value) =>
        JsonSerializer.Deserialize<List<string>>(value) ?? new List<string>();

    private static bool Equal(IReadOnlyList<string>? left, IReadOnlyList<string>? right) =>
        (left ?? Array.Empty<string>()).SequenceEqual(
            right ?? Array.Empty<string>(), StringComparer.Ordinal);

    private static int Hash(IReadOnlyList<string>? list) =>
        (list ?? Array.Empty<string>()).Aggregate(0, (hash, item) =>
            HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item)));

    private static IReadOnlyList<string> Snapshot(IReadOnlyList<string>? list) =>
        list?.ToList() ?? new List<string>();
}
