namespace Kasio.Application.Common.ReadModels;

public sealed record PlatformTenantPropertyRow(
    Guid Id,
    string Name,
    string Address,
    string Province,
    string Ward,
    string Status,
    IReadOnlyList<string> Amenities,
    string? Rules,
    string? Notes,
    int RoomCount,
    int OccupiedRoomCount);
