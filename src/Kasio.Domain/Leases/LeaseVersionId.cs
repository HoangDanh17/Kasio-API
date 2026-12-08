namespace Kasio.Domain.Leases;

public readonly record struct LeaseVersionId(Guid Value)
{
    public static LeaseVersionId New() => new(Guid.NewGuid());
}
