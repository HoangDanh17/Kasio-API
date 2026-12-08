using ErrorOr;
using Kasio.Application.Properties;
using Kasio.Contracts.Property;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Properties.Queries.GetMyProperties;

public sealed class GetMyPropertiesQueryHandler(
    IUserRepository userRepository,
    IPropertyRepository propertyRepository)
    : IRequestHandler<GetMyPropertiesQuery, ErrorOr<IReadOnlyList<PropertyResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<PropertyResponse>>> Handle(
        GetMyPropertiesQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var properties = await propertyRepository.GetByTenantAsync(tenantId, cancellationToken);

        return properties.Select(PropertyMapping.ToResponse).ToList();
    }
}
