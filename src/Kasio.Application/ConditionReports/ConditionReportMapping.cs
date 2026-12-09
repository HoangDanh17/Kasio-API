#pragma warning disable MA0048
using Kasio.Contracts.ConditionReport;
using Kasio.Domain.ConditionReports;

namespace Kasio.Application.ConditionReports;

internal static class ConditionReportMapping
{
    public static ConditionReportResponse ToResponse(ConditionReport report) =>
        new(
            report.Id.Value,
            report.TenantId.Value,
            report.LeaseId.Value,
            report.RoomId.Value,
            report.Type.ToString(),
            report.Status.ToString(),
            report.Note,
            report.Items
                .OrderBy(item => item.SortOrder)
                .Select(item => new ConditionReportItemResponse(
                    item.Id.Value,
                    item.Area,
                    item.Condition.ToString(),
                    item.Note,
                    item.SortOrder,
                    item.Photos
                        .OrderBy(photo => photo.UploadedAt)
                        .Select(photo => new ConditionReportPhotoResponse(
                            photo.Id.Value,
                            photo.Url,
                            photo.UploadedAt,
                            photo.UploadedByUserId.Value))
                        .ToList()))
                .ToList(),
            report.CreatedByUserId.Value,
            report.CreatedAt,
            report.UpdatedAt,
            report.SubmittedAt,
            report.DisputedAt,
            report.LockedAt,
            report.RenterDisputeReason,
            report.UnconfirmedCheckout);

    public static ConditionItemInput ToInput(ConditionItemRequest item) =>
        new(
            item.Area,
            ParseCondition(item.Condition),
            item.Note,
            item.PhotoUrls ?? []);

    public static ConditionReportType ParseType(string value) =>
        Enum.TryParse<ConditionReportType>(value, ignoreCase: true, out var parsed)
        && Enum.IsDefined(parsed)
            ? parsed
            : throw new ArgumentException("Loại biên bản không hợp lệ.", nameof(value));

    private static ConditionLevel ParseCondition(string value) =>
        Enum.TryParse<ConditionLevel>(value, ignoreCase: true, out var parsed)
        && Enum.IsDefined(parsed)
            ? parsed
            : ConditionLevel.Good;
}
