using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Permissions.Commands.UpdateUserPermissions;

namespace Kasio.Application.Permissions.Commands.UpdatePlatformUserPermissions;

public sealed record UpdatePlatformUserPermissionsCommand(
    Guid UserId,
    IReadOnlyList<PermissionChangeItem> Changes,
    Guid ActorUserId) : ICommand<Success>;
