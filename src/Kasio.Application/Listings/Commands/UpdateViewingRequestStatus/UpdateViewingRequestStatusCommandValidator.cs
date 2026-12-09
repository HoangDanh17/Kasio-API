using FluentValidation;

namespace Kasio.Application.Listings.Commands.UpdateViewingRequestStatus;

public sealed class UpdateViewingRequestStatusCommandValidator
    : AbstractValidator<UpdateViewingRequestStatusCommand>
{
    public UpdateViewingRequestStatusCommandValidator()
    {
        RuleFor(x => x.ViewingRequestId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.Status).NotEmpty();
    }
}
