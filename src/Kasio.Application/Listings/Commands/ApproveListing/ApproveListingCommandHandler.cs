using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.ApproveListing;

public sealed class ApproveListingCommandHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<ApproveListingCommand, ErrorOr<ListingResponse>>
{
    public async Task<ErrorOr<ListingResponse>> Handle(
        ApproveListingCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var listing = await listingRepository.GetByIdAsync(
            new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
            return ListingErrors.NotFound;

        var approved = listing.Approve(actor.Id);

        if (approved.IsError)
            return approved.Errors;

        return ListingMapping.ToResponse(listing);
    }
}
