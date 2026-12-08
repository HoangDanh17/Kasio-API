using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class LeaseTemplateRepository(KasioDbContext dbContext) : ILeaseTemplateRepository
{
    public Task AddAsync(LeaseTemplate template, CancellationToken cancellationToken = default)
    {
        dbContext.LeaseTemplates.Add(template);
        return Task.CompletedTask;
    }

    public Task<LeaseTemplate?> GetByIdAsync(
        LeaseTemplateId id, CancellationToken cancellationToken = default) =>
        dbContext.LeaseTemplates.FirstOrDefaultAsync(template => template.Id == id, cancellationToken);

    public async Task<int> GetMaxVersionAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim();

        var max = await dbContext.LeaseTemplates
            .AsNoTracking()
            .Where(template => template.Scope == scope
                && template.TenantId == tenantId
                && template.Code == normalizedCode)
            .Select(template => (int?)template.Version)
            .MaxAsync(cancellationToken);

        return max ?? 0;
    }

    public Task<LeaseTemplate?> GetPublishedByCodeAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim();

        return dbContext.LeaseTemplates
            .FirstOrDefaultAsync(
                template => template.Scope == scope
                    && template.TenantId == tenantId
                    && template.Code == normalizedCode
                    && template.Status == LeaseTemplateStatus.Published,
                cancellationToken);
    }

    public async Task ArchivePublishedAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        UserId archivedBy, CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim();
        var archivedAt = DateTime.UtcNow;

        await dbContext.LeaseTemplates
            .Where(template => template.Scope == scope
                && template.TenantId == tenantId
                && template.Code == normalizedCode
                && template.Status == LeaseTemplateStatus.Published)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(template => template.Status, LeaseTemplateStatus.Archived)
                .SetProperty(template => template.ArchivedAt, archivedAt),
                cancellationToken);
    }

    public async Task<IReadOnlyList<LeaseTemplate>> GetListAsync(
        LeaseTemplateScope scope, TenantId? tenantId, CancellationToken cancellationToken = default)
    {
        return await dbContext.LeaseTemplates
            .AsNoTracking()
            .Where(template => template.Scope == scope && template.TenantId == tenantId)
            .OrderBy(template => template.Code)
            .ThenByDescending(template => template.Version)
            .ToListAsync(cancellationToken);
    }
}
