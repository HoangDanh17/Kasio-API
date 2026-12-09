using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Common;
using Kasio.Contracts.Invoice;
using MediatR;

namespace Kasio.Application.Invoices.Queries.GetMyInvoices;

public sealed class GetMyInvoicesQueryHandler(IInvoiceReadModel readModel)
    : IRequestHandler<GetMyInvoicesQuery, ErrorOr<PagedResponse<InvoiceResponse>>>
{
    public async Task<ErrorOr<PagedResponse<InvoiceResponse>>> Handle(
        GetMyInvoicesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await readModel.GetPageForRenterAsync(
            request.RenterUserId, request.Status, request.Search,
            request.Month, request.Year, page, pageSize, cancellationToken);

        return new PagedResponse<InvoiceResponse>(page, pageSize, total, items);
    }
}
