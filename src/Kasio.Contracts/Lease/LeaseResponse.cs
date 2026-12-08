namespace Kasio.Contracts.Lease;

public sealed class LeaseResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid RoomId { get; set; }
    public string? RoomCode { get; set; }
    public string? PropertyName { get; set; }
    public Guid? RepresentativeUserId { get; set; }
    public string? RepresentativeFullName { get; set; }
    public string? RepresentativeEmail { get; set; }
    public string RenterFullName { get; set; } = null!;
    public string RenterEmail { get; set; } = null!;
    public string RenterPhone { get; set; } = null!;
    public string RenterAddress { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public long Rent { get; set; }
    public long Deposit { get; set; }
    public string BillingCycle { get; set; } = null!;
    public int PaymentDueDay { get; set; }
    public Guid TemplateId { get; set; }
    public int TemplateVersion { get; set; }
    public int CurrentRevisionNo { get; set; }
    public string Status { get; set; } = null!;
    public int Version { get; set; }
    public DateTime? HandoverAt { get; set; }
    public DateTime? TerminatedAt { get; set; }
    public string? TerminationReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
