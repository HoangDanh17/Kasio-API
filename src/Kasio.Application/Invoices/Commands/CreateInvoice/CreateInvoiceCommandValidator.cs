using FluentValidation;

namespace Kasio.Application.Invoices.Commands.CreateInvoice;

public sealed class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.LeaseId).NotEmpty();
        RuleFor(x => x.MeterReadingId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.RoomRent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ServiceFee).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OtherFee).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DueDate).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(1000);
    }
}
