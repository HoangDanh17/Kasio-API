namespace Kasio.Api.RateLimiting;

/// <summary>Đánh dấu endpoint dùng policy rate limit theo route class.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class RateLimitPolicyAttribute(string policy) : Attribute
{
    public string Policy { get; } = policy;
}
