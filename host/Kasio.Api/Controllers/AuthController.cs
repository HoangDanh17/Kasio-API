using Kasio.Api.RateLimiting;
using Kasio.Application.Auths.Commands.Login;
using Kasio.Application.Auths.Commands.Logout;
using Kasio.Application.Auths.Commands.RefreshToken;
using Kasio.Application.Auths.Commands.RequestRenterOtp;
using Kasio.Application.Auths.Commands.VerifyRenterOtp;
using Kasio.Application.Auths.Queries.GetMe;
using Kasio.Application.Permissions.Queries.GetUserPermissions;
using Kasio.Contracts.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/auth")]
public sealed class AuthController(ISender mediator) : ApiController
{
    [AllowAnonymous]
    [RateLimitLogin]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(result);
    }

    [AllowAnonymous]
    [RateLimitLogin]
    [HttpPost("renter/otp/request")]
    public async Task<IActionResult> RequestRenterOtp(
        RequestRenterOtpRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestRenterOtpCommand(request.Email), ct);
        return result.Match(value => Accepted(value), errors => Problem(errors));
    }

    [AllowAnonymous]
    [RateLimitLogin]
    [HttpPost("renter/otp/verify")]
    public async Task<IActionResult> VerifyRenterOtp(
        VerifyRenterOtpRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new VerifyRenterOtpCommand(request.Email, request.Code), ct);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RefreshTokenCommand(request.RefreshToken), ct);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new LogoutCommand(request.RefreshToken), ct);
        return result.Match(_ => NoContent(), errors => Problem(errors));
    }

    [Authorize]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(CancellationToken ct)
    {
        if (CurrentUserId is not { } userId)
            return Unauthorized();

        var result = await mediator.Send(new LogoutAllCommand(userId), ct);
        return result.Match(_ => NoContent(), errors => Problem(errors));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        if (CurrentUserId is not { } userId)
            return Unauthorized();

        var result = await mediator.Send(new GetMeQuery(userId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [Authorize]
    [HttpGet("me/permissions")]
    public async Task<IActionResult> MyPermissions(CancellationToken ct)
    {
        if (CurrentUserId is not { } userId)
            return Unauthorized();

        var result = await mediator.Send(new GetUserPermissionsQuery(userId, userId), ct);
        return Ok(result);
    }
}
