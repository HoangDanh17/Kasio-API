using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class MeterReadingRepository(KasioDbContext dbContext) : IMeterReadingRepository
{
    public Task AddAsync(MeterReading reading, CancellationToken cancellationToken = default)
    {
        dbContext.MeterReadings.Add(reading);
        return Task.CompletedTask;
    }

    public Task<MeterReading?> GetByIdAsync(
        MeterReadingId id, CancellationToken cancellationToken = default) =>
        dbContext.MeterReadings.FirstOrDefaultAsync(
            reading => reading.Id == id, cancellationToken);

    public Task<MeterReading?> GetByIdForTenantAsync(
        MeterReadingId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        dbContext.MeterReadings.FirstOrDefaultAsync(
            reading => reading.Id == id && reading.TenantId == tenantId, cancellationToken);

    public Task<MeterReading?> GetByIdForRenterAsync(
        MeterReadingId id, UserId renterId, CancellationToken cancellationToken = default) =>
        (from reading in dbContext.MeterReadings
         join lease in dbContext.Leases on reading.LeaseId equals lease.Id
         where reading.Id == id && lease.RepresentativeUserId == renterId
         select reading)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<MeterReading?> GetLatestForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default) =>
        dbContext.MeterReadings.AsNoTracking()
            .Where(reading => reading.LeaseId == leaseId)
            .OrderByDescending(reading => reading.PeriodYear)
            .ThenByDescending(reading => reading.PeriodMonth)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsForPeriodAsync(
        LeaseId leaseId, int year, int month, CancellationToken cancellationToken = default) =>
        dbContext.MeterReadings.AsNoTracking().AnyAsync(
            reading => reading.LeaseId == leaseId
                && reading.PeriodYear == year
                && reading.PeriodMonth == month,
            cancellationToken);

    public async Task<IReadOnlyList<MeterReading>> GetPageForTenantAsync(
        TenantId tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = FilterTenant(tenantId, status, roomId, year, month);

        return await query
            .OrderByDescending(reading => reading.PeriodYear)
            .ThenByDescending(reading => reading.PeriodMonth)
            .ThenByDescending(reading => reading.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, roomId, year, month).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<MeterReading>> GetPageForRenterAsync(
        UserId renterId, MeterReadingStatus? status,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = FilterRenter(renterId, status, year, month);

        return await query
            .OrderByDescending(reading => reading.PeriodYear)
            .ThenByDescending(reading => reading.PeriodMonth)
            .ThenByDescending(reading => reading.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForRenterAsync(
        UserId renterId, MeterReadingStatus? status,
        int? year, int? month, CancellationToken cancellationToken = default) =>
        FilterRenter(renterId, status, year, month).CountAsync(cancellationToken);

    private IQueryable<MeterReading> FilterTenant(
        TenantId tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month)
    {
        var query = dbContext.MeterReadings.AsNoTracking()
            .Where(reading => reading.TenantId == tenantId);

        if (status is { } value)
            query = query.Where(reading => reading.Status == value);

        if (year is { } periodYear)
            query = query.Where(reading => reading.PeriodYear == periodYear);

        if (month is { } periodMonth)
            query = query.Where(reading => reading.PeriodMonth == periodMonth);

        if (roomId is { } targetRoomId)
        {
            var room = new RoomId(targetRoomId);
            query = query.Where(reading => reading.RoomId == room);
        }

        return query;
    }

    private IQueryable<MeterReading> FilterRenter(
        UserId renterId, MeterReadingStatus? status, int? year, int? month)
    {
        var query =
            from reading in dbContext.MeterReadings.AsNoTracking()
            join lease in dbContext.Leases.AsNoTracking() on reading.LeaseId equals lease.Id
            where lease.RepresentativeUserId == renterId
            select reading;

        if (status is { } value)
            query = query.Where(reading => reading.Status == value);

        if (year is { } periodYear)
            query = query.Where(reading => reading.PeriodYear == periodYear);

        if (month is { } periodMonth)
            query = query.Where(reading => reading.PeriodMonth == periodMonth);

        return query;
    }
}
