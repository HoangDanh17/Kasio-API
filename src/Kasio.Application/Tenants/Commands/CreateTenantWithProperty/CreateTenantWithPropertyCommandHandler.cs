using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tenants.Commands.CreateTenantWithProperty;

/// <summary>
/// Onboarding một lần: tạo Tenant + Property + tài khoản Owner, gắn Owner vào Tenant.
/// Một transaction nên không có trạng thái tenant mồ côi.
/// </summary>
public sealed class CreateTenantWithPropertyCommandHandler(
    ITenantRepository tenantRepository,
    IPropertyRepository propertyRepository,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CreateTenantWithPropertyCommand, ErrorOr<CreatedTenantResponse>>
{
    public async Task<ErrorOr<CreatedTenantResponse>> Handle(
        CreateTenantWithPropertyCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        // Chỉ Platform Admin tạo tenant hộ. Owner tạo tenant thứ hai là leo thang.
        if (!RolePolicy.IsPlatformAdmin(actorRole.Name))
            return UserErrors.CannotCreateRole;

        var tenantResult = Tenant.Create(request.TenantName);

        if (tenantResult.IsError)
            return tenantResult.Errors;

        var tenant = tenantResult.Value;

        var propertyResult = Property.Create(
            tenant.Id,
            request.Property.Name,
            request.Property.Address,
            request.Property.Province,
            request.Property.Ward,
            request.Property.Amenities,
            request.Property.Rules,
            request.Property.Notes);

        if (propertyResult.IsError)
            return propertyResult.Errors;

        var ownerResult = await CreateOwnerAsync(request.Owner, tenant.Id, cancellationToken);

        if (ownerResult.IsError)
            return ownerResult.Errors;

        var owner = ownerResult.Value;

        var attached = tenant.AttachOwner(owner.Id);

        if (attached.IsError)
            return attached.Errors;

        await tenantRepository.AddAsync(tenant, cancellationToken);
        await propertyRepository.AddAsync(propertyResult.Value, cancellationToken);
        await userRepository.AddAsync(owner, cancellationToken);

        return new CreatedTenantResponse(
            tenant.Id.Value,
            propertyResult.Value.Id.Value,
            owner.Id.Value,
            tenant.CreatedAt);
    }

    private async Task<ErrorOr<User>> CreateOwnerAsync(
        AssignOwnerRequest request, TenantId tenantId, CancellationToken cancellationToken)
    {
        var ownerRole = await roleRepository.GetByNameAsync(RoleNames.Owner, cancellationToken);

        if (ownerRole is null)
            return RoleErrors.NotFound;

        if (await userRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
            return UserErrors.DuplicateEmail;

        var created = User.Create(
            ownerRole.Id,
            request.FullName,
            request.Email,
            passwordHasher.HashPassword(request.Password),
            request.PhoneNumber,
            request.Address,
            request.Gender,
            request.Dob);

        if (created.IsError)
            return created.Errors;

        var bound = created.Value.BindTenant(tenantId);

        if (bound.IsError)
            return bound.Errors;

        return created.Value;
    }
}
