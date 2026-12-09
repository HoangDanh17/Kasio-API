namespace Kasio.Domain.Listings;

public readonly record struct ListingRevisionId(Guid Value)
{
    public static ListingRevisionId New() => new(Guid.NewGuid());
}
