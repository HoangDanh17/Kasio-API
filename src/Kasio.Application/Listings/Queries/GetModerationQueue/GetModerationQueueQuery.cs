using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Queries.GetModerationQueue;

public sealed record GetModerationQueueQuery(
    Guid ActorUserId, int Page, int PageSize) : IQuery<PagedResponse<ListingResponse>>;
