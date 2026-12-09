namespace Kasio.Domain.ConditionReports.Events;

public static class ConditionReportEventTypes
{
    public const string Created = "ConditionReport.Created";
    public const string Updated = "ConditionReport.Updated";
    public const string Submitted = "ConditionReport.Submitted";
    public const string RenterConfirmed = "ConditionReport.RenterConfirmed";
    public const string RenterDisputed = "ConditionReport.RenterDisputed";
    public const string Locked = "ConditionReport.Locked";
}
