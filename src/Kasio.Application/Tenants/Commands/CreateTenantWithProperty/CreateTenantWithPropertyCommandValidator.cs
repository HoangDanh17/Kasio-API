using FluentValidation;

namespace Kasio.Application.Tenants.Commands.CreateTenantWithProperty;

public sealed class CreateTenantWithPropertyCommandValidator : AbstractValidator<CreateTenantWithPropertyCommand>
{
    public CreateTenantWithPropertyCommandValidator()
    {
        RuleFor(x => x.TenantName)
            .NotEmpty().WithMessage("Tên tenant là bắt buộc.")
            .MaximumLength(200).WithMessage("Tên tenant tối đa 200 ký tự.");

        RuleFor(x => x.Property)
            .NotNull().WithMessage("Thông tin property là bắt buộc.")
            .SetValidator(new PropertyRequestValidator());

        RuleFor(x => x.Owner)
            .NotNull().WithMessage("Thông tin owner là bắt buộc.")
            .SetValidator(new OwnerRequestValidator());

        RuleFor(x => x.ActorUserId)
            .NotEmpty();
    }
}
