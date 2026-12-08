using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Tenant;

namespace Kasio.Application.Tenants.Queries.GetPlatformTenants;

public sealed record GetPlatformTenantsQuery(
    string? Search,
    string? Status,
    bool? HasOwner,
    DateTime? CreatedFrom,
    DateTime? CreatedTo,
    int Page,
    int PageSize) : IQuery<PagedResponse<PlatformTenantResponse>>;
