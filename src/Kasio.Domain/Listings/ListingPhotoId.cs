namespace Kasio.Domain.Listings;

public readonly record struct ListingPhotoId(Guid Value)
{
    public static ListingPhotoId New() => new(Guid.NewGuid());
}
