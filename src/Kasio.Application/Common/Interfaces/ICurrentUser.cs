namespace Kasio.Application.Common.Interfaces;

/// <summary>Người dùng đang thực hiện request hiện tại, nếu có.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
}
