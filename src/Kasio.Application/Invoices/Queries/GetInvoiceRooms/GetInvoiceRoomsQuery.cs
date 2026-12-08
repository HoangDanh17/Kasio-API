using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Invoice;

namespace Kasio.Application.Invoices.Queries.GetInvoiceRooms;

public sealed record GetInvoiceRoomsQuery(Guid ActorUserId) : IQuery<IReadOnlyList<InvoiceRoomResponse>>;
