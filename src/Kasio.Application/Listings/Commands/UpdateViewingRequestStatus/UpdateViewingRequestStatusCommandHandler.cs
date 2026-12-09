using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.UpdateViewingRequestStatus;

public sealed class UpdateViewingRequestStatusCommandHandler(
    IUserRepository userRepository,
    IViewingRequestRepository viewingRequestRepository,
    IListingRepository listingRepository)
    : IRequestHandler<UpdateViewingRequestStatusCommand, ErrorOr<ViewingRequestResponse>>
{
    public async Task<ErrorOr<ViewingRequestResponse>> Handle(
        UpdateViewingRequestStatusCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var viewingRequest = await viewingRequestRepository.GetByIdForTenantAsync(
            new ViewingRequestId(request.ViewingRequestId), tenantId, cancellationToken);

        if (viewingRequest is null)
            return ViewingRequestErrors.NotFound;

        if (!Enum.TryParse<ViewingRequestStatus>(request.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
            return ViewingRequestErrors.InvalidStatusTransition;

        var changed = viewingRequest.ChangeStatus(status, actor.Id);

        if (changed.IsError)
            return changed.Errors;

        var listing = await listingRepository.GetByIdForTenantAsync(
            viewingRequest.ListingId, tenantId, cancellationToken);

        var title = listing?.CurrentRevision?.Title ?? listing?.PendingRevision?.Title ?? "Tin đăng";

        return ListingMapping.ToResponse(viewingRequest, title);
    }
}
