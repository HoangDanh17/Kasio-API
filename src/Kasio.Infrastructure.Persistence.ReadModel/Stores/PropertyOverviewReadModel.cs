using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;
using Kasio.Infrastructure.Persistence.ReadModel.Mapping;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel.Stores;

public sealed class PropertyOverviewReadModel : IPropertyOverviewReadModel
{
    private const string CollectionName = "property-overviews";

    private readonly IMongoCollection<PropertyOverviewMongoDocument> _collection;
    private readonly Lazy<Task> _indexes;

    public PropertyOverviewReadModel(
        IMongoDatabase database, ILogger<PropertyOverviewReadModel> logger)
    {
        _collection = database.GetCollection<PropertyOverviewMongoDocument>(CollectionName);
        _indexes = new Lazy<Task>(() => EnsureIndexesAsync(logger));
    }

    public async Task UpsertAsync(
        PropertyOverviewReadDocument document, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        await _collection.ReplaceOneAsync(
            Builders<PropertyOverviewMongoDocument>.Filter.Eq(item => item.Id, document.PropertyId),
            PropertyOverviewDocumentMapping.ToDocument(document),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<PropertyOverviewReadDocument?> GetAsync(
        Guid propertyId, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var document = await _collection
            .Find(Builders<PropertyOverviewMongoDocument>.Filter.Eq(item => item.Id, propertyId))
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return document is null
            ? null
            : PropertyOverviewDocumentMapping.ToReadDocument(document);
    }

    public async Task DeleteAsync(Guid propertyId, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);
        await _collection.DeleteOneAsync(
            Builders<PropertyOverviewMongoDocument>.Filter.Eq(item => item.Id, propertyId),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureIndexesAsync(ILogger logger)
    {
        try
        {
            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<PropertyOverviewMongoDocument>(
                    Builders<PropertyOverviewMongoDocument>.IndexKeys
                        .Ascending(item => item.TenantId)
                        .Ascending(item => item.Name)))
                .ConfigureAwait(false);
        }
        catch (MongoException exception)
        {
            logger.LogWarning(exception, "Không tạo được index read model tổng hợp cơ sở.");
        }
    }
}
