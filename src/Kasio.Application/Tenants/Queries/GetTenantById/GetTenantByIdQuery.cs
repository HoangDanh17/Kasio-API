using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Tenant;

namespace Kasio.Application.Tenants.Queries.GetTenantById;

public sealed record GetTenantByIdQuery(Guid Id) : IQuery<PlatformTenantDetailResponse>;
