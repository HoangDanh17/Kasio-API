using Kasio.Domain.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Listings.Events;

public sealed record class ListingClosedDomainEvent(
    ListingId Id,
    TenantId TenantId,
    RoomId RoomId,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ListingEventTypes.Closed;
}
