using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseRenewedDomainEvent
    (LeaseId Id,
     TenantId TenantId,
     DateOnly EndDate,
     long Rent,
     int RevisionNo,
     string Reason,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseEventTypes.Renewed;
}
