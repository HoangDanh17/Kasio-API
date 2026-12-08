using ErrorOr;
using Kasio.Contracts.Auth;
using MediatR;

namespace Kasio.Application.Auths.Commands.VerifyRenterOtp;

public sealed record VerifyRenterOtpCommand(string Email, string Code)
    : IRequest<ErrorOr<TokenResponse>>;
