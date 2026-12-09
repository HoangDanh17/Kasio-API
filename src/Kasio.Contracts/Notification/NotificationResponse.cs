namespace Kasio.Contracts.Notification;

public sealed record NotificationResponse(
    Guid Id,
    string Type,
    string Title,
    string Body,
    string? Link,
    bool IsRead,
    DateTime CreatedAt,
    DateTime? ReadAt);
