using Kasio.Domain.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Listings.Events;

public sealed record class ListingCreatedDomainEvent(
    ListingId Id,
    TenantId TenantId,
    RoomId RoomId,
    bool Published,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ListingEventTypes.Created;
}
