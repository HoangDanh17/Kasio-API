using Kasio.Domain.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Listings.Events;

public sealed record class ListingApprovedDomainEvent(
    ListingId Id,
    TenantId TenantId,
    RoomId RoomId,
    int RevisionNo,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ListingEventTypes.Approved;
}
