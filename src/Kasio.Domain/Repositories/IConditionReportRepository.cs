using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface IConditionReportRepository
{
    Task AddAsync(ConditionReport report, CancellationToken cancellationToken = default);

    Task<ConditionReport?> GetByIdForTenantAsync(
        ConditionReportId id, TenantId tenantId, CancellationToken cancellationToken = default);

    Task<ConditionReport?> GetByIdForRenterAsync(
        ConditionReportId id, UserId renterId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConditionReport>> GetForLeaseForTenantAsync(
        LeaseId leaseId, TenantId tenantId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConditionReport>> GetForLeaseForRenterAsync(
        LeaseId leaseId, UserId renterId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        LeaseId leaseId, ConditionReportType type, CancellationToken cancellationToken = default);
}
