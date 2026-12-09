using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseHandoverRecordedDomainEvent(
    LeaseId Id,
    TenantId TenantId,
    DateTime HandoverAt,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => LeaseEventTypes.HandoverRecorded;
}
