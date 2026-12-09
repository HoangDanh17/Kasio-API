namespace Kasio.Domain.Listings;

/// <summary>Nội dung công khai của một phiên bản tin đăng.</summary>
public sealed record ListingContent(
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    bool AddressHidden,
    IReadOnlyList<string> Amenities);

