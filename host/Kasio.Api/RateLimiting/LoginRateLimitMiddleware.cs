using System.Globalization;
using Kasio.Infrastructure.Cache.Store;

namespace Kasio.Api.RateLimiting;

/// <summary>Middleware chặn login theo IP trước khi vào controller.</summary>
public sealed class LoginRateLimitMiddleware(
    RequestDelegate next,
    LoginRateLimiter loginRateLimiter)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var marker = context.GetEndpoint()?.Metadata.GetMetadata<RateLimitLoginAttribute>();
        if (marker is null)
        {
            await next(context);
            return;
        }

        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var retryAfter = await loginRateLimiter.CheckAsync(ip, context.RequestAborted);

        if (retryAfter > 0)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter =
                retryAfter.ToString(CultureInfo.InvariantCulture);

            await context.Response.WriteAsJsonAsync(
                new
                {
                    code = "rate_limited",
                    message = "Bạn đã thử quá nhiều lần. Vui lòng thử lại sau.",
                    retryAfterSeconds = retryAfter,
                    requestId = context.TraceIdentifier
                },
                context.RequestAborted);

            return;
        }

        await next(context);
    }
}
