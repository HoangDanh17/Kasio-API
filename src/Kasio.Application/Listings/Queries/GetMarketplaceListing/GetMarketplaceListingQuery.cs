using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Queries.GetMarketplaceListing;

public sealed record GetMarketplaceListingQuery(
    Guid ListingId) : IQuery<MarketplaceListingDetailResponse>;
