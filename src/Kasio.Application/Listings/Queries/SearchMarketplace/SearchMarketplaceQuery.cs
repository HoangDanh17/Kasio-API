using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Queries.SearchMarketplace;

public sealed record SearchMarketplaceQuery(
    string? Province,
    string? Ward,
    long? MinRent,
    long? MaxRent,
    decimal? MinArea,
    decimal? MaxArea,
    IReadOnlyList<string>? Amenities,
    string? Sort,
    int Page,
    int PageSize) : IQuery<PagedResponse<MarketplaceListingSummaryResponse>>;
