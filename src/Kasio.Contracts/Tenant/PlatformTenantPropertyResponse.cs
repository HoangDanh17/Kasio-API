namespace Kasio.Contracts.Tenant;

public sealed record PlatformTenantPropertyResponse(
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
