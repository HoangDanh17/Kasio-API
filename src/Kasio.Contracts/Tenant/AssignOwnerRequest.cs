using Kasio.Domain.Users;

namespace Kasio.Contracts.Tenant;

public sealed record AssignOwnerRequest(
    string FullName,
    string Email,
    string Password,
    string PhoneNumber,
    string Address,
    Gender Gender,
    DateTime Dob);
