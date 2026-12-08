using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms.Events;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Rooms;

/// <summary>Phòng thuộc một Property. Mã phòng unique trong Property.</summary>
public sealed class Room : AggregateRoot<RoomId>
{
    public TenantId TenantId { get; private set; }
    public PropertyId PropertyId { get; private set; }
    public string Code { get; private set; } = null!;
    public decimal Area { get; private set; }
    public long Rent { get; private set; }
    public long Deposit { get; private set; }
    public IReadOnlyList<RoomAmenity> Amenities { get; private set; } = [];
    public IReadOnlyList<string> Images { get; private set; } = [];
    public RoomStatus Status { get; private set; } = RoomStatus.Vacant;
    public int Version { get; private set; } = 1;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Room() { }

    private Room(
        RoomId id,
        TenantId tenantId,
        PropertyId propertyId,
        string code,
        decimal area,
        long rent,
        long deposit,
        IReadOnlyList<RoomAmenity> amenities,
        IReadOnlyList<string> images,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        PropertyId = propertyId;
        Code = code;
        Area = area;
        Rent = rent;
        Deposit = deposit;
        Amenities = amenities;
        Images = images;
        Status = RoomStatus.Vacant;
        Version = 1;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Room> Create(
        TenantId tenantId,
        PropertyId propertyId,
        string code,
        decimal area,
        long rent,
        long deposit,
        IEnumerable<RoomAmenity>? amenities = null,
        IEnumerable<string>? images = null)
    {
        if (tenantId.Value == Guid.Empty)
            return RoomErrors.InvalidTenant;

        if (propertyId.Value == Guid.Empty)
            return RoomErrors.InvalidProperty;

        var validated = Validate(code, area, rent, deposit);

        if (validated.IsError)
            return validated.Errors;

        var now = DateTime.UtcNow;

        var room = new Room(
            RoomId.New(),
            tenantId,
            propertyId,
            code.Trim(),
            area,
            rent,
            deposit,
            NormalizeAmenities(amenities),
            NormalizeImages(images),
            now);

        room.RaiseDomainEvent(new RoomCreatedDomainEvent(
            room.Id,
            room.TenantId,
            room.PropertyId,
            room.Code,
            room.Area,
            room.Rent,
            room.Deposit,
            room.Amenities,
            room.Status.ToString(),
            room.CreatedAt,
            DateTime.UtcNow));

        return room;
    }

    public ErrorOr<Success> Update(
        string code,
        decimal area,
        long rent,
        long deposit,
        IEnumerable<RoomAmenity>? amenities,
        RoomStatus status,
        IEnumerable<string>? images = null)
    {
        var validated = Validate(code, area, rent, deposit);

        if (validated.IsError)
            return validated.Errors;

        if (status != Status && !CanTransition(Status, status))
            return RoomErrors.InvalidStatusTransition;

        Code = code.Trim();
        Area = area;
        Rent = rent;
        Deposit = deposit;
        Amenities = NormalizeAmenities(amenities);
        Images = NormalizeImages(images);
        Status = status;
        Touch();

        RaiseDomainEvent(new RoomUpdatedDomainEvent(
            Id,
            TenantId,
            PropertyId,
            Code,
            Area,
            Rent,
            Deposit,
            Amenities,
            Status.ToString(),
            Version,
            UpdatedAt,
            DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> ChangeStatus(RoomStatus status)
    {
        if (status == Status)
            return Result.Success;

        if (!CanTransition(Status, status))
            return RoomErrors.InvalidStatusTransition;

        Status = status;
        Touch();

        RaiseDomainEvent(new RoomStatusChangedDomainEvent(
            Id, TenantId, PropertyId, Status.ToString(), Version, DateTime.UtcNow));

        return Result.Success;
    }

    private static ErrorOr<Success> Validate(string code, decimal area, long rent, long deposit)
    {
        if (string.IsNullOrWhiteSpace(code))
            return RoomErrors.InvalidCode;

        if (code.Trim().Length > 50)
            return RoomErrors.InvalidCode;

        if (area <= 0 || area >= 1_000_000)
            return RoomErrors.InvalidArea;

        if (rent < 0)
            return RoomErrors.InvalidRent;

        if (deposit < 0)
            return RoomErrors.InvalidDeposit;

        return Result.Success;
    }

    private static bool CanTransition(RoomStatus from, RoomStatus to) =>
        (from, to) switch
        {
            (RoomStatus.Vacant, RoomStatus.Reserved) => true,
            (RoomStatus.Vacant, RoomStatus.Occupied) => true,
            (RoomStatus.Vacant, RoomStatus.Maintenance) => true,
            (RoomStatus.Reserved, RoomStatus.Vacant) => true,
            (RoomStatus.Reserved, RoomStatus.Occupied) => true,
            (RoomStatus.Occupied, RoomStatus.Ending) => true,
            (RoomStatus.Ending, RoomStatus.Vacant) => true,
            (RoomStatus.Maintenance, RoomStatus.Vacant) => true,
            _ => false
        };

    private static IReadOnlyList<string> NormalizeImages(IEnumerable<string>? images) =>
        images?
            .Where(image => !string.IsNullOrWhiteSpace(image))
            .Select(image => image.Trim())
            .Distinct(StringComparer.Ordinal)
            .Take(8)
            .ToList() ?? [];

    private static IReadOnlyList<RoomAmenity> NormalizeAmenities(IEnumerable<RoomAmenity>? amenities) =>
        amenities?
            .Where(amenity => !string.IsNullOrWhiteSpace(amenity.Name))
            .Select(amenity => new RoomAmenity(amenity.Name.Trim(), Math.Max(1, amenity.Quantity)))
            .GroupBy(amenity => amenity.Name, StringComparer.OrdinalIgnoreCase)
            .Select(group => new RoomAmenity(
                group.First().Name,
                Math.Min(999, group.Sum(amenity => amenity.Quantity))))
            .OrderBy(amenity => amenity.Name, StringComparer.Ordinal)
            .ToList() ?? [];

    private void Touch()
    {
        Version++;
        UpdatedAt = DateTime.UtcNow;
    }
}
