using Kasio.Domain.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseActivatedDomainEvent
    (LeaseId Id,
     TenantId TenantId,
     RoomId RoomId,
     UserId RepresentativeUserId,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseEventTypes.Activated;
}
