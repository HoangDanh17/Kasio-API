using MongoDB.Bson.Serialization.Attributes;

namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class InvoiceMongoDocument
{
    [BsonId]
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Guid LeaseId { get; set; }
    public Guid? MeterReadingId { get; set; }
    public Guid RoomId { get; set; }
    public string RoomCode { get; set; } = null!;
    public string RenterFullName { get; set; } = null!;
    public Guid? RepresentativeUserId { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public long RoomRent { get; set; }
    public long Electricity { get; set; }
    public long Water { get; set; }
    public long ServiceFee { get; set; }
    public long OtherFee { get; set; }
    public decimal ElectricityUsage { get; set; }
    public decimal WaterUsage { get; set; }
    public decimal ElectricityPreviousReading { get; set; }
    public decimal ElectricityCurrentReading { get; set; }
    public decimal WaterPreviousReading { get; set; }
    public decimal WaterCurrentReading { get; set; }
    public long ElectricityUnitPrice { get; set; }
    public long WaterUnitPrice { get; set; }
    public long Total { get; set; }
    public string Status { get; set; } = null!;
    public bool UnconfirmedReading { get; set; }
    public bool UnconfirmedInvoice { get; set; }
    public DateTime DueDate { get; set; }
    public string? Note { get; set; }
    public string? PaymentProofUrl { get; set; }
    public string? DisputeReason { get; set; }
    public string? OwnerDisputeResponse { get; set; }
    public DateTime? DisputeRespondedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
