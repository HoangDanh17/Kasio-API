using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using MediatR;

namespace Kasio.Application.LeaseTemplates.Queries.GetAvailableLeaseTemplates;

public sealed class GetAvailableLeaseTemplatesQueryHandler(
    LeaseAccess leaseAccess,
    ILeaseTemplateRepository templateRepository)
    : IRequestHandler<GetAvailableLeaseTemplatesQuery, ErrorOr<IReadOnlyList<LeaseTemplateResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<LeaseTemplateResponse>>> Handle(
        GetAvailableLeaseTemplatesQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var system = await templateRepository.GetListAsync(
            LeaseTemplateScope.System, tenantId: null, cancellationToken);

        var tenant = await templateRepository.GetListAsync(
            LeaseTemplateScope.Tenant, access.Value.TenantId, cancellationToken);

        var available = system
            .Concat(tenant)
            .Where(template => template.Status == LeaseTemplateStatus.Published)
            .OrderBy(template => template.Scope)
            .ThenBy(template => template.Code, StringComparer.Ordinal)
            .Select(LeaseMapping.ToResponse)
            .ToList();

        return available;
    }
}
