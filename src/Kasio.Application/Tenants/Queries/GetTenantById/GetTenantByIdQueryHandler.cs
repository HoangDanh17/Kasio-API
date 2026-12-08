using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Tenants;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Tenants;
using MediatR;

namespace Kasio.Application.Tenants.Queries.GetTenantById;

public sealed class GetTenantByIdQueryHandler(IPlatformTenantReader reader)
    : IRequestHandler<GetTenantByIdQuery, ErrorOr<PlatformTenantDetailResponse>>
{
    public async Task<ErrorOr<PlatformTenantDetailResponse>> Handle(
        GetTenantByIdQuery request, CancellationToken cancellationToken)
    {
        var detail = await reader.GetDetailAsync(request.Id, cancellationToken);

        if (detail is null)
            return TenantErrors.NotFound;

        return TenantMapping.ToDetailResponse(detail);
    }
}
