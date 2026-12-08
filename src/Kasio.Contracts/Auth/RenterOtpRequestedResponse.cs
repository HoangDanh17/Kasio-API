namespace Kasio.Contracts.Auth;

public sealed record RenterOtpRequestedResponse(int ExpiresInSeconds, int ResendAfterSeconds);
