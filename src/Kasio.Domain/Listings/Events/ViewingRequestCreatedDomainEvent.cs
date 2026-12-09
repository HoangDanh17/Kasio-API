using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Listings.Events;

public sealed record class ViewingRequestCreatedDomainEvent(
    ViewingRequestId Id,
    TenantId TenantId,
    ListingId ListingId,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ViewingRequestEventTypes.Created;
}
