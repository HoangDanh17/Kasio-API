using Kasio.Domain.Users;

namespace Kasio.Contracts.Lease;

public sealed record CreateLeaseRequest(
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
    int PaymentDueDay);
