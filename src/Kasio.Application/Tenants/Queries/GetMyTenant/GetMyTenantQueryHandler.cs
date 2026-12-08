using ErrorOr;
using Kasio.Application.Tenants;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tenants.Queries.GetMyTenant;

public sealed class GetMyTenantQueryHandler(
    IUserRepository userRepository,
    ITenantRepository tenantRepository)
    : IRequestHandler<GetMyTenantQuery, ErrorOr<TenantResponse>>
{
    public async Task<ErrorOr<TenantResponse>> Handle(
        GetMyTenantQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var tenant = await tenantRepository.GetByIdAsync(tenantId, cancellationToken);

        if (tenant is null)
            return TenantErrors.NotFound;

        return TenantMapping.ToResponse(tenant);
    }
}
