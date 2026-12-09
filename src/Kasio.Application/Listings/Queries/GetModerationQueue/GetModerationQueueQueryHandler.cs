using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Queries.GetModerationQueue;

public sealed class GetModerationQueueQueryHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<GetModerationQueueQuery, ErrorOr<PagedResponse<ListingResponse>>>
{
    public async Task<ErrorOr<PagedResponse<ListingResponse>>> Handle(
        GetModerationQueueQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var listings = await listingRepository.GetModerationQueueAsync(
            page, pageSize, cancellationToken);

        var total = await listingRepository.CountModerationQueueAsync(cancellationToken);

        return new PagedResponse<ListingResponse>(
            page, pageSize, total, listings.Select(ListingMapping.ToResponse).ToList());
    }
}
