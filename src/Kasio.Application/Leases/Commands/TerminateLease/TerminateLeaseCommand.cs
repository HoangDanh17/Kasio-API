using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Commands.TerminateLease;

public sealed record TerminateLeaseCommand(
    Guid LeaseId, string Reason, Guid ActorUserId) : ICommand<LeaseResponse>;
