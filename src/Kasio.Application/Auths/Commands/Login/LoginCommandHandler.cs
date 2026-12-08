using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Auth;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Auths.Commands.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenStore refreshTokenStore,
    ILoginAttemptStore loginAttemptStore)
    : IRequestHandler<LoginCommand, ErrorOr<TokenResponse>>
{
    public async Task<ErrorOr<TokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Chặn brute-force phân tán: mỗi tài khoản tối đa 10 lần/phút, không phụ thuộc IP.
        if (await loginAttemptStore.IsRateLimitedAsync(request.Email, cancellationToken))
            return UserErrors.LoginRateLimited;

        if (await loginAttemptStore.IsLockedAsync(request.Email, cancellationToken))
            return UserErrors.TooManyLoginAttempts;

        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            await loginAttemptStore.RegisterFailureAsync(request.Email, cancellationToken);
            return UserErrors.InvalidCredentials;
        }

        if (!user.IsActive)
            return UserErrors.InvalidCredentials;

        await loginAttemptStore.ResetAsync(request.Email, cancellationToken);

        var accessToken = jwtTokenGenerator.Generate(user);
        var issued = await refreshTokenStore.IssueAsync(user.Id, cancellationToken: cancellationToken);

        if (issued.IsError)
            return issued.Errors;

        return new TokenResponse(accessToken.Value, issued.Value, accessToken.ExpiresAtUtc);
    }
}
