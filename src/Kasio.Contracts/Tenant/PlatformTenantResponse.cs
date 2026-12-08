namespace Kasio.Contracts.Tenant;

public sealed record PlatformTenantResponse(
    Guid Id,
    string Name,
    string Status,
    DateTime CreatedAt,
    string? OwnerName,
    string? OwnerEmail,
    int PropertyCount);
