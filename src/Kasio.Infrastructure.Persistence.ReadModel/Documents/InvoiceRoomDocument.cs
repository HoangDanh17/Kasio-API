using MongoDB.Bson.Serialization.Attributes;

namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

[BsonIgnoreExtraElements]
public sealed class InvoiceRoomDocument
{
    public Guid RoomId { get; set; }
    public string RoomCode { get; set; } = null!;
}
