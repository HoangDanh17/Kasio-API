using Kasio.Domain.Common;
using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Rooms.Events;

public sealed record class RoomStatusChangedDomainEvent
    (RoomId Id,
     TenantId TenantId,
     PropertyId PropertyId,
     string Status,
     int Version,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => RoomEventTypes.RoomStatusChanged;
}
