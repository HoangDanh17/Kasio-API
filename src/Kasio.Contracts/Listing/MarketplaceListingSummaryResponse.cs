namespace Kasio.Contracts.Listing;

public sealed record MarketplaceListingSummaryResponse(
    Guid Id,
    Guid RoomId,
    string Title,
    long Rent,
    long Deposit,
    decimal Area,
    string PropertyName,
    string Province,
    string Ward,
    string? Address,
    string? CoverPhotoUrl,
    IReadOnlyList<string> Amenities,
    DateTime PublishedAt);
