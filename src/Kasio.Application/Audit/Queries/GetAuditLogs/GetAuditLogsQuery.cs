#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Audit;
using Kasio.Contracts.Common;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Audit.Queries.GetAuditLogs;

public sealed record GetAuditLogsQuery(
    Guid ActorUserId,
    Guid? ActorUserIdFilter,
    string? Action,
    string? Search,
    DateTime? From,
    DateTime? To,
    int Page,
    int PageSize) : IQuery<PagedResponse<AuditLogResponse>>;

public sealed class GetAuditLogsQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IAuditLogReadModel readModel)
    : IRequestHandler<GetAuditLogsQuery, ErrorOr<PagedResponse<AuditLogResponse>>>
{
    public async Task<ErrorOr<PagedResponse<AuditLogResponse>>> Handle(
        GetAuditLogsQuery request, CancellationToken cancellationToken)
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

        var isAdmin = string.Equals(role.Name, RoleNames.Admin, StringComparison.Ordinal);
        var tenantId = isAdmin ? (Guid?)null : actor.TenantId?.Value;

        if (!isAdmin && tenantId is null)
            return UserErrors.NoTenant;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await readModel.SearchAsync(
            new AuditLogSearchCriteria(
                tenantId,
                request.ActorUserIdFilter,
                request.Action,
                request.Search,
                request.From,
                request.To,
                page,
                pageSize),
            cancellationToken);

        return new PagedResponse<AuditLogResponse>(
            page,
            pageSize,
            total,
            items.Select(item => new AuditLogResponse(
                item.Id,
                item.EventType,
                item.EntityType,
                item.EntityId,
                item.TenantId,
                item.TenantName,
                item.ActorUserId,
                item.ActorName,
                item.ActorRole,
                item.Result,
                item.RecordedAtUtc)).ToList());
    }
}
