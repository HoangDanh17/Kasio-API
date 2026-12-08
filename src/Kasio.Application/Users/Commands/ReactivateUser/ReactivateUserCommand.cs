using ErrorOr;
using Kasio.Application.Common.Messaging;

namespace Kasio.Application.Users.Commands.ReactivateUser;

/// <summary>Mở khóa tài khoản đã bị khóa (soft delete).</summary>
public sealed record ReactivateUserCommand(Guid UserId, Guid ActorUserId) : ICommand<Success>;
