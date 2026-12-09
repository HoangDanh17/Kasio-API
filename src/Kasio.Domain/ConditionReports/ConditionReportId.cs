using Kasio.Domain.Common;

namespace Kasio.Domain.ConditionReports;

public readonly record struct ConditionReportId(Guid Value)
{
    public static ConditionReportId New() => new(Guid.NewGuid());
}
