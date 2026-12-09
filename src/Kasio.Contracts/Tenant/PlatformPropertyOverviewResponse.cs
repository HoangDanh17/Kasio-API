#pragma warning disable MA0048
namespace Kasio.Contracts.Tenant;

public sealed record PlatformPropertyOverviewResponse(
    Guid PropertyId,
    Guid TenantId,
    string TenantName,
    string TenantStatus,
    PlatformPropertyPersonResponse? Owner,
    IReadOnlyList<PlatformPropertyPersonResponse> Representatives,
    string Name,
    string Address,
    string Province,
    string Ward,
    string Status,
    IReadOnlyList<string> Amenities,
    string? Rules,
    string? Notes,
    IReadOnlyList<PlatformPropertyRoomResponse> Rooms,
    int RoomCount,
    int OccupiedRoomCount,
    DateTime UpdatedAt);

public sealed record PlatformPropertyPersonResponse(
    Guid UserId,
    string FullName,
    string Email,
    string PhoneNumber);

public sealed record PlatformPropertyRoomResponse(
    Guid RoomId,
    string Code,
    string Status,
    long Rent,
    long Deposit,
    decimal Area);
