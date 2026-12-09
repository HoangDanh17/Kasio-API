namespace Kasio.Contracts.Listing;

public sealed record ViewingRequestResponse(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    string SeekerName,
    string SeekerPhone,
    string? Message,
    DateTime? DesiredAt,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);
