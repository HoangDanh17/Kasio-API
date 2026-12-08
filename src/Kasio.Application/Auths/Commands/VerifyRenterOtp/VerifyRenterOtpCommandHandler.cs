using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Auth;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Kasio.Application.Auths.Commands.VerifyRenterOtp;

public sealed class VerifyRenterOtpCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IRenterOtpStore otpStore,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenStore refreshTokenStore,
    ILogger<VerifyRenterOtpCommandHandler> logger)
    : IRequestHandler<VerifyRenterOtpCommand, ErrorOr<TokenResponse>>
{
    public async Task<ErrorOr<TokenResponse>> Handle(
        VerifyRenterOtpCommand request, CancellationToken cancellationToken)
    {
        var email = EmailNormalizer.Normalize(request.Email);
        var stateResult = await LoadStateAsync(email, cancellationToken);

        if (stateResult.IsError)
            return stateResult.Errors;

        var state = stateResult.Value;

        if (state.Attempts >= RenterOtpPolicy.MaxAttempts)
        {
            await SafeDeleteAsync(email, cancellationToken);
            return OtpErrors.TooManyAttempts;
        }

        var attemptsResult = await IncrementAttemptsAsync(email, cancellationToken);

        if (attemptsResult.IsError)
            return attemptsResult.Errors;

        var attempts = attemptsResult.Value;

        if (attempts < 0)
            return OtpErrors.Invalid;

        if (!passwordHasher.VerifyPassword(request.Code, state.CodeHash))
            return await HandleWrongCodeAsync(email, attempts, cancellationToken);

        var user = await FindRenterAsync(email, cancellationToken);

        if (user is null)
        {
            await SafeDeleteAsync(email, cancellationToken);
            return OtpErrors.Invalid;
        }

        await SafeDeleteAsync(email, cancellationToken);
        return await IssueTokensAsync(user, cancellationToken);
    }

    private async Task<ErrorOr<RenterOtpState>> LoadStateAsync(
        string email, CancellationToken cancellationToken)
    {
        try
        {
            var state = await otpStore.GetAsync(email, cancellationToken);

            if (state is null)
                return OtpErrors.Invalid;

            return state;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không đọc được OTP.");
            return OtpErrors.StoreUnavailable;
        }
    }

    private async Task<ErrorOr<int>> IncrementAttemptsAsync(
        string email, CancellationToken cancellationToken)
    {
        try
        {
            return await otpStore.IncrementAttemptsAsync(
                email, RenterOtpPolicy.Lifetime, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không tăng được số lần thử OTP.");
            return OtpErrors.StoreUnavailable;
        }
    }

    private async Task<ErrorOr<TokenResponse>> HandleWrongCodeAsync(
        string email, int attempts, CancellationToken cancellationToken)
    {
        if (attempts < RenterOtpPolicy.MaxAttempts)
            return OtpErrors.Invalid;

        await SafeDeleteAsync(email, cancellationToken);
        return OtpErrors.TooManyAttempts;
    }

    private async Task<User?> FindRenterAsync(
        string email, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !user.IsActive)
            return null;

        var role = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);

        return role is not null
               && string.Equals(role.Name, RoleNames.Renter, StringComparison.Ordinal)
            ? user
            : null;
    }

    private async Task<ErrorOr<TokenResponse>> IssueTokensAsync(
        User user, CancellationToken cancellationToken)
    {
        var accessToken = jwtTokenGenerator.Generate(user);
        var issued = await refreshTokenStore.IssueAsync(
            user.Id, cancellationToken: cancellationToken);

        if (issued.IsError)
            return issued.Errors;

        return new TokenResponse(accessToken.Value, issued.Value, accessToken.ExpiresAtUtc);
    }

    private async Task SafeDeleteAsync(string email, CancellationToken cancellationToken)
    {
        try
        {
            await otpStore.DeleteAsync(email, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Không xoá được OTP sau khi dùng.");
        }
    }
}
