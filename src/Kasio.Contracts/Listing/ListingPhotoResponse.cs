namespace Kasio.Contracts.Listing;

public sealed record ListingPhotoResponse(
    Guid Id, string Url, bool IsCover, int SortOrder);
