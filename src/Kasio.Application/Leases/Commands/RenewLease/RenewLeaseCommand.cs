using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Commands.RenewLease;

public sealed record RenewLeaseCommand(
    Guid LeaseId,
    DateOnly EndDate,
    long Rent,
    string Reason,
    Guid ActorUserId) : ICommand<LeaseResponse>;
