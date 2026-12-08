namespace Kasio.Domain.Leases;

public readonly record struct LeaseSignatureId(Guid Value)
{
    public static LeaseSignatureId New() => new(Guid.NewGuid());
}
