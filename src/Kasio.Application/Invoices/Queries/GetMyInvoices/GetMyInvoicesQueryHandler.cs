using ErrorOr;
using Kasio.Application.Invoices;
using Kasio.Contracts.Common;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Queries.GetMyInvoices;

public sealed class GetMyInvoicesQueryHandler(IInvoiceRepository invoiceRepository)
    : IRequestHandler<GetMyInvoicesQuery, ErrorOr<PagedResponse<InvoiceResponse>>>
{
    public async Task<ErrorOr<PagedResponse<InvoiceResponse>>> Handle(
        GetMyInvoicesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);
        var renterId = new UserId(request.RenterUserId);

        var invoices = await invoiceRepository.GetPageForRenterAsync(
            renterId, request.Status, request.Search,
            request.Month, request.Year, page, pageSize, cancellationToken);

        var total = await invoiceRepository.CountForRenterAsync(
            renterId, request.Status, request.Search,
            request.Month, request.Year, cancellationToken);

        return new PagedResponse<InvoiceResponse>(
            page, pageSize, total, invoices.Select(InvoiceMapping.ToResponse).ToList());
    }
}
