using Kasio.Domain.Common;

namespace Kasio.Domain.Tenants.Events;

public sealed record class TenantAutoApproveChangedDomainEvent
    (TenantId Id, bool AutoApprove, DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => TenantEventTypes.TenantAutoApproveChanged;
}
