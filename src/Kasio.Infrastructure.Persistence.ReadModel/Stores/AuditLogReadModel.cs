using System.Text.RegularExpressions;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;
using Kasio.Infrastructure.Persistence.ReadModel.Mapping;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel.Stores;

public sealed class AuditLogReadModel : IAuditLogReadModel
{
    private const string CollectionName = "audit-logs";

    private readonly IMongoCollection<AuditLogMongoDocument> _collection;
    private readonly Lazy<Task> _indexes;

    public AuditLogReadModel(IMongoDatabase database, ILogger<AuditLogReadModel> logger)
    {
        _collection = database.GetCollection<AuditLogMongoDocument>(CollectionName);
        _indexes = new Lazy<Task>(() => EnsureIndexesAsync(logger));
    }

    public async Task UpsertAsync(
        AuditLogReadDocument document, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        await _collection.ReplaceOneAsync(
            Builders<AuditLogMongoDocument>.Filter.Eq(item => item.Id, document.Id),
            AuditLogDocumentMapping.ToDocument(document),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<AuditLogReadDocument> Items, int TotalCount)> SearchAsync(
        AuditLogSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = BuildFilter(criteria);
        var total = (int)await _collection
            .CountDocumentsAsync(filter, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var documents = await _collection
            .Find(filter)
            .Sort(Builders<AuditLogMongoDocument>.Sort.Descending(item => item.RecordedAtUtc))
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return (
            documents.Select(AuditLogDocumentMapping.ToReadDocument).ToList(),
            total);
    }

    public async Task<AuditLogReadDocument?> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var document = await _collection
            .Find(Builders<AuditLogMongoDocument>.Filter.Eq(item => item.Id, id))
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return document is null ? null : AuditLogDocumentMapping.ToReadDocument(document);
    }

    private static FilterDefinition<AuditLogMongoDocument> BuildFilter(
        AuditLogSearchCriteria criteria)
    {
        var filter = Builders<AuditLogMongoDocument>.Filter.Empty;

        if (criteria.TenantId is { } tenantId)
            filter &= Builders<AuditLogMongoDocument>.Filter.Eq(item => item.TenantId, tenantId);

        if (criteria.ActorUserId is { } actorUserId)
            filter &= Builders<AuditLogMongoDocument>.Filter.Eq(item => item.ActorUserId, actorUserId);

        if (!string.IsNullOrWhiteSpace(criteria.Action))
            filter &= Builders<AuditLogMongoDocument>.Filter.Regex(
                item => item.EventType, ContainsRegex(criteria.Action));

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var search = ContainsRegex(criteria.Search);
            filter &= Builders<AuditLogMongoDocument>.Filter.Or(
                Builders<AuditLogMongoDocument>.Filter.Regex(item => item.EventType, search),
                Builders<AuditLogMongoDocument>.Filter.Regex(item => item.EntityId, search),
                Builders<AuditLogMongoDocument>.Filter.Regex(item => item.ActorName, search),
                Builders<AuditLogMongoDocument>.Filter.Regex(item => item.TenantName, search));
        }

        if (criteria.From is { } from)
            filter &= Builders<AuditLogMongoDocument>.Filter.Gte(
                item => item.RecordedAtUtc, from);

        if (criteria.To is { } to)
            filter &= Builders<AuditLogMongoDocument>.Filter.Lte(
                item => item.RecordedAtUtc, to);

        return filter;
    }

    private static BsonRegularExpression ContainsRegex(string value) =>
        new(Regex.Escape(value.Trim()), "i");

    private async Task EnsureIndexesAsync(ILogger logger)
    {
        try
        {
            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<AuditLogMongoDocument>(
                    Builders<AuditLogMongoDocument>.IndexKeys
                        .Ascending(item => item.TenantId)
                        .Descending(item => item.RecordedAtUtc)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<AuditLogMongoDocument>(
                    Builders<AuditLogMongoDocument>.IndexKeys
                        .Ascending(item => item.ActorUserId)
                        .Descending(item => item.RecordedAtUtc)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<AuditLogMongoDocument>(
                    Builders<AuditLogMongoDocument>.IndexKeys
                        .Ascending(item => item.EventType)
                        .Descending(item => item.RecordedAtUtc)))
                .ConfigureAwait(false);
        }
        catch (MongoException exception)
        {
            logger.LogWarning(exception, "Không tạo được index read model audit.");
        }
    }
}
