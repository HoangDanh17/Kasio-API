namespace Kasio.Domain.Listings;

public readonly record struct ViewingRequestId(Guid Value)
{
    public static ViewingRequestId New() => new(Guid.NewGuid());
}
