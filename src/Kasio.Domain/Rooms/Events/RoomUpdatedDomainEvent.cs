using Kasio.Domain.Common;
using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Rooms.Events;

public sealed record class RoomUpdatedDomainEvent
    (RoomId Id,
     TenantId TenantId,
     PropertyId PropertyId,
     string Code,
     decimal Area,
     long Rent,
     long Deposit,
     IReadOnlyList<RoomAmenity> Amenities,
     string Status,
     int Version,
     DateTime UpdatedAt,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => RoomEventTypes.RoomUpdated;
}
