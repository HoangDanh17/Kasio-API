using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Tenant;

namespace Kasio.Application.Tenants.Queries.GetMyTenant;

public sealed record GetMyTenantQuery(Guid ActorUserId) : IQuery<TenantResponse>;
