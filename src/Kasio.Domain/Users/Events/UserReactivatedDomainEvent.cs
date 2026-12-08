using Kasio.Domain.Common;

namespace Kasio.Domain.Users.Events;

/// <summary>Tài khoản được mở khóa lại; dữ liệu và quyền cũ được giữ nguyên.</summary>
public sealed record class UserReactivatedDomainEvent(UserId UserId, DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => UserEventTypes.UserReactivated;
}
