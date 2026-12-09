using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Notifications;

/// <summary>Thông báo in-app cho một người dùng; link trỏ tới màn hình xử lý liên quan.</summary>
public sealed class Notification : AggregateRoot<NotificationId>
{
    public UserId UserId { get; private set; }
    public TenantId? TenantId { get; private set; }
    public string Type { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public string? Link { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    private Notification() { }

    private Notification(
        NotificationId id,
        UserId userId,
        TenantId? tenantId,
        string type,
        string title,
        string body,
        string? link,
        DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        TenantId = tenantId;
        Type = type;
        Title = title;
        Body = body;
        Link = link;
        CreatedAt = createdAt;
    }

    public static Notification Create(
        UserId userId,
        TenantId? tenantId,
        string type,
        string title,
        string body,
        string? link = null,
        DateTime? createdAt = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);

        return new Notification(
            NotificationId.New(),
            userId,
            tenantId,
            type.Trim(),
            title.Trim(),
            body.Trim(),
            string.IsNullOrWhiteSpace(link) ? null : link.Trim(),
            createdAt ?? DateTime.UtcNow);
    }

    public void MarkRead(DateTime utcNow)
    {
        if (IsRead)
            return;

        IsRead = true;
        ReadAt = utcNow;
    }
}
