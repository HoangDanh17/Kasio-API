using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;

namespace Kasio.Application.Invoices.Queries.GetMyInvoices;

public sealed record GetMyInvoicesQuery(
    Guid RenterUserId,
    InvoiceStatus? Status,
    string? Search,
    int? Month,
    int? Year,
    int Page,
    int PageSize) : IQuery<PagedResponse<InvoiceResponse>>;
