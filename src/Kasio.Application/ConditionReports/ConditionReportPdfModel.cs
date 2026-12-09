#pragma warning disable MA0048
using Kasio.Domain.ConditionReports;

namespace Kasio.Application.ConditionReports;

/// <summary>Model PDF biên bản; không chứa khấu trừ/hoàn cọc vì xử lý ngoài hệ thống.</summary>
public sealed record ConditionReportPdfModel(
    string ReportId,
    string TenantName,
    string PropertyName,
    string RoomCode,
    string LeaseId,
    string Type,
    string Status,
    string RenterName,
    string? Note,
    string? RenterDisputeReason,
    bool UnconfirmedCheckout,
    DateTime CreatedAt,
    DateTime? SubmittedAt,
    DateTime? LockedAt,
    IReadOnlyList<ConditionReportPdfItem> Items);

public sealed record ConditionReportPdfItem(
    string Area,
    string Condition,
    string? Note,
    IReadOnlyList<string> PhotoUrls);
