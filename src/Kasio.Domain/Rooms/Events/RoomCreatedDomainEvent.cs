using Kasio.Domain.Common;
using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Rooms.Events;

public sealed record class RoomCreatedDomainEvent
    (RoomId Id,
     TenantId TenantId,
     PropertyId PropertyId,
     string Code,
     decimal Area,
     long Rent,
     long Deposit,
     IReadOnlyList<RoomAmenity> Amenities,
     string Status,
     DateTime CreatedAt,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => RoomEventTypes.RoomCreated;
}
