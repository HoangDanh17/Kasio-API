using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;

namespace Kasio.Application.Listings.Queries.GetViewingRequests;

public sealed record GetViewingRequestsQuery(
    Guid ActorUserId,
    ViewingRequestStatus? Status,
    Guid? ListingId,
    int Page,
    int PageSize) : IQuery<PagedResponse<ViewingRequestResponse>>;
