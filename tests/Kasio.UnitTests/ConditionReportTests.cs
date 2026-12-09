using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class ConditionReportTests
{
    [Fact]
    public void Create_uses_default_areas_and_starts_as_draft()
    {
        var report = CreateReport(ConditionReportType.CheckIn);

        Assert.Equal(ConditionReportStatus.Draft, report.Status);
        Assert.Equal(ConditionReport.DefaultAreas.Count, report.Items.Count);
        Assert.All(report.Items, item => Assert.Equal(ConditionLevel.Good, item.Condition));
    }

    [Fact]
    public void Submit_then_confirm_locks_report_and_blocks_further_edit()
    {
        var report = CreateReport(ConditionReportType.CheckIn);

        Assert.False(report.Submit(UserId.New()).IsError);
        Assert.Equal(ConditionReportStatus.PendingRenter, report.Status);

        Assert.False(report.ConfirmByRenter().IsError);
        Assert.Equal(ConditionReportStatus.Locked, report.Status);
        Assert.NotNull(report.LockedAt);

        var update = report.Update("Không được sửa", [], UserId.New());
        Assert.True(update.IsError);
        Assert.Equal("ConditionReport.Locked", update.FirstError.Code);
    }

    [Fact]
    public void Checkout_can_only_be_force_locked_after_72_hours()
    {
        var report = CreateReport(ConditionReportType.CheckOut);
        report.Submit(UserId.New());

        var early = report.ForceLockCheckout(DateTime.UtcNow);
        Assert.True(early.IsError);
        Assert.Equal("ConditionReport.NotDueForForceLock", early.FirstError.Code);

        var locked = report.ForceLockCheckout(DateTime.UtcNow.AddHours(73));
        Assert.False(locked.IsError);
        Assert.Equal(ConditionReportStatus.Locked, report.Status);
        Assert.True(report.UnconfirmedCheckout);
    }

    private static ConditionReport CreateReport(ConditionReportType type)
    {
        var created = ConditionReport.Create(
            TenantId.New(),
            LeaseId.New(),
            RoomId.New(),
            type,
            note: null,
            UserId.New());

        Assert.False(created.IsError);
        return created.Value;
    }
}
