namespace Kasio.Domain.Leases;

public enum LeaseStatus
{
    Draft = 0,
    PendingRenterSignature = 1,
    Active = 2,
    EndingSoon = 3,
    Terminated = 4,
    Cancelled = 5
}
