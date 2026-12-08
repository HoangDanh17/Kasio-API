using ErrorOr;
using Kasio.Contracts.Auth;
using MediatR;

namespace Kasio.Application.Auths.Commands.RequestRenterOtp;

public sealed record RequestRenterOtpCommand(string Email)
    : IRequest<ErrorOr<RenterOtpRequestedResponse>>;
