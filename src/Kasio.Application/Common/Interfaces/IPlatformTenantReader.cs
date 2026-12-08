using Kasio.Application.Common.ReadModels;

namespace Kasio.Application.Common.Interfaces;

public interface IPlatformTenantReader
{
    Task<(IReadOnlyList<PlatformTenantRow> Items, int TotalCount)> GetAsync(
        string? search,
        string? status,
        bool? hasOwner,
        DateTime? createdFrom,
        DateTime? createdTo,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PlatformTenantDetailRow?> GetDetailAsync(
        Guid tenantId, CancellationToken cancellationToken = default);
}
