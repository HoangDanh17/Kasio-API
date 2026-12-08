namespace Kasio.Contracts.Tenant;

public sealed class TenantResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid? OwnerUserId { get; set; }
    public string Status { get; set; } = null!;
    public string? StatusReason { get; set; }
    public bool AutoApprove { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
