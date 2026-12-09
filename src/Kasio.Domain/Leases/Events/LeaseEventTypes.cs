namespace Kasio.Domain.Leases.Events;

public static class LeaseEventTypes
{
    public const string Created = "Lease.Created";
    public const string Activated = "Lease.Activated";
    public const string Cancelled = "Lease.Cancelled";
    public const string Renewed = "Lease.Renewed";
    public const string Terminated = "Lease.Terminated";
    public const string EndingSoon = "Lease.EndingSoon";
    public const string HandoverRecorded = "Lease.HandoverRecorded";
}
