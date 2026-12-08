using FluentValidation;

namespace Kasio.Application.Leases.Commands.ConfirmLease;

public sealed class ConfirmLeaseCommandValidator : AbstractValidator<ConfirmLeaseCommand>
{
    public ConfirmLeaseCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token xác nhận là bắt buộc.");
    }
}
