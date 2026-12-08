using FluentValidation;

namespace Kasio.Application.Auths.Commands.RequestRenterOtp;

public sealed class RequestRenterOtpCommandValidator
    : AbstractValidator<RequestRenterOtpCommand>
{
    public RequestRenterOtpCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Email là bắt buộc.")
            .EmailAddress().WithMessage("Email không hợp lệ.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.");
    }
}
