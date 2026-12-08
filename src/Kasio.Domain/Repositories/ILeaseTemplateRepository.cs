using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface ILeaseTemplateRepository
{
    Task AddAsync(LeaseTemplate template, CancellationToken cancellationToken = default);
    Task<LeaseTemplate?> GetByIdAsync(LeaseTemplateId id, CancellationToken cancellationToken = default);
    Task<int> GetMaxVersionAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        CancellationToken cancellationToken = default);
    Task<LeaseTemplate?> GetPublishedByCodeAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        CancellationToken cancellationToken = default);
    Task ArchivePublishedAsync(
        LeaseTemplateScope scope, TenantId? tenantId, string code,
        UserId archivedBy, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaseTemplate>> GetListAsync(
        LeaseTemplateScope scope, TenantId? tenantId, CancellationToken cancellationToken = default);
}
