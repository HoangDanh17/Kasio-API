using System.Text.Json;
using Kasio.Domain.Rooms;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Kasio.Infrastructure.Persistence.Configurations;

/// <summary>Chuyển danh sách vật dụng phòng (tên + số lượng) sang jsonb.</summary>
internal static class RoomAmenityListJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
    };

    public static readonly ValueConverter<IReadOnlyList<RoomAmenity>, string> Converter = new(
        value => ToJson(value),
        value => FromJson(value));

    public static readonly ValueComparer<IReadOnlyList<RoomAmenity>> Comparer = new(
        (left, right) => Equal(left, right),
        list => Hash(list),
        list => Snapshot(list));

    private static string ToJson(IReadOnlyList<RoomAmenity> value) =>
        JsonSerializer.Serialize(value, Options);

    private static IReadOnlyList<RoomAmenity> FromJson(string value) =>
        JsonSerializer.Deserialize<List<RoomAmenity>>(value, Options) ?? new List<RoomAmenity>();

    private static bool Equal(IReadOnlyList<RoomAmenity>? left, IReadOnlyList<RoomAmenity>? right) =>
        (left ?? Array.Empty<RoomAmenity>()).SequenceEqual(
            right ?? Array.Empty<RoomAmenity>());

    private static int Hash(IReadOnlyList<RoomAmenity>? list) =>
        (list ?? Array.Empty<RoomAmenity>()).Aggregate(0, (hash, item) =>
            HashCode.Combine(hash, item.Name, item.Quantity));

    private static IReadOnlyList<RoomAmenity> Snapshot(IReadOnlyList<RoomAmenity>? list) =>
        list?.ToList() ?? new List<RoomAmenity>();
}
