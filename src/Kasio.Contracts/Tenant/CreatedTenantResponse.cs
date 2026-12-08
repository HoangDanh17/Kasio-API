namespace Kasio.Contracts.Tenant;

public sealed record CreatedTenantResponse(
    Guid TenantId,
    Guid PropertyId,
    Guid OwnerUserId,
    DateTime CreatedAt);
