namespace Kasio.Contracts.Listing;

public sealed record ListingResponse(
    Guid Id,
    Guid TenantId,
    Guid RoomId,
    Guid PropertyId,
    string Status,
    ListingRevisionResponse? Current,
    ListingRevisionResponse? Pending,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? ClosedAt);
