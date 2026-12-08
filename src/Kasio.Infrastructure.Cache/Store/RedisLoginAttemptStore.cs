using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Users;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Kasio.Infrastructure.Cache.Store;

/// <summary>
/// Đếm login sai bằng Redis: 10 lần/15 phút, khóa 15 phút.
/// Dùng Lua để tăng counter và đặt lock nguyên tử.
/// </summary>
public sealed class RedisLoginAttemptStore(
    RedisConnection connection,
    IOptions<LoginProtectionOptions> options,
    ILogger<RedisLoginAttemptStore> logger) : ILoginAttemptStore
{
    private const int MaxFailures = 10;
    private const int MaxRequestsPerMinute = 10;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan RateLimitWindow = TimeSpan.FromMinutes(1);

    private const string RateLimitScript = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then
          redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        return count
        """;

    private const string FailureScript = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then
          redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        if count >= tonumber(ARGV[2]) then
          redis.call('SET', KEYS[2], 1, 'PX', ARGV[3])
        end
        return count
        """;

    public async Task<bool> IsRateLimitedAsync(string username, CancellationToken ct = default)
    {
        try
        {
            var now = DateTimeOffset.UtcNow;
            var windowStart = now.ToUnixTimeSeconds() / 60;
            var key = $"login:rate:{Hash(username)}:{windowStart}";

            var database = await connection.GetDatabaseAsync(ct);
            var result = await database.ScriptEvaluateAsync(
                RateLimitScript,
                new RedisKey[] { key },
                new RedisValue[] { (long)RateLimitWindow.TotalMilliseconds });

            return (long)result > MaxRequestsPerMinute;
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogWarning(exception, "Redis lỗi, bỏ qua rate limit theo tài khoản.");
            return false;
        }
    }

    public async Task<bool> IsLockedAsync(string username, CancellationToken ct = default)
    {
        try
        {
            var database = await connection.GetDatabaseAsync(ct);
            return await database.KeyExistsAsync(LockKey(username));
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogWarning(exception, "Redis lỗi, bỏ qua kiểm tra khóa đăng nhập.");
            return false;
        }
    }

    public async Task RegisterFailureAsync(string username, CancellationToken ct = default)
    {
        try
        {
            var database = await connection.GetDatabaseAsync(ct);
            await database.ScriptEvaluateAsync(
                FailureScript,
                new RedisKey[] { FailKey(username), LockKey(username) },
                new RedisValue[]
                {
                    (long)Window.TotalMilliseconds,
                    MaxFailures,
                    (long)LockDuration.TotalMilliseconds
                });
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogWarning(exception, "Redis lỗi, không ghi được lần đăng nhập sai.");
        }
    }

    public async Task ResetAsync(string username, CancellationToken ct = default)
    {
        try
        {
            var database = await connection.GetDatabaseAsync(ct);
            await database.KeyDeleteAsync(new RedisKey[] { FailKey(username), LockKey(username) });
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogWarning(exception, "Redis lỗi, không reset được số lần đăng nhập sai.");
        }
    }

    private string FailKey(string username) =>
        $"login:fail:{Hash(username)}";

    private string LockKey(string username) =>
        $"login:lock:{Hash(username)}";

    private string Hash(string username) =>
        RedisKeyHasher.Hash(options.Value.HashSecret, EmailNormalizer.Normalize(username));

    private static bool IsRedisFailure(Exception exception) =>
        exception is RedisException or TimeoutException or ObjectDisposedException;
}
