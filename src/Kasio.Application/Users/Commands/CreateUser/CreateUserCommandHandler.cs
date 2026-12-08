using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Users;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPasswordHasher passwordHasher
    ) : IRequestHandler<CreateUserCommand, ErrorOr<UserResponse>>
{
    public async Task<ErrorOr<UserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        // Owner/Manager/Renter đều thuộc tenant; Admin không tạo user qua endpoint này.
        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var role = await roleRepository.GetByIdAsync(new RoleId(request.RoleId), cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        var roleValidation = ValidateTargetRole(actor, actorRole, role);

        if (roleValidation.IsError)
            return roleValidation.Errors;

        var checkExistEmail = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (checkExistEmail is not null)
            return UserErrors.DuplicateEmail;

        var passwordHash = passwordHasher.HashPassword(request.Password);

        var result = User.Create(
            role.Id,
            request.FullName,
            request.Email,
            passwordHash,
            request.PhoneNumber,
            request.Address,
            request.Gender,
            request.Dob
        );

        if (result.IsError)
            return result.Errors;

        var bound = result.Value.BindTenant(tenantId);

        if (bound.IsError)
            return bound.Errors;

        await userRepository.AddAsync(result.Value, cancellationToken);

        return UserMapping.ToResponse(result.Value, role.Name);
    }

    private static ErrorOr<Success> ValidateTargetRole(User actor, Role actorRole, Role targetRole)
    {
        // Role tùy chỉnh phải cùng tenant với actor; role TenantID NULL chỉ hợp lệ nếu là role hệ thống.
        if (targetRole.TenantId is null)
        {
            if (!RoleNames.IsSystem(targetRole.Name))
                return RoleErrors.NotFound;
        }
        else if (targetRole.TenantId != actor.TenantId)
        {
            return RoleErrors.NotFound;
        }

        // BRD 3.4: Admin tạo Owner; Owner chỉ tạo được role dưới mình; không ai tạo được Platform Admin.
        return RolePolicy.CanCreateAccount(actorRole.Name, targetRole.Name)
            ? Result.Success
            : UserErrors.CannotCreateRole;
    }
}
