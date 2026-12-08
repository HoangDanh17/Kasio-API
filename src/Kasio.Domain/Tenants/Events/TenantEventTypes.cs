namespace Kasio.Domain.Tenants.Events;

public static class TenantEventTypes
{
    public const string TenantCreated = "Tenant.Created";
    public const string TenantOwnerAssigned = "Tenant.OwnerAssigned";
    public const string TenantStatusChanged = "Tenant.StatusChanged";
    public const string TenantAutoApproveChanged = "Tenant.AutoApproveChanged";
}
