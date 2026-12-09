using FluentValidation;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.CreateListing;

public sealed class CreateListingCommandValidator : AbstractValidator<CreateListingCommand>
{
    public CreateListingCommandValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.Title).Length(10, 200);
        RuleFor(x => x.Description).Length(10, 4000);
        RuleFor(x => x.Rent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Deposit).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Area).GreaterThan(0);
        RuleFor(x => x.Amenities).Must(amenities => amenities is null || amenities.Count <= 20);
        RuleForEach(x => x.Amenities).MaximumLength(50);
        RuleFor(x => x.Photos)
            .NotNull()
            .Must(photos => photos.Count is >= 1 and <= 20)
            .WithMessage("Tin đăng phải có từ 1 đến 20 ảnh.");
        RuleForEach(x => x.Photos).ChildRules(photo =>
        {
            photo.RuleFor(item => item.Url).NotEmpty().MaximumLength(500);
        });
    }
}
