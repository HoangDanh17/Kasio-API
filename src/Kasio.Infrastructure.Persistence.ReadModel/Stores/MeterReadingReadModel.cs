using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;
using Kasio.Infrastructure.Persistence.ReadModel.Mapping;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel.Stores;

public sealed class MeterReadingReadModel : IMeterReadingReadModel
{
    private const string CollectionName = "meter_readings";

    private static readonly SortDefinition<MeterReadingMongoDocument> Sort =
        Builders<MeterReadingMongoDocument>.Sort
            .Descending(document => document.PeriodYear)
            .Descending(document => document.PeriodMonth)
            .Descending(document => document.CreatedAt);

    private readonly IMongoCollection<MeterReadingMongoDocument> _collection;
    private readonly Lazy<Task> _indexes;

    public MeterReadingReadModel(IMongoDatabase database, ILogger<MeterReadingReadModel> logger)
    {
        _collection = database.GetCollection<MeterReadingMongoDocument>(CollectionName);
        _indexes = new Lazy<Task>(() => EnsureIndexesAsync(logger));
    }

    public async Task UpsertAsync(
        MeterReadingReadDocument document, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        await _collection.ReplaceOneAsync(
            Builders<MeterReadingMongoDocument>.Filter.Eq(item => item.Id, document.Id),
            MeterReadingDocumentMapping.ToDocument(document),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<MeterReadingResponse> Items, int Total)> GetPageForTenantAsync(
        Guid tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = Builders<MeterReadingMongoDocument>.Filter.Eq(item => item.TenantId, tenantId);
        filter = ApplyCommon(filter, status, year, month);

        if (roomId is { } targetRoomId)
            filter &= Builders<MeterReadingMongoDocument>.Filter.Eq(item => item.RoomId, targetRoomId);

        return await ReadPageAsync(filter, page, pageSize, cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<MeterReadingResponse> Items, int Total)> GetPageForRenterAsync(
        Guid renterId, MeterReadingStatus? status,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = Builders<MeterReadingMongoDocument>.Filter.Eq(
            item => item.RepresentativeUserId, renterId);
        filter = ApplyCommon(filter, status, year, month);

        return await ReadPageAsync(filter, page, pageSize, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(IReadOnlyList<MeterReadingResponse> Items, int Total)> ReadPageAsync(
        FilterDefinition<MeterReadingMongoDocument> filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var total = (int)await _collection
            .CountDocumentsAsync(filter, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var documents = await _collection
            .Find(filter)
            .Sort(Sort)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return (documents.Select(MeterReadingDocumentMapping.ToResponse).ToList(), total);
    }

    private static FilterDefinition<MeterReadingMongoDocument> ApplyCommon(
        FilterDefinition<MeterReadingMongoDocument> filter,
        MeterReadingStatus? status,
        int? year,
        int? month)
    {
        if (status is { } value)
            filter &= Builders<MeterReadingMongoDocument>.Filter.Eq(
                item => item.Status, value.ToString());

        if (month is { } periodMonth)
            filter &= Builders<MeterReadingMongoDocument>.Filter.Eq(
                item => item.PeriodMonth, periodMonth);

        if (year is { } periodYear)
            filter &= Builders<MeterReadingMongoDocument>.Filter.Eq(
                item => item.PeriodYear, periodYear);

        return filter;
    }

    private async Task EnsureIndexesAsync(ILogger logger)
    {
        try
        {
            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<MeterReadingMongoDocument>(
                    Builders<MeterReadingMongoDocument>.IndexKeys
                        .Ascending(item => item.TenantId)
                        .Descending(item => item.PeriodYear)
                        .Descending(item => item.PeriodMonth)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<MeterReadingMongoDocument>(
                    Builders<MeterReadingMongoDocument>.IndexKeys
                        .Ascending(item => item.RepresentativeUserId)
                        .Descending(item => item.PeriodYear)
                        .Descending(item => item.PeriodMonth)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<MeterReadingMongoDocument>(
                    Builders<MeterReadingMongoDocument>.IndexKeys
                        .Ascending(item => item.LeaseId)
                        .Ascending(item => item.PeriodYear)
                        .Ascending(item => item.PeriodMonth)))
                .ConfigureAwait(false);
        }
        catch (MongoException exception)
        {
            logger.LogWarning(exception, "Không tạo được index read model chỉ số điện/nước.");
        }
    }
}
