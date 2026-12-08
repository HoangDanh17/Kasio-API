using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseTerminatedDomainEvent
    (LeaseId Id, TenantId TenantId, string Reason, int RevisionNo, DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseEventTypes.Terminated;
}
