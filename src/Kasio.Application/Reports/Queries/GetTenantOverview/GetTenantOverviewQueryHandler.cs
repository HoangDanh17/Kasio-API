#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Report;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Reports.Queries.GetTenantOverview;

public sealed record GetTenantOverviewQuery(Guid ActorUserId) : IQuery<TenantOverviewResponse>;

public sealed class GetTenantOverviewQueryHandler(
    IUserRepository userRepository,
    IReportReader reportReader)
    : IRequestHandler<GetTenantOverviewQuery, ErrorOr<TenantOverviewResponse>>
{
    public async Task<ErrorOr<TenantOverviewResponse>> Handle(
        GetTenantOverviewQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        return await reportReader.GetTenantOverviewAsync(tenantId, cancellationToken);
    }
}
