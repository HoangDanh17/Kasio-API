namespace Kasio.Domain.Properties;

public readonly record struct PropertyId(Guid Value)
{
    public static PropertyId New() => new(Guid.NewGuid());
}
