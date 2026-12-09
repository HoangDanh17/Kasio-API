namespace Kasio.Domain.MeterReadings;

public readonly record struct MeterReadingId(Guid Value)
{
    public static MeterReadingId New() => new(Guid.NewGuid());
}
