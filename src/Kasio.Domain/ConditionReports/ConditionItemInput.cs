namespace Kasio.Domain.ConditionReports;

public sealed record ConditionItemInput(
    string Area,
    ConditionLevel Condition,
    string? Note,
    IReadOnlyList<string> PhotoUrls);
