using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Commands.ConfirmLease;

public sealed record ConfirmLeaseCommand(
    string Token,
    string? Ip,
    string? Device) : ICommand<LeaseResponse>;
