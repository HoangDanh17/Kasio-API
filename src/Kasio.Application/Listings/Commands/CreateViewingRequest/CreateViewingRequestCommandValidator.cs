using FluentValidation;

namespace Kasio.Application.Listings.Commands.CreateViewingRequest;

public sealed class CreateViewingRequestCommandValidator
    : AbstractValidator<CreateViewingRequestCommand>
{
    public CreateViewingRequestCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.Name).Length(2, 200);
        RuleFor(x => x.Phone).Matches(@"^\+?\d{10,12}$");
        RuleFor(x => x.Message).MaximumLength(1000);
        RuleFor(x => x.DesiredAt)
            .Must(value => value is null || value > DateTime.UtcNow)
            .WithMessage("Thời gian mong muốn phải ở tương lai.");
    }
}
