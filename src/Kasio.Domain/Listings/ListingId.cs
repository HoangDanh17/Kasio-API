namespace Kasio.Domain.Listings;

public readonly record struct ListingId(Guid Value)
{
    public static ListingId New() => new(Guid.NewGuid());
}
