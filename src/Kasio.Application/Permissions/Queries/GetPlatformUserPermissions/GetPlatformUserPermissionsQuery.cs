using Kasio.Application.Common.Messaging;
using Kasio.Contracts.User;

namespace Kasio.Application.Permissions.Queries.GetPlatformUserPermissions;

public sealed record GetPlatformUserPermissionsQuery(Guid UserId)
    : IQuery<IReadOnlyList<UserPermissionStateResponse>>;
