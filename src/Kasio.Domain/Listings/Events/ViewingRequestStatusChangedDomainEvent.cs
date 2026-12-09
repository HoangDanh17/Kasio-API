using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Listings.Events;

public sealed record class ViewingRequestStatusChangedDomainEvent(
    ViewingRequestId Id,
    TenantId TenantId,
    ListingId ListingId,
    string Status,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ViewingRequestEventTypes.StatusChanged;
}
