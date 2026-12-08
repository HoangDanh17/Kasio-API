using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Tenants;
using Kasio.Contracts.Common;
using Kasio.Contracts.Tenant;
using MediatR;

namespace Kasio.Application.Tenants.Queries.GetPlatformTenants;

public sealed class GetPlatformTenantsQueryHandler(IPlatformTenantReader reader)
    : IRequestHandler<GetPlatformTenantsQuery, ErrorOr<PagedResponse<PlatformTenantResponse>>>
{
    public async Task<ErrorOr<PagedResponse<PlatformTenantResponse>>> Handle(
        GetPlatformTenantsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 10 : request.PageSize, 1, 100);

        var (rows, total) = await reader.GetAsync(
            request.Search,
            request.Status,
            request.HasOwner,
            request.CreatedFrom,
            request.CreatedTo,
            page,
            pageSize,
            cancellationToken);

        return new PagedResponse<PlatformTenantResponse>(
            page, pageSize, total, rows.Select(TenantMapping.ToResponse).ToList());
    }
}
