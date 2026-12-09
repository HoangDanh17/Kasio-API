using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Common;
using Kasio.Contracts.Listing;
using MediatR;

namespace Kasio.Application.Listings.Queries.SearchMarketplace;

public sealed class SearchMarketplaceQueryHandler(IListingReadModel readModel)
    : IRequestHandler<SearchMarketplaceQuery, ErrorOr<PagedResponse<MarketplaceListingSummaryResponse>>>
{
    public async Task<ErrorOr<PagedResponse<MarketplaceListingSummaryResponse>>> Handle(
        SearchMarketplaceQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var criteria = new MarketplaceSearchCriteria(
            request.Province,
            request.Ward,
            request.MinRent,
            request.MaxRent,
            request.MinArea,
            request.MaxArea,
            request.Amenities,
            request.Sort,
            page,
            pageSize);

        var (items, total) = await readModel.SearchAsync(criteria, cancellationToken);

        return new PagedResponse<MarketplaceListingSummaryResponse>(page, pageSize, total, items);
    }
}
