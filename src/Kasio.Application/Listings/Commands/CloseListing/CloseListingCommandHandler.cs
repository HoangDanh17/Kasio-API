using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.CloseListing;

public sealed class CloseListingCommandHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<CloseListingCommand, ErrorOr<ListingResponse>>
{
    public async Task<ErrorOr<ListingResponse>> Handle(
        CloseListingCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var listing = await listingRepository.GetByIdForTenantAsync(
            new ListingId(request.ListingId), tenantId, cancellationToken);

        if (listing is null)
            return ListingErrors.NotFound;

        var closed = listing.Close();

        if (closed.IsError)
            return closed.Errors;

        return ListingMapping.ToResponse(listing);
    }
}
