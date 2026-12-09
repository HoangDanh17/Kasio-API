using FluentValidation;

namespace Kasio.Application.MeterReadings.Commands.DisputeMeterReading;

public sealed class DisputeMeterReadingCommandValidator : AbstractValidator<DisputeMeterReadingCommand>
{
    public DisputeMeterReadingCommandValidator()
    {
        RuleFor(x => x.MeterReadingId).NotEmpty();
        RuleFor(x => x.RenterUserId).NotEmpty();
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Vui lòng nhập lý do phản hồi chỉ số.")
            .MaximumLength(1000);
    }
}
