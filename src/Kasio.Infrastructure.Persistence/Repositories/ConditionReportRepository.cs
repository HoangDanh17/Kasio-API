using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class ConditionReportRepository(KasioDbContext dbContext)
    : IConditionReportRepository
{
    public Task AddAsync(ConditionReport report, CancellationToken cancellationToken = default)
    {
        dbContext.ConditionReports.Add(report);
        return Task.CompletedTask;
    }

    public Task<ConditionReport?> GetByIdForTenantAsync(
        ConditionReportId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        Query().FirstOrDefaultAsync(
            report => report.Id == id && report.TenantId == tenantId,
            cancellationToken);

    public async Task<ConditionReport?> GetByIdForRenterAsync(
        ConditionReportId id, UserId renterId, CancellationToken cancellationToken = default)
    {
        var report = await Query()
            .FirstOrDefaultAsync(report => report.Id == id, cancellationToken);

        if (report is null)
            return null;

        var authorized = await dbContext.Leases.AsNoTracking().AnyAsync(
            lease => lease.Id == report.LeaseId && lease.RepresentativeUserId == renterId,
            cancellationToken);

        return authorized ? report : null;
    }

    public async Task<IReadOnlyList<ConditionReport>> GetForLeaseForTenantAsync(
        LeaseId leaseId, TenantId tenantId, CancellationToken cancellationToken = default) =>
        await Query()
            .Where(report => report.LeaseId == leaseId && report.TenantId == tenantId)
            .OrderBy(report => report.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ConditionReport>> GetForLeaseForRenterAsync(
        LeaseId leaseId, UserId renterId, CancellationToken cancellationToken = default) =>
        await (from report in Query()
               join lease in dbContext.Leases.AsNoTracking() on report.LeaseId equals lease.Id
               where report.LeaseId == leaseId && lease.RepresentativeUserId == renterId
               orderby report.CreatedAt
               select report)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(
        LeaseId leaseId, ConditionReportType type, CancellationToken cancellationToken = default) =>
        dbContext.ConditionReports.AsNoTracking().AnyAsync(
            report => report.LeaseId == leaseId && report.Type == type,
            cancellationToken);

    private IQueryable<ConditionReport> Query() =>
        dbContext.ConditionReports
            .AsTracking()
            .Include(report => report.Items)
            .ThenInclude(item => item.Photos)
            .AsSplitQuery();
}
