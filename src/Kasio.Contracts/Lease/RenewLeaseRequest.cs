namespace Kasio.Contracts.Lease;

public sealed record RenewLeaseRequest(DateOnly EndDate, long Rent, string Reason);
