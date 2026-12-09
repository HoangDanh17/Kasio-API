namespace Kasio.Contracts.Listing;

public sealed record ListingRevisionResponse(
    Guid Id,
    int RevisionNo,
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    bool AddressHidden,
    IReadOnlyList<string> Amenities,
    IReadOnlyList<ListingPhotoResponse> Photos,
    string Status,
    string? RejectReason,
    DateTime CreatedAt);
