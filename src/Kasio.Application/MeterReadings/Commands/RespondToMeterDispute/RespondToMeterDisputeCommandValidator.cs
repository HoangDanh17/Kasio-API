using FluentValidation;

namespace Kasio.Application.MeterReadings.Commands.RespondToMeterDispute;

public sealed class RespondToMeterDisputeCommandValidator
    : AbstractValidator<RespondToMeterDisputeCommand>
{
    public RespondToMeterDisputeCommandValidator()
    {
        RuleFor(x => x.MeterReadingId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.Response)
            .NotEmpty().WithMessage("Vui lòng nhập nội dung phản hồi cho người thuê.")
            .MaximumLength(1000);
    }
}
