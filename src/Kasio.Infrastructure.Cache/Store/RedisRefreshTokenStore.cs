using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Users;
using Kasio.Infrastructure.Persistence.Security;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Kasio.Infrastructure.Cache.Store;

/// <summary>
/// Refresh token dùng một lần + rotation + phát hiện dùng lại + hạn tuyệt đối của phiên.
/// Value của `rt:{hash}` là `{userId}|{sessionExpiresAtUnixMs}` nên hạn phiên đi theo chuỗi rotation.
/// Mọi bước ghi/xoá quan trọng chạy trong Lua để nguyên tử; key user được ghép trong Lua
/// vì userId chỉ biết sau GETDEL (Redis một node, không dùng cluster ở đây).
/// </summary>
public sealed class RedisRefreshTokenStore(
    RedisConnection connection,
    IOptions<JwtOptions> options,
    ILogger<RedisRefreshTokenStore> logger)
    : IRefreshTokenStore
{
    // KEYS: rt:{hash}, rt:used:{hash} | ARGV: nowMs, hash
    private const string ConsumeScript = """
        local value = redis.call('GETDEL', KEYS[1])
        if not value then
          local used = redis.call('GET', KEYS[2])
          if used then
            redis.call('DEL', KEYS[2])
            return {0, used}
          end
          return {0, ''}
        end
        local sep = string.find(value, '|', 1, true)
        if not sep then
          return {2, ''}
        end
        local uid = string.sub(value, 1, sep - 1)
        local exp = tonumber(string.sub(value, sep + 1))
        local remain = math.floor(exp - tonumber(ARGV[1]))
        redis.call('SREM', 'rt:user:' .. uid, ARGV[2])
        if remain <= 0 then
          return {2, uid}
        end
        redis.call('SET', KEYS[2], uid, 'PX', string.format('%d', remain))
        return {1, uid, redis.call('GET', 'rt:epoch:' .. uid) or '0', string.format('%d', exp)}
        """;

    // KEYS: rt:epoch:{userId}, rt:{hash}, rt:user:{userId}
    // ARGV: expectedEpoch ('-' = phiên mới), userId, nowMs, sessionExpiresAtMs, lifetimeMs, hash
    private const string IssueScript = """
        local current = redis.call('GET', KEYS[1]) or '0'
        if ARGV[1] ~= '-' and ARGV[1] ~= current then
          return 0
        end
        local ttl = math.floor(tonumber(ARGV[4]) - tonumber(ARGV[3]))
        local maxTtl = math.floor(tonumber(ARGV[5]))
        if ttl <= 0 then
          return 2
        end
        if ttl > maxTtl then
          ttl = maxTtl
        end
        redis.call('SET', KEYS[2], ARGV[2] .. '|' .. ARGV[4], 'PX', string.format('%d', ttl))
        redis.call('SADD', KEYS[3], ARGV[6])
        -- Set phải sống bằng token dài nhất, không phải token vừa cấp:
        -- nếu để TTL = ttl thì phiên còn ngắn sẽ làm set biến mất khi các token khác còn sống,
        -- và RevokeAll sẽ không tìm thấy chúng để xoá.
        redis.call('PEXPIRE', KEYS[3], string.format('%d', maxTtl))
        return 1
        """;

    // KEYS: rt:epoch:{userId}, rt:user:{userId}
    private const string RevokeAllScript = """
        redis.call('INCR', KEYS[1])
        local members = redis.call('SMEMBERS', KEYS[2])
        for i = 1, #members do
          redis.call('DEL', 'rt:' .. members[i])
        end
        redis.call('DEL', KEYS[2])
        return #members
        """;

    private TimeSpan Lifetime => TimeSpan.FromDays(options.Value.RefreshTokenExpiryDays);
    private long MaxSessionMs => (long)TimeSpan.FromDays(options.Value.RefreshTokenMaxSessionDays).TotalMilliseconds;
    private static long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public Task<ErrorOr<string>> IssueAsync(UserId userId, CancellationToken cancellationToken = default) =>
        IssueAsyncCore(userId, AnyEpoch, NowMs + MaxSessionMs, cancellationToken);

    public Task<ErrorOr<string>> IssueAsync(RefreshTokenTicket ticket, CancellationToken cancellationToken = default) =>
        IssueAsyncCore(ticket.UserId, ticket.Epoch.ToString(CultureInfo.InvariantCulture),
            ticket.SessionExpiresAtUnixMs, cancellationToken);

    public async Task<ErrorOr<RefreshTokenTicket>> ConsumeAsync(
        string token, CancellationToken cancellationToken = default)
    {
        try
        {
            return await ConsumeCoreAsync(token, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogError(exception, "Redis lỗi khi consume refresh token.");
            return UserErrors.SessionStoreUnavailable;
        }
    }

    private async Task<ErrorOr<RefreshTokenTicket>> ConsumeCoreAsync(
        string token, CancellationToken cancellationToken)
    {
        var db = await connection.GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
        var hash = Hash(token);

        // GETDEL + đánh dấu "đã dùng" + đọc epoch trong một lần: không có cửa sổ nào
        // để request phát lại lọt qua mà không bị phát hiện.
        var result = await db.ScriptEvaluateAsync(
            ConsumeScript,
            new RedisKey[] { TokenKey(hash), UsedKey(hash) },
            new RedisValue[] { Ms(NowMs), hash }).ConfigureAwait(false);

        var values = (RedisResult[])result!;
        switch ((long)values[0])
        {
            case 1:
                return new RefreshTokenTicket(
                    new UserId(Guid.Parse(values[1].ToString()!)),
                    long.Parse(values[2].ToString()!, CultureInfo.InvariantCulture),
                    long.Parse(values[3].ToString()!, CultureInfo.InvariantCulture));

            case 2: // phiên đã hết hạn tuyệt đối (hoặc token định dạng cũ)
                return UserErrors.InvalidRefreshToken;

            default:
                var reusedBy = values[1].ToString();
                if (!string.IsNullOrEmpty(reusedBy) && Guid.TryParse(reusedBy, out var reusedId))
                {
                    var revoked = await RevokeAllAsync(new UserId(reusedId), cancellationToken)
                        .ConfigureAwait(false);

                    if (revoked.IsError)
                        logger.LogWarning(
                            "Không thu hồi được phiên sau khi phát hiện dùng lại refresh token: {Code}",
                            revoked.FirstError.Code);
                }

                return UserErrors.InvalidRefreshToken;
        }
    }

    public async Task<ErrorOr<Success>> RevokeAllAsync(
        UserId userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = await connection.GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
            await db.ScriptEvaluateAsync(
                RevokeAllScript,
                new RedisKey[] { EpochKey(userId), UserKey(userId) }).ConfigureAwait(false);

            return Result.Success;
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogError(exception, "Redis lỗi khi thu hồi toàn bộ refresh token.");
            return UserErrors.SessionStoreUnavailable;
        }
    }

    public async Task<ErrorOr<Success>> RevokeAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = await connection.GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
            var hash = Hash(token);
            var value = await db.StringGetDeleteAsync(TokenKey(hash)).ConfigureAwait(false);

            if (!value.IsNullOrEmpty)
            {
                var separator = value.ToString().IndexOf('|', StringComparison.Ordinal);
                var owner = separator > 0 ? value.ToString()[..separator] : value.ToString();
                if (Guid.TryParse(owner, out var id))
                    await db.SetRemoveAsync(UserKey(new UserId(id)), hash).ConfigureAwait(false);
            }

            return Result.Success;
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogError(exception, "Redis lỗi khi thu hồi refresh token.");
            return UserErrors.SessionStoreUnavailable;
        }
    }

    private async Task<ErrorOr<string>> IssueAsyncCore(
        UserId userId, string expectedEpoch, long sessionExpiresAtUnixMs, CancellationToken cancellationToken)
    {
        try
        {
            var db = await connection.GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
            var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            var hash = Hash(token);

            var result = await db.ScriptEvaluateAsync(
                IssueScript,
                new RedisKey[] { EpochKey(userId), TokenKey(hash), UserKey(userId) },
                new RedisValue[]
                {
                    expectedEpoch,
                    userId.Value.ToString(),
                    Ms(NowMs),
                    Ms(sessionExpiresAtUnixMs),
                    Ms((long)Lifetime.TotalMilliseconds),
                    hash
                }).ConfigureAwait(false);

            return (long)result == 1
                ? token
                : UserErrors.InvalidRefreshToken;
        }
        catch (Exception exception) when (IsRedisFailure(exception))
        {
            logger.LogError(exception, "Redis lỗi khi cấp refresh token.");
            return UserErrors.SessionStoreUnavailable;
        }
    }

    private static bool IsRedisFailure(Exception exception) =>
        exception is RedisException or TimeoutException or ObjectDisposedException;

    private static string Ms(long value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Hash(string token) =>
       Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string TokenKey(string hash) => $"rt:{hash}";
    private static string UsedKey(string hash) => $"rt:used:{hash}";
    private static string UserKey(UserId id) => $"rt:user:{id.Value}";
    private static string EpochKey(UserId id) => $"rt:epoch:{id.Value}";
    private const string AnyEpoch = "-";
}
