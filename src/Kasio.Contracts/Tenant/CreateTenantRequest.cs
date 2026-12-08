namespace Kasio.Contracts.Tenant;

public sealed record CreateTenantRequest(
    string TenantName,
    PropertyRequest Property,
    AssignOwnerRequest Owner);
