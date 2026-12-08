namespace Kasio.Application.Leases;

public sealed class LeaseOptions
{
    public const string SectionName = "Lease";

    public string FrontendBaseUrl { get; init; } = "http://localhost:3000";
    public string ConfirmPath { get; init; } = "/leases/confirm";
    public int InvitationExpiryDays { get; init; } = 7;
}
