using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;

namespace Kasio.Application.Invoices.Queries.GetInvoices;

public sealed record GetInvoicesQuery(
    Guid ActorUserId,
    InvoiceStatus? Status,
    string? Search,
    int? Month,
    int? Year,
    Guid? RoomId,
    int Page,
    int PageSize) : IQuery<PagedResponse<InvoiceResponse>>;
