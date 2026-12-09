#pragma warning disable MA0048
using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.ConditionReports.Events;

public sealed record ConditionReportCreatedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.Created;
}

public sealed record ConditionReportUpdatedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.Updated;
}

public sealed record ConditionReportSubmittedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.Submitted;
}

public sealed record ConditionReportRenterConfirmedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.RenterConfirmed;
}

public sealed record ConditionReportRenterDisputedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    string? Reason,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.RenterDisputed;
}

public sealed record ConditionReportLockedDomainEvent(
    ConditionReportId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    ConditionReportType Type,
    bool UnconfirmedCheckout,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => ConditionReportEventTypes.Locked;
}
