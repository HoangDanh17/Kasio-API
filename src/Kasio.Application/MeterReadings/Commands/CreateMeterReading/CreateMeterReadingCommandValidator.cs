using FluentValidation;

namespace Kasio.Application.MeterReadings.Commands.CreateMeterReading;

public sealed class CreateMeterReadingCommandValidator : AbstractValidator<CreateMeterReadingCommand>
{
    public CreateMeterReadingCommandValidator()
    {
        RuleFor(x => x.LeaseId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.PeriodYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.PeriodMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.ElectricityPreviousReading).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ElectricityCurrentReading).GreaterThanOrEqualTo(0);
        RuleFor(x => x.WaterPreviousReading).GreaterThanOrEqualTo(0);
        RuleFor(x => x.WaterCurrentReading).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ElectricityUnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.WaterUnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ElectricityPhotoUrl).MaximumLength(500);
        RuleFor(x => x.WaterPhotoUrl).MaximumLength(500);
        RuleFor(x => x.Note).MaximumLength(1000);
        RuleFor(x => x.ElectricityCurrentReading)
            .GreaterThanOrEqualTo(x => x.ElectricityPreviousReading)
            .When(x => !x.MeterReplaced)
            .WithMessage("Chỉ số điện mới không được nhỏ hơn chỉ số trước.");
        RuleFor(x => x.WaterCurrentReading)
            .GreaterThanOrEqualTo(x => x.WaterPreviousReading)
            .When(x => !x.MeterReplaced)
            .WithMessage("Chỉ số nước mới không được nhỏ hơn chỉ số trước.");
        RuleFor(x => x.Note)
            .NotEmpty()
            .When(x => x.MeterReplaced)
            .WithMessage("Thay đồng hồ phải ghi chú lý do.");
        RuleFor(x => x)
            .Must(x => !x.MeterReplaced
                || !string.IsNullOrWhiteSpace(x.ElectricityPhotoUrl)
                || !string.IsNullOrWhiteSpace(x.WaterPhotoUrl))
            .WithMessage("Thay đồng hồ phải đính ảnh đồng hồ.");
    }
}
