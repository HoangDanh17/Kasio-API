using Kasio.Domain.Common;

namespace Kasio.Domain.Tenants.Events;

public sealed record class TenantCreatedDomainEvent
    (TenantId Id, string Name, DateTime CreatedAt, DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => TenantEventTypes.TenantCreated;
}
