using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Auth;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Auths.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IUserRepository userRepository,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenStore refreshTokenStore)
    : IRequestHandler<RefreshTokenCommand, ErrorOr<TokenResponse>>
{
    public async Task<ErrorOr<TokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Dùng một lần: token cũ bị xóa ngay, dùng lại sẽ thu hồi toàn bộ phiên của user
        var consumed = await refreshTokenStore.ConsumeAsync(request.RefreshToken, cancellationToken);
        if (consumed.IsError)
            return consumed.Errors;

        // Nạp lại user để quyền, trạng thái khóa luôn mới
        var user = await userRepository.GetByIdAsync(consumed.Value.UserId, cancellationToken);
        if (user is null || !user.IsActive)
            return UserErrors.InvalidRefreshToken;

        // Chỉ ghi token mới khi chưa có logout-all nào xen vào giữa consume và issue,
        // và phiên chưa hết hạn tuyệt đối
        var issued = await refreshTokenStore.IssueAsync(consumed.Value, cancellationToken);
        if (issued.IsError)
            return issued.Errors;

        var accessToken = jwtTokenGenerator.Generate(user);

        return new TokenResponse(accessToken.Value, issued.Value, accessToken.ExpiresAtUtc);
    }
}
