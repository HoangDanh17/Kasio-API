using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.LeaseTemplates.Queries.GetLeaseTemplates;

public sealed class GetLeaseTemplatesQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ILeaseTemplateRepository templateRepository)
    : IRequestHandler<GetLeaseTemplatesQuery, ErrorOr<IReadOnlyList<LeaseTemplateResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<LeaseTemplateResponse>>> Handle(
        GetLeaseTemplatesQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        TenantId? tenantId;

        if (request.Scope == LeaseTemplateScope.System)
        {
            if (!RolePolicy.IsPlatformAdmin(actorRole.Name))
                return UserErrors.NotPlatformAdmin;

            tenantId = null;
        }
        else
        {
            if (!string.Equals(actorRole.Name, RoleNames.Owner, StringComparison.Ordinal))
                return RoleErrors.OwnerOnly;

            if (actor.TenantId is not { } actorTenantId)
                return UserErrors.NoTenant;

            tenantId = actorTenantId;
        }

        var templates = await templateRepository.GetListAsync(
            request.Scope, tenantId, cancellationToken);

        return templates.Select(LeaseMapping.ToResponse).ToList();
    }
}
