using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.LeaseTemplates.Commands.PublishLeaseTemplate;

public sealed class PublishLeaseTemplateCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ILeaseTemplateRepository templateRepository)
    : IRequestHandler<PublishLeaseTemplateCommand, ErrorOr<LeaseTemplateResponse>>
{
    public async Task<ErrorOr<LeaseTemplateResponse>> Handle(
        PublishLeaseTemplateCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var template = await templateRepository.GetByIdAsync(
            new LeaseTemplateId(request.TemplateId), cancellationToken);

        if (template is null)
            return LeaseTemplateErrors.NotFound;

        if (template.Scope == LeaseTemplateScope.System)
        {
            if (!RolePolicy.IsPlatformAdmin(actorRole.Name))
                return UserErrors.NotPlatformAdmin;
        }
        else
        {
            if (!string.Equals(actorRole.Name, RoleNames.Owner, StringComparison.Ordinal))
                return RoleErrors.OwnerOnly;

            if (actor.TenantId != template.TenantId)
                return LeaseTemplateErrors.NotFound;
        }

        if (template.Status == LeaseTemplateStatus.Published)
            return LeaseMapping.ToResponse(template);

        await templateRepository.ArchivePublishedAsync(
            template.Scope, template.TenantId, template.Code, actor.Id, cancellationToken);

        var published = template.Publish(actor.Id);

        if (published.IsError)
            return published.Errors;

        return LeaseMapping.ToResponse(template);
    }
}
