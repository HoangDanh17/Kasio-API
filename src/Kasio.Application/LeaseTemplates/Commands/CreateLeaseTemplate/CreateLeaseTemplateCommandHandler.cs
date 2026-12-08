using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.LeaseTemplates.Commands.CreateLeaseTemplate;

public sealed class CreateLeaseTemplateCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ILeaseTemplateRepository templateRepository)
    : IRequestHandler<CreateLeaseTemplateCommand, ErrorOr<LeaseTemplateResponse>>
{
    public async Task<ErrorOr<LeaseTemplateResponse>> Handle(
        CreateLeaseTemplateCommand request, CancellationToken cancellationToken)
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

        var version = await templateRepository.GetMaxVersionAsync(
            request.Scope, tenantId, request.Code, cancellationToken) + 1;

        var created = LeaseTemplate.Create(
            request.Scope,
            tenantId,
            request.Code,
            request.Name,
            request.Body,
            actor.Id,
            version);

        if (created.IsError)
            return created.Errors;

        await templateRepository.AddAsync(created.Value, cancellationToken);

        return LeaseMapping.ToResponse(created.Value);
    }
}
