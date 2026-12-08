using FluentValidation;

namespace Kasio.Application.Rooms.Commands.CreateRoom;

public sealed class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomCommandValidator()
    {
        RuleFor(x => x.PropertyId).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã phòng là bắt buộc.")
            .MaximumLength(50).WithMessage("Mã phòng tối đa 50 ký tự.");

        RuleFor(x => x.Area)
            .GreaterThan(0).WithMessage("Diện tích phải lớn hơn 0.")
            .LessThan(1_000_000).WithMessage("Diện tích phải nhỏ hơn 1.000.000 m².");

        RuleFor(x => x.Rent)
            .GreaterThanOrEqualTo(0).WithMessage("Giá thuê không được âm.");

        RuleFor(x => x.Deposit)
            .GreaterThanOrEqualTo(0).WithMessage("Tiền cọc không được âm.");
    }
}
