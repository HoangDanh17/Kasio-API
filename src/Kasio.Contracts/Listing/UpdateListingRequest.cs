namespace Kasio.Contracts.Listing;

public sealed record UpdateListingRequest(
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    bool AddressHidden,
    IReadOnlyList<string>? Amenities,
    IReadOnlyList<ListingPhotoRequest> Photos);
