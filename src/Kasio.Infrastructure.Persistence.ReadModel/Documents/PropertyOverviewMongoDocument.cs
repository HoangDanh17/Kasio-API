using MongoDB.Bson.Serialization.Attributes;

namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class PropertyOverviewMongoDocument
{
    [BsonId]
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = null!;
    public string TenantStatus { get; set; } = null!;
    public PropertyPersonMongoDocument? Owner { get; set; }
    public PropertyPersonMongoDocument[] Representatives { get; set; } = [];
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Province { get; set; } = null!;
    public string Ward { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string[] Amenities { get; set; } = [];
    public string? Rules { get; set; }
    public string? Notes { get; set; }
    public PropertyRoomMongoDocument[] Rooms { get; set; } = [];
    public int RoomCount { get; set; }
    public int OccupiedRoomCount { get; set; }
    public DateTime UpdatedAt { get; set; }
}
