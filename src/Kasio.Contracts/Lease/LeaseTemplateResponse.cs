namespace Kasio.Contracts.Lease;

public sealed class LeaseTemplateResponse
{
    public Guid Id { get; set; }
    public string Scope { get; set; } = null!;
    public Guid? TenantId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Version { get; set; }
    public string Body { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
}
