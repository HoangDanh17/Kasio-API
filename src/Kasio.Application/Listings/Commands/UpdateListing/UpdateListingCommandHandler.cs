using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.UpdateListing;

public sealed class UpdateListingCommandHandler(
    IUserRepository userRepository,
    IListingRepository listingRepository)
    : IRequestHandler<UpdateListingCommand, ErrorOr<ListingResponse>>
{
    public async Task<ErrorOr<ListingResponse>> Handle(
        UpdateListingCommand request, CancellationToken cancellationToken)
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

        var content = new ListingContent(
            request.Title,
            request.Description,
            request.Rent,
            request.Deposit,
            request.Area,
            request.AddressHidden,
            request.Amenities?.ToList() ?? []);

        var photos = request.Photos
            .Select(photo => new ListingPhotoInput(photo.Url, photo.IsCover))
            .ToList();

        var updated = listing.UpdateContent(content, photos);

        if (updated.IsError)
            return updated.Errors;

        return ListingMapping.ToResponse(listing);
    }
}
