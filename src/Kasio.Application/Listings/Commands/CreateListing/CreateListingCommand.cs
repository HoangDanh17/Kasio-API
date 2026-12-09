using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.CreateListing;

public sealed record CreateListingCommand(
    Guid RoomId,
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    bool AddressHidden,
    IReadOnlyList<string>? Amenities,
    IReadOnlyList<ListingPhotoRequest> Photos,
    Guid ActorUserId) : ICommand<ListingResponse>;
