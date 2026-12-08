namespace Kasio.Application.Common.Interfaces;

/// <summary>
/// Lưu OTP đăng nhập của khách thuê. Code luôn được băm trước khi lưu.
/// Mỗi email có một cửa sổ chống spam gửi lại và tối đa 5 lần thử.
/// </summary>
public interface IRenterOtpStore
{
    Task<bool> TryReserveSendAsync(
        string email, TimeSpan cooldown, CancellationToken cancellationToken = default);

    Task SaveAsync(
        string email, string codeHash, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task<RenterOtpState?> GetAsync(
        string email, CancellationToken cancellationToken = default);

    Task<int> IncrementAttemptsAsync(
        string email, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task DeleteAsync(string email, CancellationToken cancellationToken = default);

    Task ReleaseSendReservationAsync(
        string email, CancellationToken cancellationToken = default);
}
