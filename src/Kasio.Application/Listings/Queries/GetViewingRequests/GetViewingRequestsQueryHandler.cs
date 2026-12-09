using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Queries.GetViewingRequests;

public sealed class GetViewingRequestsQueryHandler(
    IUserRepository userRepository,
    IViewingRequestRepository viewingRequestRepository,
    IListingRepository listingRepository)
    : IRequestHandler<GetViewingRequestsQuery, ErrorOr<PagedResponse<ViewingRequestResponse>>>
{
    public async Task<ErrorOr<PagedResponse<ViewingRequestResponse>>> Handle(
        GetViewingRequestsQuery request, CancellationToken cancellationToken)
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

        var requests = await viewingRequestRepository.GetPageForTenantAsync(
            tenantId, request.Status, request.ListingId,
            page, pageSize, cancellationToken);

        var total = await viewingRequestRepository.CountForTenantAsync(
            tenantId, request.Status, request.ListingId, cancellationToken);

        var items = new List<ViewingRequestResponse>(requests.Count);

        foreach (var viewingRequest in requests)
        {
            var listing = await listingRepository.GetByIdForTenantAsync(
                viewingRequest.ListingId, tenantId, cancellationToken);

            var title = listing?.CurrentRevision?.Title
                ?? listing?.PendingRevision?.Title
                ?? "Tin đăng";

            items.Add(ListingMapping.ToResponse(viewingRequest, title));
        }

        return new PagedResponse<ViewingRequestResponse>(page, pageSize, total, items);
    }
}
