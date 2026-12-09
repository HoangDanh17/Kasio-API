namespace Kasio.Infrastructure.Cache.Store;

public sealed class LoginProtectionOptions
{
    public const string SectionName = "LoginProtection";

    /// <summary>Khóa bí mật để băm IP/email bằng HMAC-SHA256.</summary>
    public string HashSecret { get; init; } = string.Empty;

    /// <summary>Bật/tắt rate limit login; mặc định bật, chỉ tắt trong test có kiểm soát.</summary>
    public bool RateLimitEnabled { get; init; } = true;
}
