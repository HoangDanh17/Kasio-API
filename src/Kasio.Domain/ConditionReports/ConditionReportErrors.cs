using ErrorOr;

namespace Kasio.Domain.ConditionReports;

public static class ConditionReportErrors
{
    public static Error InvalidTenant => Error.Validation(
        "ConditionReport.InvalidTenant", "Biên bản phải thuộc một tenant.");

    public static Error InvalidLease => Error.Validation(
        "ConditionReport.InvalidLease", "Biên bản phải gắn với hợp đồng.");

    public static Error InvalidRoom => Error.Validation(
        "ConditionReport.InvalidRoom", "Biên bản phải gắn với phòng.");

    public static Error InvalidActor => Error.Validation(
        "ConditionReport.InvalidActor", "Người tạo biên bản không hợp lệ.");

    public static Error InvalidType => Error.Validation(
        "ConditionReport.InvalidType", "Loại biên bản không hợp lệ.");

    public static Error InvalidItemCount => Error.Validation(
        "ConditionReport.InvalidItemCount", "Biên bản phải có từ 1 đến 50 khu vực.");

    public static Error InvalidArea => Error.Validation(
        "ConditionReport.InvalidArea", "Tên khu vực không hợp lệ.");

    public static Error ItemNoteTooLong => Error.Validation(
        "ConditionReport.ItemNoteTooLong", "Ghi chú khu vực tối đa 1000 ký tự.");

    public static Error NoteTooLong => Error.Validation(
        "ConditionReport.NoteTooLong", "Ghi chú biên bản tối đa 2000 ký tự.");

    public static Error TooManyPhotos => Error.Validation(
        "ConditionReport.TooManyPhotos", "Mỗi khu vực tối đa 10 ảnh.");

    public static Error InvalidPhoto => Error.Validation(
        "ConditionReport.InvalidPhoto", "URL ảnh không hợp lệ.");

    public static Error Locked => Error.Conflict(
        "ConditionReport.Locked", "Biên bản đã khóa, không thể sửa.");

    public static Error InvalidStatusTransition => Error.Conflict(
        "ConditionReport.InvalidStatusTransition", "Không thể chuyển trạng thái biên bản.");

    public static Error NotDueForForceLock => Error.Conflict(
        "ConditionReport.NotDueForForceLock",
        "Chỉ được chốt check-out sau 72 giờ kể từ khi gửi.");

    public static Error NotFound => Error.NotFound(
        "ConditionReport.NotFound", "Biên bản không tồn tại.");

    public static Error CheckInRequired => Error.Conflict(
        "ConditionReport.CheckInRequired",
        "Phải gửi biên bản check-in trước khi ghi nhận bàn giao.");

    public static Error AlreadyExists => Error.Conflict(
        "ConditionReport.AlreadyExists", "Lease đã có biên bản cùng loại.");
}
