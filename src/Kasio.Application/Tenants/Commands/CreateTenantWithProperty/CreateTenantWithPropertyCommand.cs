using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Tenant;

namespace Kasio.Application.Tenants.Commands.CreateTenantWithProperty;

public sealed record class CreateTenantWithPropertyCommand(
    string TenantName,
    PropertyRequest Property,
    AssignOwnerRequest Owner,
    Guid ActorUserId) : ICommand<CreatedTenantResponse>;
