namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class PropertyRoomMongoDocument
{
    public Guid RoomId { get; set; }
    public string Code { get; set; } = null!;
    public string Status { get; set; } = null!;
    public long Rent { get; set; }
    public long Deposit { get; set; }
    public decimal Area { get; set; }
}
