using System.Globalization;
using Kasio.Infrastructure.Cache;
using Kasio.Infrastructure.Cache.Store;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Kasio.Api.RateLimiting;

/// <summary>
/// Rate limit theo policy cho public marketplace/search/viewing request.
/// Redis lỗi thì fail-open để không chặn nhầm; login vẫn có rate limit riêng.
/// </summary>
public sealed class ApiRateLimitMiddleware(
    RequestDelegate next,
    RedisConnection redisConnection,
    IOptions<LoginProtectionOptions> options,
    ILogger<ApiRateLimitMiddleware> logger)
{
    private const string Script = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then
          redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        return count
        """;

    private static readonly Dictionary<string, (int Limit, TimeSpan Window)> Policies =
        new(StringComparer.Ordinal)
        {
            ["marketplace-read"] = (120, TimeSpan.FromMinutes(1)),
            ["marketplace-search"] = (60, TimeSpan.FromMinutes(1)),
            ["viewing-request"] = (5, TimeSpan.FromHours(1)),
        };

    public async Task InvokeAsync(HttpContext context)
    {
        var policy = context.GetEndpoint()?.Metadata.GetMetadata<RateLimitPolicyAttribute>();

        if (policy is null)
        {
            await next(context);
            return;
        }

        var retryAfter = await CheckAsync(context, policy.Policy);

        if (retryAfter > 0)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter = retryAfter.ToString(CultureInfo.InvariantCulture);
            await context.Response.WriteAsJsonAsync(new
            {
                code = "rate_limited",
                message = "Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau.",
                retryAfterSeconds = retryAfter,
                requestId = context.TraceIdentifier,
            });
            return;
        }

        await next(context);
    }

    private async Task<int> CheckAsync(HttpContext context, string policyName)
    {
        if (!Policies.TryGetValue(policyName, out var policy))
            return 0;

        if (!options.Value.RateLimitEnabled)
            return 0;

        var subject = context.User.FindFirst("sub")?.Value
            ?? context.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";
        var now = DateTimeOffset.UtcNow;
        var windowStart = now.ToUnixTimeSeconds() / (long)policy.Window.TotalSeconds;
        var hash = RedisKeyHasher.Hash(options.Value.HashSecret, subject);
        var key = $"ratelimit:{policyName}:{hash}:{windowStart}";

        try
        {
            var database = await redisConnection.GetDatabaseAsync(context.RequestAborted);
            var result = await database.ScriptEvaluateAsync(
                Script,
                [key],
                [(long)policy.Window.TotalMilliseconds]);

            var count = (long)result;

            if (count <= policy.Limit)
                return 0;

            var retryAfter = (int)(policy.Window.TotalSeconds
                - now.ToUnixTimeSeconds() % policy.Window.TotalSeconds);
            return retryAfter <= 0 ? (int)policy.Window.TotalSeconds : retryAfter;
        }
        catch (Exception exception) when (exception is RedisException
            or TimeoutException
            or ObjectDisposedException)
        {
            logger.LogWarning(exception, "Redis lỗi, bỏ qua rate limit {Policy}.", policyName);
            return 0;
        }
    }
}
