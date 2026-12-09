using Kasio.Domain.Common;
using Kasio.Domain.Users;

namespace Kasio.Domain.ConditionReports;

/// <summary>Ảnh hiện trạng; URL do API upload trả về, thời gian do server ghi.</summary>
public sealed class ConditionReportPhoto : Entity<ConditionReportPhotoId>
{
    public string Url { get; private set; } = null!;
    public DateTime UploadedAt { get; private set; }
    public UserId UploadedByUserId { get; private set; }

    private ConditionReportPhoto() { }

    private ConditionReportPhoto(
        ConditionReportPhotoId id,
        string url,
        UserId uploadedByUserId,
        DateTime uploadedAt)
    {
        Id = id;
        Url = url;
        UploadedByUserId = uploadedByUserId;
        UploadedAt = uploadedAt;
    }

    public static ConditionReportPhoto Create(string url, UserId uploadedByUserId, DateTime utcNow) =>
        new(ConditionReportPhotoId.New(), url.Trim(), uploadedByUserId, utcNow);
}
