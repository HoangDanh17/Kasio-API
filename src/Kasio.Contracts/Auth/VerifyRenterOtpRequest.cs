namespace Kasio.Contracts.Auth;

public sealed record VerifyRenterOtpRequest(string Email, string Code);
