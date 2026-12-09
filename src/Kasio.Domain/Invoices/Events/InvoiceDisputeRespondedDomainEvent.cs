using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Invoices.Events;

public sealed record class InvoiceDisputeRespondedDomainEvent(
    InvoiceId Id,
    TenantId TenantId,
    LeaseId LeaseId,
    RoomId RoomId,
    int PeriodYear,
    int PeriodMonth,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => InvoiceEventTypes.DisputeResponded;
}
