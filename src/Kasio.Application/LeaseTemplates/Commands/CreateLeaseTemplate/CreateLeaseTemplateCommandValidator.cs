using FluentValidation;

namespace Kasio.Application.LeaseTemplates.Commands.CreateLeaseTemplate;

public sealed class CreateLeaseTemplateCommandValidator : AbstractValidator<CreateLeaseTemplateCommand>
{
    public CreateLeaseTemplateCommandValidator()
    {
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã template là bắt buộc.")
            .MaximumLength(50).WithMessage("Mã template tối đa 50 ký tự.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên template là bắt buộc.")
            .MaximumLength(200).WithMessage("Tên template tối đa 200 ký tự.");
        RuleFor(x => x.Body)
            .NotEmpty().WithMessage("Nội dung template là bắt buộc.");
    }
}
