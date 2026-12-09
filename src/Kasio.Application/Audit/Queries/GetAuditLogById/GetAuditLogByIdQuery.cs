#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Audit;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Audit.Queries.GetAuditLogById;

public sealed record GetAuditLogByIdQuery(Guid AuditLogId, Guid ActorUserId)
    : IQuery<AuditLogResponse>;

public sealed class GetAuditLogByIdQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IAuditLogReadModel readModel)
    : IRequestHandler<GetAuditLogByIdQuery, ErrorOr<AuditLogResponse>>
{
    public async Task<ErrorOr<AuditLogResponse>> Handle(
        GetAuditLogByIdQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var role = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        var log = await readModel.GetByIdAsync(request.AuditLogId, cancellationToken);

        if (log is null)
            return Error.NotFound("AuditLog.NotFound", "Không tìm thấy bản ghi audit.");

        var isAdmin = string.Equals(role.Name, RoleNames.Admin, StringComparison.Ordinal);

        if (!isAdmin && (actor.TenantId is null || log.TenantId is null || log.TenantId.Value != actor.TenantId.Value.Value))
            return Error.NotFound("AuditLog.NotFound", "Không tìm thấy bản ghi audit.");

        return new AuditLogResponse(
            log.Id,
            log.EventType,
            log.EntityType,
            log.EntityId,
            log.TenantId,
            log.TenantName,
            log.ActorUserId,
            log.ActorName,
            log.ActorRole,
            log.Result,
            log.RecordedAtUtc);
    }
}
