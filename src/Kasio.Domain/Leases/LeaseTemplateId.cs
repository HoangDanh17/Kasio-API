namespace Kasio.Domain.Leases;

public readonly record struct LeaseTemplateId(Guid Value)
{
    public static LeaseTemplateId New() => new(Guid.NewGuid());
}
