#pragma warning disable MA0048
namespace Kasio.Contracts.ConditionReport;

public sealed record ConditionReportResponse(
    Guid Id,
    Guid TenantId,
    Guid LeaseId,
    Guid RoomId,
    string Type,
    string Status,
    string? Note,
    IReadOnlyList<ConditionReportItemResponse> Items,
    Guid CreatedByUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? SubmittedAt,
    DateTime? DisputedAt,
    DateTime? LockedAt,
    string? RenterDisputeReason,
    bool UnconfirmedCheckout);

public sealed record ConditionReportItemResponse(
    Guid Id,
    string Area,
    string Condition,
    string? Note,
    int SortOrder,
    IReadOnlyList<ConditionReportPhotoResponse> Photos);

public sealed record ConditionReportPhotoResponse(
    Guid Id,
    string Url,
    DateTime UploadedAt,
    Guid UploadedByUserId);

public sealed record CreateConditionReportRequest(
    Guid LeaseId,
    string Type,
    string? Note,
    IReadOnlyList<ConditionItemRequest>? Items);

public sealed record UpdateConditionReportRequest(
    string? Note,
    IReadOnlyList<ConditionItemRequest> Items);

public sealed record ConditionItemRequest(
    string Area,
    string Condition,
    string? Note,
    IReadOnlyList<string>? PhotoUrls);

public sealed record DisputeConditionReportRequest(string? Reason);
