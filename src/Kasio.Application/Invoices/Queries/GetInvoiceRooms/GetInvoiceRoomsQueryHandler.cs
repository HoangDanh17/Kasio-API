using ErrorOr;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Queries.GetInvoiceRooms;

public sealed class GetInvoiceRoomsQueryHandler(
    IUserRepository userRepository,
    IInvoiceRepository invoiceRepository)
    : IRequestHandler<GetInvoiceRoomsQuery, ErrorOr<IReadOnlyList<InvoiceRoomResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<InvoiceRoomResponse>>> Handle(
        GetInvoiceRoomsQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var rooms = await invoiceRepository.GetRoomsForTenantAsync(tenantId, cancellationToken);

        return rooms
            .Select(room => new InvoiceRoomResponse(room.RoomId, room.RoomCode))
            .ToList();
    }
}
