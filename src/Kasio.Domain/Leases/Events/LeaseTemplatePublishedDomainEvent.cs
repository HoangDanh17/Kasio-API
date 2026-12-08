using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseTemplatePublishedDomainEvent
    (LeaseTemplateId Id,
     LeaseTemplateScope Scope,
     TenantId? TenantId,
     string Code,
     int Version,
     UserId PublishedBy,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseTemplateEventTypes.Published;
}
