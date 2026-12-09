using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.Listings;
using Kasio.Infrastructure.Persistence;
using Kasio.Infrastructure.Persistence.ReadModelSync;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Api.ReadModel;

/// <summary>
/// Lệnh rebuild read model từ PostgreSQL: <c>dotnet run -- --rebuild-read-model</c>.
/// Chạy tuần tự để dễ theo dõi; projection thông thường vẫn chạy song song qua CAP.
/// </summary>
public sealed class ReadModelRebuilder(
    KasioDbContext dbContext,
    IInvoiceReadModel invoiceReadModel,
    IMeterReadingReadModel meterReadingReadModel,
    IListingReadModel listingReadModel,
    PropertyOverviewProjector propertyOverviewProjector,
    AuditLogProjector auditLogProjector,
    ILogger<ReadModelRebuilder> logger)
{
    public async Task RebuildAsync(CancellationToken cancellationToken = default)
    {
        var representatives = await dbContext.Leases
            .AsNoTracking()
            .Select(lease => new { lease.Id, lease.RepresentativeUserId })
            .ToDictionaryAsync(
                lease => lease.Id,
                lease => lease.RepresentativeUserId,
                cancellationToken)
            .ConfigureAwait(false);

        var invoices = await dbContext.Invoices
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var invoice in invoices)
        {
            var representative = representatives.GetValueOrDefault(invoice.LeaseId);

            await invoiceReadModel.UpsertAsync(
                InvoiceReadDocument.From(invoice, representative?.Value),
                cancellationToken).ConfigureAwait(false);
        }

        var readings = await dbContext.MeterReadings
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var reading in readings)
        {
            var representative = representatives.GetValueOrDefault(reading.LeaseId);

            await meterReadingReadModel.UpsertAsync(
                MeterReadingReadDocument.From(reading, representative?.Value),
                cancellationToken).ConfigureAwait(false);
        }

        var listings = await RebuildListingsAsync(cancellationToken).ConfigureAwait(false);
        await propertyOverviewProjector.RebuildAllAsync(cancellationToken).ConfigureAwait(false);
        await auditLogProjector.RebuildAllAsync(cancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Rebuild read model xong: {Invoices} hóa đơn, {Readings} chỉ số, {Listings} tin đăng, property overview.",
            invoices.Count, readings.Count, listings);
    }

    private async Task<int> RebuildListingsAsync(CancellationToken cancellationToken)
    {
        var listings = await dbContext.Listings
            .AsNoTracking()
            .Include(listing => listing.Revisions)
            .ThenInclude(revision => revision.Photos)
            .AsSplitQuery()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var rooms = (await dbContext.Rooms.AsNoTracking()
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false))
            .ToDictionary(room => room.Id);

        var properties = (await dbContext.Properties.AsNoTracking()
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false))
            .ToDictionary(property => property.Id);

        var count = 0;

        foreach (var listing in listings)
        {
            if (listing.Status == ListingStatus.Closed || listing.CurrentRevision is null)
            {
                await listingReadModel.DeleteAsync(listing.Id.Value, cancellationToken)
                    .ConfigureAwait(false);
                continue;
            }

            if (!rooms.TryGetValue(listing.RoomId, out var room)
                || !properties.TryGetValue(listing.PropertyId, out var property))
                continue;

            await listingReadModel.UpsertAsync(
                ListingReadDocument.From(
                    listing, listing.CurrentRevision, property, room),
                cancellationToken).ConfigureAwait(false);

            count++;
        }

        return count;
    }
}
