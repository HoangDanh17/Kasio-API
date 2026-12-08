using System.Security.Cryptography;
using System.Text;

namespace Kasio.Infrastructure.Cache.Store;

/// <summary>Băm key Redis bằng HMAC-SHA256, không lưu IP/email thô.</summary>
internal static class RedisKeyHasher
{
    public static string Hash(string secret, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        ArgumentNullException.ThrowIfNull(value);

        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(value);
        var hash = HMACSHA256.HashData(key, data);

        return Convert.ToHexString(hash.AsSpan(0, 16));
    }
}
