using Kasio.Domain.Common;

namespace Kasio.Domain.Tenants.Events;

public sealed record class TenantStatusChangedDomainEvent
    (TenantId Id, string Status, string? Reason, DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => TenantEventTypes.TenantStatusChanged;
}
