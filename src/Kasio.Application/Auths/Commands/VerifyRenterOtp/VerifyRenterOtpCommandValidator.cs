using FluentValidation;

namespace Kasio.Application.Auths.Commands.VerifyRenterOtp;

public sealed class VerifyRenterOtpCommandValidator
    : AbstractValidator<VerifyRenterOtpCommand>
{
    public VerifyRenterOtpCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Email là bắt buộc.")
            .EmailAddress().WithMessage("Email không hợp lệ.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.");

        RuleFor(command => command.Code)
            .NotEmpty().WithMessage("Mã OTP là bắt buộc.")
            .Length(RenterOtpPolicy.CodeLength)
            .WithMessage($"Mã OTP phải có {RenterOtpPolicy.CodeLength} chữ số.")
            .Matches("^[0-9]{6}$").WithMessage("Mã OTP chỉ gồm 6 chữ số.");
    }
}
