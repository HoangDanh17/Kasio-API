using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Queries.GetListings;

public sealed class GetListingsQueryHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<GetListingsQuery, ErrorOr<PagedResponse<ListingResponse>>>
{
    public async Task<ErrorOr<PagedResponse<ListingResponse>>> Handle(
        GetListingsQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var listings = await listingRepository.GetPageForTenantAsync(
            tenantId, request.Status, request.Search, request.RoomId,
            page, pageSize, cancellationToken);

        var total = await listingRepository.CountForTenantAsync(
            tenantId, request.Status, request.Search, request.RoomId, cancellationToken);

        return new PagedResponse<ListingResponse>(
            page, pageSize, total, listings.Select(ListingMapping.ToResponse).ToList());
    }
}
