using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.RejectListing;

public sealed class RejectListingCommandHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<RejectListingCommand, ErrorOr<ListingResponse>>
{
    public async Task<ErrorOr<ListingResponse>> Handle(
        RejectListingCommand request, CancellationToken cancellationToken)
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

        var rejected = listing.Reject(actor.Id, request.Reason);

        if (rejected.IsError)
            return rejected.Errors;

        return ListingMapping.ToResponse(listing);
    }
}
