namespace Kasio.Domain.Leases;

public readonly record struct LeaseRevisionId(Guid Value)
{
    public static LeaseRevisionId New() => new(Guid.NewGuid());
}
