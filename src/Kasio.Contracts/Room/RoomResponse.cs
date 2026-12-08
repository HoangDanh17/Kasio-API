namespace Kasio.Contracts.Room;

public sealed class RoomResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PropertyId { get; set; }
    public string Code { get; set; } = null!;
    public decimal Area { get; set; }
    public long Rent { get; set; }
    public long Deposit { get; set; }
    public IReadOnlyList<RoomAmenityResponse> Amenities { get; set; } = [];
    public IReadOnlyList<string> Images { get; set; } = [];
    public string Status { get; set; } = null!;
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
