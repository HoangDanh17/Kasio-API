using FluentValidation;

namespace Kasio.Application.Leases.Commands.RenewLease;

public sealed class RenewLeaseCommandValidator : AbstractValidator<RenewLeaseCommand>
{
    public RenewLeaseCommandValidator()
    {
        RuleFor(x => x.LeaseId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty();
        RuleFor(x => x.Rent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Reason).MaximumLength(1000);
    }
}
