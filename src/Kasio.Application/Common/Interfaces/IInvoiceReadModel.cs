using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;

namespace Kasio.Application.Common.Interfaces;

public interface IInvoiceReadModel
{
    Task UpsertAsync(InvoiceReadDocument document, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<InvoiceResponse> Items, int Total)> GetPageForTenantAsync(
        Guid tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, int page, int pageSize,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<InvoiceResponse> Items, int Total)> GetPageForRenterAsync(
        Guid renterId, InvoiceStatus? status, string? search,
        int? month, int? year, int page, int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InvoiceRoomResponse>> GetRoomsForTenantAsync(
        Guid tenantId, CancellationToken cancellationToken = default);
}
