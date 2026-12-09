using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Kasio.Infrastructure.Cache.Store;

/// <summary>
/// Rate limit login bằng Redis: tối đa 5 request/phút/IP.
/// Dùng Lua để INCR + PEXPIRE nguyên tử.
/// </summary>
public sealed class LoginRateLimiter(
    RedisConnection connection,
    IOptions<LoginProtectionOptions> options,
    ILogger<LoginRateLimiter> logger)
{
    private const int Limit = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    private const string Script = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then
          redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        return count
        """;

    /// <returns>0 nếu được phép; số giây cần chờ nếu bị chặn.</returns>
    public async Task<int> CheckAsync(string ip, CancellationToken cancellationToken = default)
    {
        if (!options.Value.RateLimitEnabled)
            return 0;

        var now = DateTimeOffset.UtcNow;
        var windowStart = now.ToUnixTimeSeconds() / 60;
        var hash = RedisKeyHasher.Hash(options.Value.HashSecret, ip);
        var key = $"ratelimit:login:{hash}:{windowStart}";

        try
        {
            var database = await connection.GetDatabaseAsync(cancellationToken);
            var result = await database.ScriptEvaluateAsync(
                Script,
                new RedisKey[] { key },
                new RedisValue[] { (long)Window.TotalMilliseconds });

            var count = (long)result;
            if (count <= Limit)
                return 0;

            var retryAfter = 60 - (int)(now.ToUnixTimeSeconds() % 60);
            return retryAfter == 0 ? 60 : retryAfter;
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            //  Redis lỗi thì cho qua để không chặn nhầm người dùng.
            logger.LogWarning(exception, "Redis lỗi, bỏ qua rate limit login.");
            return 0;
        }
    }

    private static bool IsRedisFailure(Exception exception) =>
        exception is RedisException or TimeoutException or ObjectDisposedException;
}
