using MongoDB.Bson.Serialization.Attributes;

namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class ListingMongoDocument
{
    [BsonId]
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Guid RoomId { get; set; }
    public string RoomCode { get; set; } = null!;
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Province { get; set; } = null!;
    public string Ward { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public long Rent { get; set; }
    public long Deposit { get; set; }
    public decimal Area { get; set; }
    public bool AddressHidden { get; set; }
    public string[] Amenities { get; set; } = [];
    public string[] Photos { get; set; } = [];
    public string? CoverPhotoUrl { get; set; }
    public int RevisionNo { get; set; }
    public DateTime PublishedAt { get; set; }
}
