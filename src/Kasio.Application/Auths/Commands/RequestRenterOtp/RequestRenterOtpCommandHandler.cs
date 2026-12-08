using System.Globalization;
using System.Security.Cryptography;
using ErrorOr;
using Kasio.Application.Common.Emails;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Auth;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Kasio.Application.Auths.Commands.RequestRenterOtp;

public sealed class RequestRenterOtpCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IRenterOtpStore otpStore,
    IPasswordHasher passwordHasher,
    IEmailSender emailSender,
    ILogger<RequestRenterOtpCommandHandler> logger)
    : IRequestHandler<RequestRenterOtpCommand, ErrorOr<RenterOtpRequestedResponse>>
{
    public async Task<ErrorOr<RenterOtpRequestedResponse>> Handle(
        RequestRenterOtpCommand request, CancellationToken cancellationToken)
    {
        var email = EmailNormalizer.Normalize(request.Email);
        var genericResponse = new RenterOtpRequestedResponse(
            (int)RenterOtpPolicy.Lifetime.TotalSeconds,
            (int)RenterOtpPolicy.ResendCooldown.TotalSeconds);

        var user = await FindRenterAsync(email, cancellationToken);

        // Không tiết lộ email có tồn tại hay không.
        if (user is null)
            return genericResponse;

        bool reserved;

        try
        {
            reserved = await otpStore.TryReserveSendAsync(
                email, RenterOtpPolicy.ResendCooldown, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không đặt được cooldown OTP.");
            return OtpErrors.StoreUnavailable;
        }

        // Đang trong thời gian chống spam: coi như đã gửi, không tạo mã mới.
        if (!reserved)
            return genericResponse;

        var code = RandomNumberGenerator
            .GetInt32(1_000_000)
            .ToString("D6", CultureInfo.InvariantCulture);

        var sent = await SendOtpAsync(user, code, cancellationToken);

        if (sent.IsError)
            return sent.Errors;

        return genericResponse;
    }

    private async Task<User?> FindRenterAsync(string email, CancellationToken cancellationToken)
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

    private async Task<ErrorOr<Success>> SendOtpAsync(
        User user, string code, CancellationToken cancellationToken)
    {
        try
        {
            await otpStore.SaveAsync(
                user.Email,
                passwordHasher.HashPassword(code),
                RenterOtpPolicy.Lifetime,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không lưu được OTP.");
            await otpStore.ReleaseSendReservationAsync(user.Email, cancellationToken);
            return OtpErrors.StoreUnavailable;
        }

        try
        {
            var message = RenterOtpEmail.Build(
                user.FullName,
                code,
                (int)RenterOtpPolicy.Lifetime.TotalMinutes);

            await emailSender.SendAsync(
                user.Email, message.Subject, message.HtmlBody, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Gửi email OTP thất bại.");
            await otpStore.DeleteAsync(user.Email, cancellationToken);
            await otpStore.ReleaseSendReservationAsync(user.Email, cancellationToken);
            return OtpErrors.SendFailed;
        }

        return Result.Success;
    }
}
