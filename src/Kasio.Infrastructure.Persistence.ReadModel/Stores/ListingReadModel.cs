using System.Text.RegularExpressions;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Listing;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;
using Kasio.Infrastructure.Persistence.ReadModel.Mapping;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel.Stores;

public sealed class ListingReadModel : IListingReadModel
{
    private const string CollectionName = "listings";

    private readonly IMongoCollection<ListingMongoDocument> _collection;
    private readonly Lazy<Task> _indexes;

    public ListingReadModel(IMongoDatabase database, ILogger<ListingReadModel> logger)
    {
        _collection = database.GetCollection<ListingMongoDocument>(CollectionName);
        _indexes = new Lazy<Task>(() => EnsureIndexesAsync(logger));
    }

    public async Task UpsertAsync(
        ListingReadDocument document, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        await _collection.ReplaceOneAsync(
            Builders<ListingMongoDocument>.Filter.Eq(item => item.Id, document.Id),
            ListingDocumentMapping.ToDocument(document),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);
        await _collection.DeleteOneAsync(
            Builders<ListingMongoDocument>.Filter.Eq(item => item.Id, listingId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<MarketplaceListingSummaryResponse> Items, int Total)> SearchAsync(
        MarketplaceSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = BuildFilter(criteria);
        var sort = BuildSort(criteria.Sort);
        var total = (int)await _collection
            .CountDocumentsAsync(filter, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var documents = await _collection
            .Find(filter)
            .Sort(sort)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return (documents.Select(ListingDocumentMapping.ToSummary).ToList(), total);
    }

    public async Task<MarketplaceListingDetailResponse?> GetByIdAsync(
        Guid listingId, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var document = await _collection
            .Find(Builders<ListingMongoDocument>.Filter.Eq(item => item.Id, listingId))
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return document is null ? null : ListingDocumentMapping.ToDetail(document);
    }

    private static FilterDefinition<ListingMongoDocument> BuildFilter(
        MarketplaceSearchCriteria criteria)
    {
        var filter = Builders<ListingMongoDocument>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(criteria.Province))
            filter &= Builders<ListingMongoDocument>.Filter.Regex(
                item => item.Province, ExactRegex(criteria.Province));

        if (!string.IsNullOrWhiteSpace(criteria.Ward))
            filter &= Builders<ListingMongoDocument>.Filter.Regex(
                item => item.Ward, ExactRegex(criteria.Ward));

        if (criteria.MinRent is { } minRent)
            filter &= Builders<ListingMongoDocument>.Filter.Gte(item => item.Rent, minRent);

        if (criteria.MaxRent is { } maxRent)
            filter &= Builders<ListingMongoDocument>.Filter.Lte(item => item.Rent, maxRent);

        if (criteria.MinArea is { } minArea)
            filter &= Builders<ListingMongoDocument>.Filter.Gte(item => item.Area, minArea);

        if (criteria.MaxArea is { } maxArea)
            filter &= Builders<ListingMongoDocument>.Filter.Lte(item => item.Area, maxArea);

        if (criteria.Amenities is { Count: > 0 } amenities)
            filter &= Builders<ListingMongoDocument>.Filter.All(
                item => item.Amenities, amenities);

        return filter;
    }

    private static SortDefinition<ListingMongoDocument> BuildSort(string? sort) =>
        sort switch
        {
            "price_asc" => Builders<ListingMongoDocument>.Sort.Ascending(item => item.Rent),
            "price_desc" => Builders<ListingMongoDocument>.Sort.Descending(item => item.Rent),
            "area_desc" => Builders<ListingMongoDocument>.Sort.Descending(item => item.Area),
            _ => Builders<ListingMongoDocument>.Sort.Descending(item => item.PublishedAt)
        };

    private static BsonRegularExpression ExactRegex(string value) =>
        new("^" + Regex.Escape(value.Trim()) + "$", "i");

    private async Task EnsureIndexesAsync(ILogger logger)
    {
        try
        {
            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<ListingMongoDocument>(
                    Builders<ListingMongoDocument>.IndexKeys
                        .Ascending(item => item.Province)
                        .Ascending(item => item.Ward)
                        .Descending(item => item.PublishedAt)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<ListingMongoDocument>(
                    Builders<ListingMongoDocument>.IndexKeys
                        .Ascending(item => item.Rent)
                        .Ascending(item => item.Area)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<ListingMongoDocument>(
                    Builders<ListingMongoDocument>.IndexKeys
                        .Descending(item => item.PublishedAt)))
                .ConfigureAwait(false);
        }
        catch (MongoException exception)
        {
            logger.LogWarning(exception, "Không tạo được index read model tin đăng.");
        }
    }
}
