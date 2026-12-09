using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Common.Interfaces;

public interface IListingReadModel
{
    Task UpsertAsync(ListingReadDocument document, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid listingId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<MarketplaceListingSummaryResponse> Items, int Total)> SearchAsync(
        MarketplaceSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<MarketplaceListingDetailResponse?> GetByIdAsync(
        Guid listingId, CancellationToken cancellationToken = default);
}
