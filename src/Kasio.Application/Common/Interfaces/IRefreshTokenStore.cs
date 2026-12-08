using ErrorOr;
using Kasio.Domain.Users;

namespace Kasio.Application.Common.Interfaces;

public interface IRefreshTokenStore
{
    /// <summary>
    /// Tạo phiên mới (login): refresh token mới, hạn tuyệt đối = now + Jwt:RefreshTokenMaxSessionDays.
    /// </summary>
    Task<ErrorOr<string>> IssueAsync(UserId userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Nối phiên hiện tại: chỉ ghi token mới khi chưa có lần thu hồi toàn bộ nào xen vào
    /// (epoch khớp) và phiên chưa hết hạn tuyệt đối. Trả <see cref="UserErrors.InvalidRefreshToken"/>
    /// nếu epoch đã đổi hoặc phiên đã hết hạn.
    /// </summary>
    Task<ErrorOr<string>> IssueAsync(RefreshTokenTicket ticket, CancellationToken cancellationToken = default);

    /// <summary>Dùng một lần: xóa token và trả về chủ sở hữu + epoch + hạn phiên, hoặc lỗi nếu không hợp lệ.</summary>
    Task<ErrorOr<RefreshTokenTicket>> ConsumeAsync(string token, CancellationToken cancellationToken = default);

    Task<ErrorOr<Success>> RevokeAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Thu hồi mọi phiên của user. Tăng epoch nguyên tử trước khi xoá token, nên refresh đang bay
    /// (đã consume nhưng chưa issue) sẽ không tạo được phiên mới.
    /// </summary>
    Task<ErrorOr<Success>> RevokeAllAsync(UserId userId, CancellationToken cancellationToken = default);
}
