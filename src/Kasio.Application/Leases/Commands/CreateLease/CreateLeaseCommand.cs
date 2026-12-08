using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;
using Kasio.Domain.Users;

namespace Kasio.Application.Leases.Commands.CreateLease;

public sealed record CreateLeaseCommand(
    Guid RoomId,
    string RenterFullName,
    string RenterEmail,
    string RenterPhone,
    string RenterAddress,
    Gender RenterGender,
    DateTime RenterDob,
    Guid TemplateId,
    DateOnly StartDate,
    DateOnly EndDate,
    long Rent,
    long Deposit,
    string BillingCycle,
    int PaymentDueDay,
    Guid ActorUserId) : ICommand<LeaseResponse>;
