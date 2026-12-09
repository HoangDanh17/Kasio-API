using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Common;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Queries.GetInvoices;

public sealed class GetInvoicesQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IInvoiceReadModel readModel)
    : IRequestHandler<GetInvoicesQuery, ErrorOr<PagedResponse<InvoiceResponse>>>
{
    public async Task<ErrorOr<PagedResponse<InvoiceResponse>>> Handle(
        GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var role = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await readModel.GetPageForTenantAsync(
            tenantId.Value, request.Status, request.Search,
            request.Month, request.Year, request.RoomId, page, pageSize, cancellationToken);

        return new PagedResponse<InvoiceResponse>(page, pageSize, total, items);
    }
}
