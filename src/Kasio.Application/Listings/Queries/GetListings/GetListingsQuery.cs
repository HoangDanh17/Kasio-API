using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;

namespace Kasio.Application.Listings.Queries.GetListings;

public sealed record GetListingsQuery(
    Guid ActorUserId,
    ListingStatus? Status,
    string? Search,
    Guid? RoomId,
    int Page,
    int PageSize) : IQuery<PagedResponse<ListingResponse>>;
