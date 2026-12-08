namespace Kasio.Application.Auths;

public static class RenterOtpPolicy
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);

    public const int MaxAttempts = 5;
    public const int CodeLength = 6;
}
