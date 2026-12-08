using Kasio.Domain.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseCreatedDomainEvent
    (LeaseId Id,
     TenantId TenantId,
     RoomId RoomId,
     string RenterEmail,
     DateOnly StartDate,
     DateOnly EndDate,
     long Rent,
     long Deposit,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseEventTypes.Created;
}
