using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Invoices.Events;

public sealed record class InvoiceMarkedOverdueDomainEvent(
    InvoiceId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    RoomId RoomId,
    int PeriodYear,
    int PeriodMonth,
    DateOnly DueDate,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => InvoiceEventTypes.MarkedOverdue;
}
