namespace Kasio.Application.Common.Interfaces;

public interface ILoginAttemptStore
{
    Task<bool> IsRateLimitedAsync(string username, CancellationToken ct = default);
    Task<bool> IsLockedAsync(string username, CancellationToken ct = default);
    Task RegisterFailureAsync(string username, CancellationToken ct = default);
    Task ResetAsync(string username, CancellationToken ct = default);
}
