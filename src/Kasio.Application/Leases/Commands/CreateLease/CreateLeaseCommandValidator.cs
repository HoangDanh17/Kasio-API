using FluentValidation;

namespace Kasio.Application.Leases.Commands.CreateLease;

public sealed class CreateLeaseCommandValidator : AbstractValidator<CreateLeaseCommand>
{
    public CreateLeaseCommandValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty();
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();

        RuleFor(x => x.RenterFullName)
            .NotEmpty().WithMessage("Họ tên người thuê là bắt buộc.")
            .MaximumLength(200);
        RuleFor(x => x.RenterEmail)
            .NotEmpty().WithMessage("Email người thuê là bắt buộc.")
            .EmailAddress().WithMessage("Email người thuê không hợp lệ.")
            .MaximumLength(256);
        RuleFor(x => x.RenterPhone)
            .NotEmpty().WithMessage("Số điện thoại người thuê là bắt buộc.")
            .Matches(@"^\+?\d{10,12}$").WithMessage("Số điện thoại không hợp lệ.");
        RuleFor(x => x.RenterAddress)
            .NotEmpty().WithMessage("Địa chỉ người thuê là bắt buộc.")
            .MaximumLength(500);
        RuleFor(x => x.RenterDob)
            .Must(dob => dob <= DateTime.UtcNow).WithMessage("Ngày sinh không được ở tương lai.");

        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate).WithMessage("Ngày bắt đầu phải trước ngày kết thúc.");

        RuleFor(x => x.Rent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Deposit).GreaterThanOrEqualTo(0);

        RuleFor(x => x.BillingCycle)
            .NotEmpty().WithMessage("Chu kỳ thanh toán là bắt buộc.")
            .MaximumLength(50);

        RuleFor(x => x.PaymentDueDay)
            .InclusiveBetween(1, 28).WithMessage("Ngày đến hạn phải từ 1 đến 28.");
    }
}
