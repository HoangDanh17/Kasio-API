using Kasio.Contracts.Report;
using Kasio.Domain.Tenants;

namespace Kasio.Application.Common.Interfaces;

public interface IReportReader
{
    Task<TenantOverviewResponse> GetTenantOverviewAsync(
        TenantId tenantId, CancellationToken cancellationToken = default);
}
