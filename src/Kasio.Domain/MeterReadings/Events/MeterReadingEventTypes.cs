namespace Kasio.Domain.MeterReadings.Events;

public static class MeterReadingEventTypes
{
    public const string Created = "MeterReading.Created";
    public const string Updated = "MeterReading.Updated";
    public const string Submitted = "MeterReading.Submitted";
    public const string Confirmed = "MeterReading.Confirmed";
    public const string Disputed = "MeterReading.Disputed";
    public const string DisputeResponded = "MeterReading.DisputeResponded";
}
