namespace Kasio.Contracts.Listing;

public sealed record MarketplaceListingDetailResponse(
    Guid Id,
    Guid RoomId,
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    string PropertyName,
    string Province,
    string Ward,
    string? Address,
    bool AddressHidden,
    IReadOnlyList<string> Amenities,
    IReadOnlyList<string> Photos,
    DateTime PublishedAt);
