namespace Kasio.Application.Common.Interfaces;

public sealed record RenterOtpState(string CodeHash, int Attempts);
