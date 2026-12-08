using FluentValidation;

namespace Kasio.Application.Tenants.Commands.CreateTenantWithProperty;

public sealed class PropertyRequestValidator : AbstractValidator<Kasio.Contracts.Tenant.PropertyRequest>
{
    public PropertyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên property là bắt buộc.")
            .MaximumLength(200).WithMessage("Tên property tối đa 200 ký tự.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Địa chỉ property là bắt buộc.")
            .MaximumLength(500).WithMessage("Địa chỉ property tối đa 500 ký tự.");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("Tỉnh/thành phố là bắt buộc.")
            .MaximumLength(100).WithMessage("Tỉnh/thành phố tối đa 100 ký tự.");

        RuleFor(x => x.Ward)
            .NotEmpty().WithMessage("Phường/xã là bắt buộc.")
            .MaximumLength(100).WithMessage("Phường/xã tối đa 100 ký tự.");

        RuleFor(x => x.Rules)
            .MaximumLength(2000).WithMessage("Nội quy tối đa 2000 ký tự.");

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Ghi chú tối đa 2000 ký tự.");
    }
}
