namespace Kasio.Domain.Leases;

public readonly record struct LeaseId(Guid Value)
{
    public static LeaseId New() => new(Guid.NewGuid());
}
