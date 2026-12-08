namespace Kasio.Contracts.Property;

public sealed class PropertyResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Province { get; set; } = null!;
    public string Ward { get; set; } = null!;
    public IReadOnlyList<string> Amenities { get; set; } = [];
    public string? Rules { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? ArchivedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
