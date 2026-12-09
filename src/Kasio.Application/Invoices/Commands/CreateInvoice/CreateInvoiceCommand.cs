using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Invoice;

namespace Kasio.Application.Invoices.Commands.CreateInvoice;

public sealed record CreateInvoiceCommand(
    Guid LeaseId,
    Guid MeterReadingId,
    long RoomRent,
    long ServiceFee,
    long OtherFee,
    DateOnly DueDate,
    string? Note,
    Guid ActorUserId) : ICommand<InvoiceResponse>;
