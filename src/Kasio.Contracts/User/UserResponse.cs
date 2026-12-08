using Kasio.Domain.Users;

namespace Kasio.Contracts.User;

public class UserResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Address { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateTime Dob { get; set; }
    public Guid RoleId { get; set; }
    public Guid? TenantId { get; set; }
    public string RoleName { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
