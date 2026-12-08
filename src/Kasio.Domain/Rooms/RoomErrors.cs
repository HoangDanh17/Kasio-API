using ErrorOr;

namespace Kasio.Domain.Rooms;

public static class RoomErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Room.InvalidTenant",
        description: "Room phải thuộc một tenant.");

    public static Error InvalidProperty => Error.Validation(
        code: "Room.InvalidProperty",
        description: "Room phải thuộc một property.");

    public static Error InvalidCode => Error.Validation(
        code: "Room.InvalidCode",
        description: "Mã phòng không được để trống.");

    public static Error InvalidArea => Error.Validation(
        code: "Room.InvalidArea",
        description: "Diện tích phải lớn hơn 0 và nhỏ hơn 1.000.000 m².");

    public static Error InvalidRent => Error.Validation(
        code: "Room.InvalidRent",
        description: "Giá thuê không hợp lệ.");

    public static Error InvalidDeposit => Error.Validation(
        code: "Room.InvalidDeposit",
        description: "Tiền cọc không hợp lệ.");

    public static Error InvalidStatus => Error.Validation(
        code: "Room.InvalidStatus",
        description: "Trạng thái phòng không hợp lệ.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "Room.InvalidStatusTransition",
        description: "Không thể chuyển Room sang trạng thái này.");

    public static Error CodeExists => Error.Conflict(
        code: "Room.CodeExists",
        description: "Mã phòng đã tồn tại trong property.");

    public static Error LockedByActiveLease => Error.Conflict(
        code: "Room.LockedByActiveLease",
        description: "Phòng đang có hợp đồng hiệu lực; chỉ được sửa ảnh hiện trạng và vật dụng.");

    public static Error NotFound => Error.NotFound(
        code: "Room.NotFound",
        description: "Room không tồn tại.");
}
