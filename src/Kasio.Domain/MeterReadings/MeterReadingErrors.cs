using ErrorOr;

namespace Kasio.Domain.MeterReadings;

public static class MeterReadingErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "MeterReading.InvalidTenant",
        description: "Chỉ số phải thuộc một nhà trọ.");

    public static Error InvalidLease => Error.Validation(
        code: "MeterReading.InvalidLease",
        description: "Chỉ số phải gắn với một hợp đồng.");

    public static Error InvalidRoom => Error.Validation(
        code: "MeterReading.InvalidRoom",
        description: "Chỉ số phải gắn với một phòng.");

    public static Error InvalidPeriod => Error.Validation(
        code: "MeterReading.InvalidPeriod",
        description: "Kỳ chỉ số không hợp lệ.");

    public static Error InvalidReading => Error.Validation(
        code: "MeterReading.InvalidReading",
        description: "Chỉ số mới không được nhỏ hơn chỉ số trước.");

    public static Error InvalidMeterReplacement => Error.Validation(
        code: "MeterReading.InvalidMeterReplacement",
        description: "Khi thay đồng hồ phải nhập chỉ số mới bắt đầu lại, ghi chú và ảnh đồng hồ.");

    public static Error InvalidAmount => Error.Validation(
        code: "MeterReading.InvalidAmount",
        description: "Đơn giá điện/nước không hợp lệ.");

    public static Error InvalidPhoto => Error.Validation(
        code: "MeterReading.InvalidPhoto",
        description: "Ảnh đồng hồ không hợp lệ.");

    public static Error InvalidNote => Error.Validation(
        code: "MeterReading.InvalidNote",
        description: "Ghi chú chỉ số tối đa 1000 ký tự.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "MeterReading.InvalidStatusTransition",
        description: "Không thể chuyển chỉ số sang trạng thái này.");

    public static Error InvalidDisputeReason => Error.Validation(
        code: "MeterReading.InvalidDisputeReason",
        description: "Vui lòng nhập lý do phản hồi chỉ số.");

    public static Error InvalidOwnerResponse => Error.Validation(
        code: "MeterReading.InvalidOwnerResponse",
        description: "Vui lòng nhập nội dung phản hồi cho người thuê.");

    public static Error NotReadyForInvoice => Error.Conflict(
        code: "MeterReading.NotReadyForInvoice",
        description: "Chỉ số chưa được người thuê xác nhận và chưa quá 72 giờ.");

    public static Error NotFound => Error.NotFound(
        code: "MeterReading.NotFound",
        description: "Chỉ số không tồn tại.");

    public static Error AlreadyExists => Error.Conflict(
        code: "MeterReading.AlreadyExists",
        description: "Kỳ này đã có chỉ số cho hợp đồng.");
}
