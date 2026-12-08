using ErrorOr;

namespace Kasio.Domain.Leases;

public static class LeaseErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Lease.InvalidTenant",
        description: "Lease phải thuộc một tenant.");

    public static Error InvalidRoom => Error.Validation(
        code: "Lease.InvalidRoom",
        description: "Lease phải thuộc một room.");

    public static Error InvalidRenter => Error.Validation(
        code: "Lease.InvalidRenter",
        description: "Thông tin người thuê không hợp lệ.");

    public static Error InvalidDates => Error.Validation(
        code: "Lease.InvalidDates",
        description: "Ngày bắt đầu phải trước ngày kết thúc.");

    public static Error InvalidMoney => Error.Validation(
        code: "Lease.InvalidMoney",
        description: "Giá thuê/tiền cọc không hợp lệ.");

    public static Error InvalidBillingCycle => Error.Validation(
        code: "Lease.InvalidBillingCycle",
        description: "Chu kỳ thanh toán không hợp lệ.");

    public static Error InvalidPaymentDueDay => Error.Validation(
        code: "Lease.InvalidPaymentDueDay",
        description: "Ngày đến hạn phải từ 1 đến 28.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "Lease.InvalidStatusTransition",
        description: "Không thể chuyển Lease sang trạng thái này.");

    public static Error InvitationExpired => Error.Unauthorized(
        code: "Lease.InvitationExpired",
        description: "Link xác nhận đã hết hạn hoặc đã được sử dụng.");

    public static Error NotFound => Error.NotFound(
        code: "Lease.NotFound",
        description: "Lease không tồn tại.");

    public static Error RoomNotVacant => Error.Conflict(
        code: "Lease.RoomNotVacant",
        description: "Room không còn trống.");

    public static Error TemplateNotPublished => Error.Conflict(
        code: "Lease.TemplateNotPublished",
        description: "Template chưa được publish.");

    public static Error VersionNotFound => Error.NotFound(
        code: "Lease.VersionNotFound",
        description: "Không tìm thấy bản hợp đồng đã tạo.");
}
