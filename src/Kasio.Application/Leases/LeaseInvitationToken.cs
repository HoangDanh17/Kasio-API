using System.Security.Cryptography;
using System.Text;

namespace Kasio.Application.Leases;

public sealed record LeaseInvitationToken(string Raw, string Hash)
{
    public static LeaseInvitationToken Create()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var raw = Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');

        return new LeaseInvitationToken(raw, HashToken(raw));
    }

    public static string HashToken(string raw) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
}
