using Kasio.Domain.Common;

namespace Kasio.Domain.ConditionReports;

public readonly record struct ConditionReportPhotoId(Guid Value)
{
    public static ConditionReportPhotoId New() => new(Guid.NewGuid());
}
