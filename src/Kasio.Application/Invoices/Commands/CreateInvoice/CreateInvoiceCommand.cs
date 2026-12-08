using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Invoice;

namespace Kasio.Application.Invoices.Commands.CreateInvoice;

public sealed record CreateInvoiceCommand(
    Guid LeaseId,
    int PeriodYear,
    int PeriodMonth,
    long RoomRent,
    long Electricity,
    long Water,
    long ServiceFee,
    long OtherFee,
    DateOnly DueDate,
    string? Note,
    decimal ElectricityUsage,
    decimal WaterUsage,
    long ElectricityUnitPrice,
    long WaterUnitPrice,
    decimal ElectricityPreviousReading,
    decimal ElectricityCurrentReading,
    decimal WaterPreviousReading,
    decimal WaterCurrentReading,
    Guid ActorUserId) : ICommand<InvoiceResponse>;
