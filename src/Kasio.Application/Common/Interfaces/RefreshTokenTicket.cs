using Kasio.Domain.Users;

namespace Kasio.Application.Common.Interfaces;

/// <summary>
/// Kết quả một lần dùng refresh token: chủ sở hữu, epoch của user và hạn tuyệt đối của phiên
/// tại đúng thời điểm consume. Epoch chặn refresh đang bay tạo phiên sau khi thu hồi toàn bộ;
/// <paramref name="SessionExpiresAtUnixMs"/> chặn chuỗi rotation sống vô hạn.
/// </summary>
public sealed record RefreshTokenTicket(UserId UserId, long Epoch, long SessionExpiresAtUnixMs);
