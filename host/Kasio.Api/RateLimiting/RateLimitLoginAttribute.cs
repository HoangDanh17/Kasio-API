namespace Kasio.Api.RateLimiting;

/// <summary>Đánh dấu endpoint cần rate limit login.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RateLimitLoginAttribute : Attribute
{
}
