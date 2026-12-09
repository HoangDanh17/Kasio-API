using Kasio.Domain.Common;
using Kasio.Domain.Users;

namespace Kasio.Domain.ConditionReports;

/// <summary>Một khu vực trong biên bản: tình trạng, ghi chú, ảnh.</summary>
public sealed class ConditionReportItem : Entity<ConditionReportItemId>
{
    public string Area { get; private set; } = null!;
    public ConditionLevel Condition { get; private set; }
    public string? Note { get; private set; }
    public int SortOrder { get; private set; }

    private readonly List<ConditionReportPhoto> _photos = [];
    public IReadOnlyList<ConditionReportPhoto> Photos => _photos;

    private ConditionReportItem() { }

    private ConditionReportItem(
        ConditionReportItemId id,
        string area,
        ConditionLevel condition,
        string? note,
        int sortOrder)
    {
        Id = id;
        Area = area;
        Condition = condition;
        Note = note;
        SortOrder = sortOrder;
    }

    public static ConditionReportItem Create(
        string area,
        ConditionLevel condition,
        string? note,
        int sortOrder,
        IEnumerable<string> photoUrls,
        UserId uploadedByUserId,
        DateTime utcNow)
    {
        var item = new ConditionReportItem(
            ConditionReportItemId.New(),
            area.Trim(),
            condition,
            NormalizeNote(note),
            sortOrder);

        foreach (var url in photoUrls
                     .Where(url => !string.IsNullOrWhiteSpace(url))
                     .Select(url => url.Trim())
                     .Distinct(StringComparer.Ordinal))
        {
            item._photos.Add(ConditionReportPhoto.Create(url, uploadedByUserId, utcNow));
        }

        return item;
    }

    private static string? NormalizeNote(string? note) =>
        string.IsNullOrWhiteSpace(note) ? null : note.Trim();
}
