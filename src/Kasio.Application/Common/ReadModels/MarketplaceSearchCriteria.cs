namespace Kasio.Application.Common.ReadModels;

public sealed record MarketplaceSearchCriteria(
    string? Province,
    string? Ward,
    long? MinRent,
    long? MaxRent,
    decimal? MinArea,
    decimal? MaxArea,
    IReadOnlyList<string>? Amenities,
    string? Sort,
    int Page,
    int PageSize);
