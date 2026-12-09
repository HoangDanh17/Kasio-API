using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseEndingSoonDomainEvent(
    LeaseId Id,
    TenantId TenantId,
    DateOnly EndDate,
    int RevisionNo,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => LeaseEventTypes.EndingSoon;
}
