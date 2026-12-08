using System.Globalization;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Users;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Kasio.Infrastructure.Cache.Store;

/// <summary>
/// OTP đăng nhập khách thuê trong Redis. Key được băm HMAC để không lưu email thô.
/// </summary>
public sealed class RedisRenterOtpStore(
    RedisConnection connection,
    IOptions<LoginProtectionOptions> options,
    ILogger<RedisRenterOtpStore> logger) : IRenterOtpStore
{
    private const string AttemptScript = """
        local exists = redis.call('EXISTS', KEYS[1])
        if exists == 0 then
          return -1
        end
        local attempts = redis.call('HINCRBY', KEYS[1], 'attempts', 1)
        redis.call('PEXPIRE', KEYS[1], ARGV[1])
        return attempts
        """;

    public async Task<bool> TryReserveSendAsync(
        string email, TimeSpan cooldown, CancellationToken cancellationToken = default)
    {
        var database = await connection.GetDatabaseAsync(cancellationToken);
        return await database.StringSetAsync(
            CooldownKey(email), "1", cooldown, When.NotExists);
    }

    public async Task SaveAsync(
        string email, string codeHash, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var database = await connection.GetDatabaseAsync(cancellationToken);
        var key = OtpKey(email);

        await database.HashSetAsync(
            key,
            [
                new HashEntry("hash", codeHash),
                new HashEntry("attempts", 0)
            ]);

        await database.KeyExpireAsync(key, ttl);
    }

    public async Task<RenterOtpState?> GetAsync(
        string email, CancellationToken cancellationToken = default)
    {
        var database = await connection.GetDatabaseAsync(cancellationToken);
        var entries = await database.HashGetAllAsync(OtpKey(email));

        if (entries.Length == 0)
            return null;

        var hash = entries.FirstOrDefault(entry => entry.Name == "hash").Value;
        var attemptsValue = entries.FirstOrDefault(entry => entry.Name == "attempts").Value;

        if (hash.IsNullOrEmpty)
            return null;

        var attempts = int.TryParse(
            attemptsValue.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : 0;

        return new RenterOtpState(hash.ToString(), attempts);
    }

    public async Task<int> IncrementAttemptsAsync(
        string email, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var database = await connection.GetDatabaseAsync(cancellationToken);
        var result = await database.ScriptEvaluateAsync(
            AttemptScript,
            [OtpKey(email)],
            [(long)ttl.TotalMilliseconds]);

        return (int)(long)result;
    }

    public async Task DeleteAsync(string email, CancellationToken cancellationToken = default)
    {
        var database = await connection.GetDatabaseAsync(cancellationToken);
        await database.KeyDeleteAsync(OtpKey(email));
    }

    public async Task ReleaseSendReservationAsync(
        string email, CancellationToken cancellationToken = default)
    {
        try
        {
            var database = await connection.GetDatabaseAsync(cancellationToken);
            await database.KeyDeleteAsync(CooldownKey(email));
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogWarning(exception, "Không xoá được cooldown gửi OTP.");
        }
    }

    private RedisKey OtpKey(string email) => $"renter-otp:{Hash(email)}";

    private RedisKey CooldownKey(string email) => $"renter-otp:send:{Hash(email)}";

    private string Hash(string email) =>
        RedisKeyHasher.Hash(options.Value.HashSecret, EmailNormalizer.Normalize(email));

    private static bool IsRedisFailure(Exception exception) =>
        exception is RedisException or TimeoutException or ObjectDisposedException;
}
