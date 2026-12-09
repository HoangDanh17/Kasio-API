using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Listings.Commands.CreateListing;

public sealed class CreateListingCommandHandler(
    IUserRepository userRepository,
    ITenantRepository tenantRepository,
    IRoomRepository roomRepository,
    IPropertyRepository propertyRepository,
    IListingRepository listingRepository)
    : IRequestHandler<CreateListingCommand, ErrorOr<ListingResponse>>
{
    public async Task<ErrorOr<ListingResponse>> Handle(
        CreateListingCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var room = await roomRepository.GetByIdForTenantAsync(
            new RoomId(request.RoomId), tenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (room.Status != RoomStatus.Vacant)
            return ListingErrors.RoomNotVacant;

        var property = await propertyRepository.GetByIdForTenantAsync(
            room.PropertyId, tenantId, cancellationToken);

        if (property is null)
            return ListingErrors.InvalidProperty;

        if (await listingRepository.ExistsActiveForRoomAsync(room.Id, cancellationToken))
            return ListingErrors.AlreadyExists;

        var tenant = await tenantRepository.GetByIdAsync(tenantId, cancellationToken);

        if (tenant is null)
            return ListingErrors.InvalidTenant;

        var content = ToContent(request);
        var photos = ToPhotos(request);

        var created = Listing.Create(
            tenantId,
            room.Id,
            property.Id,
            actor.Id,
            tenant.AutoApprove,
            content,
            photos);

        if (created.IsError)
            return created.Errors;

        await listingRepository.AddAsync(created.Value, cancellationToken);

        return ListingMapping.ToResponse(created.Value);
    }

    private static ListingContent ToContent(CreateListingCommand request) => new(
        request.Title,
        request.Description,
        request.Rent,
        request.Deposit,
        request.Area,
        request.AddressHidden,
        request.Amenities?.ToList() ?? []);

    private static List<ListingPhotoInput> ToPhotos(CreateListingCommand request) =>
        request.Photos
            .Select(photo => new ListingPhotoInput(photo.Url, photo.IsCover))
            .ToList();
}
