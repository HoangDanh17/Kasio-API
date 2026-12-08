using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseCancelledDomainEvent
    (LeaseId Id, TenantId TenantId, string Reason, DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseEventTypes.Cancelled;
}
