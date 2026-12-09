#pragma warning disable MA0048
namespace Kasio.Application.Common.ReadModels;

/// <summary>
/// Bản chiếu tổng hợp cho trang chi tiết cơ sở: cơ sở + tenant + chủ sở hữu +
/// người đại diện + phòng, để admin đọc một lần thay vì ghép nhiều query.
/// </summary>
public sealed record PropertyOverviewReadDocument(
    Guid PropertyId,
    Guid TenantId,
    string TenantName,
    string TenantStatus,
    PropertyPersonRead? Owner,
    IReadOnlyList<PropertyPersonRead> Representatives,
    string Name,
    string Address,
    string Province,
    string Ward,
    string Status,
    IReadOnlyList<string> Amenities,
    string? Rules,
    string? Notes,
    IReadOnlyList<PropertyRoomRead> Rooms,
    int RoomCount,
    int OccupiedRoomCount,
    DateTime UpdatedAt);

public sealed record PropertyPersonRead(
    Guid UserId,
    string FullName,
    string Email,
    string PhoneNumber);

public sealed record PropertyRoomRead(
    Guid RoomId,
    string Code,
    string Status,
    long Rent,
    long Deposit,
    decimal Area);
