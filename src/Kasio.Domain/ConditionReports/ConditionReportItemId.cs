using Kasio.Domain.Common;

namespace Kasio.Domain.ConditionReports;

public readonly record struct ConditionReportItemId(Guid Value)
{
    public static ConditionReportItemId New() => new(Guid.NewGuid());
}
