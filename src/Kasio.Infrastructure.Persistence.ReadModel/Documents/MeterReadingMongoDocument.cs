using MongoDB.Bson.Serialization.Attributes;

namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class MeterReadingMongoDocument
{
    [BsonId]
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Guid LeaseId { get; set; }
    public Guid RoomId { get; set; }
    public Guid? RepresentativeUserId { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public decimal ElectricityPreviousReading { get; set; }
    public decimal ElectricityCurrentReading { get; set; }
    public decimal WaterPreviousReading { get; set; }
    public decimal WaterCurrentReading { get; set; }
    public decimal ElectricityUsage { get; set; }
    public decimal WaterUsage { get; set; }
    public long ElectricityUnitPrice { get; set; }
    public long WaterUnitPrice { get; set; }
    public string? ElectricityPhotoUrl { get; set; }
    public string? WaterPhotoUrl { get; set; }
    public bool MeterReplaced { get; set; }
    public string? Note { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? DisputeReason { get; set; }
    public string? OwnerResponse { get; set; }
    public DateTime? OwnerRespondedAt { get; set; }
}
