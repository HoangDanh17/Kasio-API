using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Commands.CancelLease;

public sealed record CancelLeaseCommand(
    Guid LeaseId, string Reason, Guid ActorUserId) : ICommand<LeaseResponse>;
