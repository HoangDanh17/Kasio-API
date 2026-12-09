using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using MediatR;

namespace Kasio.Application.Listings.Queries.GetMarketplaceListing;

public sealed class GetMarketplaceListingQueryHandler(IListingReadModel readModel)
    : IRequestHandler<GetMarketplaceListingQuery, ErrorOr<MarketplaceListingDetailResponse>>
{
    public async Task<ErrorOr<MarketplaceListingDetailResponse>> Handle(
        GetMarketplaceListingQuery request, CancellationToken cancellationToken)
    {
        var listing = await readModel.GetByIdAsync(request.ListingId, cancellationToken);

        return listing is null ? ListingErrors.NotFound : listing;
    }
}
