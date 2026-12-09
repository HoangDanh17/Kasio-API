using System.Text.RegularExpressions;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;
using Kasio.Infrastructure.Persistence.ReadModel.Mapping;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel.Stores;

public sealed class InvoiceReadModel : IInvoiceReadModel
{
    private const string CollectionName = "invoices";

    private static readonly SortDefinition<InvoiceMongoDocument> Sort =
        Builders<InvoiceMongoDocument>.Sort
            .Descending(document => document.PeriodYear)
            .Descending(document => document.PeriodMonth)
            .Descending(document => document.CreatedAt);

    private readonly IMongoCollection<InvoiceMongoDocument> _collection;
    private readonly Lazy<Task> _indexes;

    public InvoiceReadModel(IMongoDatabase database, ILogger<InvoiceReadModel> logger)
    {
        _collection = database.GetCollection<InvoiceMongoDocument>(CollectionName);
        _indexes = new Lazy<Task>(() => EnsureIndexesAsync(logger));
    }

    public async Task UpsertAsync(
        InvoiceReadDocument document, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        await _collection.ReplaceOneAsync(
            Builders<InvoiceMongoDocument>.Filter.Eq(item => item.Id, document.Id),
            InvoiceDocumentMapping.ToDocument(document),
            new ReplaceOptions { IsUpsert = true },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<InvoiceResponse> Items, int Total)> GetPageForTenantAsync(
        Guid tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = Builders<InvoiceMongoDocument>.Filter.Eq(item => item.TenantId, tenantId);
        filter = ApplyCommon(filter, status, search, month, year);

        if (roomId is { } targetRoomId)
            filter &= Builders<InvoiceMongoDocument>.Filter.Eq(item => item.RoomId, targetRoomId);

        return await ReadPageAsync(filter, page, pageSize, cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<InvoiceResponse> Items, int Total)> GetPageForRenterAsync(
        Guid renterId, InvoiceStatus? status, string? search,
        int? month, int? year, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = Builders<InvoiceMongoDocument>.Filter.Eq(
            item => item.RepresentativeUserId, renterId);
        filter = ApplyCommon(filter, status, search, month, year);

        return await ReadPageAsync(filter, page, pageSize, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<InvoiceRoomResponse>> GetRoomsForTenantAsync(
        Guid tenantId, CancellationToken cancellationToken = default)
    {
        await _indexes.Value.ConfigureAwait(false);

        var filter = Builders<InvoiceMongoDocument>.Filter.Eq(item => item.TenantId, tenantId);
        var projection = Builders<InvoiceMongoDocument>.Projection
            .Include(item => item.RoomId)
            .Include(item => item.RoomCode);

        var rows = await _collection
            .Find(filter)
            .Project<InvoiceRoomDocument>(projection)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows
            .DistinctBy(row => row.RoomId)
            .OrderBy(row => row.RoomCode, StringComparer.Ordinal)
            .Select(row => new InvoiceRoomResponse(row.RoomId, row.RoomCode))
            .ToList();
    }

    private async Task<(IReadOnlyList<InvoiceResponse> Items, int Total)> ReadPageAsync(
        FilterDefinition<InvoiceMongoDocument> filter,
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

        return (documents.Select(InvoiceDocumentMapping.ToResponse).ToList(), total);
    }

    private static FilterDefinition<InvoiceMongoDocument> ApplyCommon(
        FilterDefinition<InvoiceMongoDocument> filter,
        InvoiceStatus? status,
        string? search,
        int? month,
        int? year)
    {
        if (status is { } value)
            filter &= Builders<InvoiceMongoDocument>.Filter.Eq(item => item.Status, value.ToString());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
            filter &= Builders<InvoiceMongoDocument>.Filter.Or(
                Builders<InvoiceMongoDocument>.Filter.Regex(item => item.RoomCode, pattern),
                Builders<InvoiceMongoDocument>.Filter.Regex(item => item.RenterFullName, pattern));
        }

        if (month is { } periodMonth)
            filter &= Builders<InvoiceMongoDocument>.Filter.Eq(item => item.PeriodMonth, periodMonth);

        if (year is { } periodYear)
            filter &= Builders<InvoiceMongoDocument>.Filter.Eq(item => item.PeriodYear, periodYear);

        return filter;
    }

    private async Task EnsureIndexesAsync(ILogger logger)
    {
        try
        {
            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<InvoiceMongoDocument>(
                    Builders<InvoiceMongoDocument>.IndexKeys
                        .Ascending(item => item.TenantId)
                        .Descending(item => item.PeriodYear)
                        .Descending(item => item.PeriodMonth)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<InvoiceMongoDocument>(
                    Builders<InvoiceMongoDocument>.IndexKeys
                        .Ascending(item => item.RepresentativeUserId)
                        .Descending(item => item.PeriodYear)
                        .Descending(item => item.PeriodMonth)))
                .ConfigureAwait(false);

            await _collection.Indexes.CreateOneAsync(
                new CreateIndexModel<InvoiceMongoDocument>(
                    Builders<InvoiceMongoDocument>.IndexKeys
                        .Ascending(item => item.LeaseId)
                        .Ascending(item => item.PeriodYear)
                        .Ascending(item => item.PeriodMonth)))
                .ConfigureAwait(false);
        }
        catch (MongoException exception)
        {
            logger.LogWarning(exception, "Không tạo được index read model invoice.");
        }
    }
}
