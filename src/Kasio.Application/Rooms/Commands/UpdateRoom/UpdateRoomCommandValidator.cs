using FluentValidation;
using Kasio.Domain.Rooms;

namespace Kasio.Application.Rooms.Commands.UpdateRoom;

public sealed class UpdateRoomCommandValidator : AbstractValidator<UpdateRoomCommand>
{
    public UpdateRoomCommandValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty();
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

        RuleFor(x => x.Status)
            .Must(IsValidStatus)
            .WithMessage("Trạng thái phòng không hợp lệ.");
    }

    private static bool IsValidStatus(string? value) =>
        Enum.TryParse<RoomStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status);
}
