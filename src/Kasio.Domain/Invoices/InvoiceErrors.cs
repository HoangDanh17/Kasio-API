using ErrorOr;

namespace Kasio.Domain.Invoices;

public static class InvoiceErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Invoice.InvalidTenant",
        description: "Hóa đơn phải thuộc một nhà trọ.");

    public static Error InvalidLease => Error.Validation(
        code: "Invoice.InvalidLease",
        description: "Hóa đơn phải gắn với một hợp đồng.");

    public static Error InvalidPeriod => Error.Validation(
        code: "Invoice.InvalidPeriod",
        description: "Kỳ hóa đơn không hợp lệ.");

    public static Error InvalidAmount => Error.Validation(
        code: "Invoice.InvalidAmount",
        description: "Số tiền hóa đơn không hợp lệ.");

    public static Error InvalidMeterReading => Error.Validation(
        code: "Invoice.InvalidMeterReading",
        description: "Chỉ số điện/nước tháng này không được nhỏ hơn tháng trước.");

    public static Error InvalidDisputeResponse => Error.Validation(
        code: "Invoice.InvalidDisputeResponse",
        description: "Vui lòng nhập nội dung phản hồi cho người thuê.");

    public static Error InvalidExtensionDays => Error.Validation(
        code: "Invoice.InvalidExtensionDays",
        description: "Số ngày gia hạn phải từ 1 đến 90 ngày.");

    public static Error CannotExtendInvoice => Error.Conflict(
        code: "Invoice.CannotExtendInvoice",
        description: "Không thể gia hạn hóa đơn đã thanh toán hoặc đã hủy.");

    public static Error InvalidDueDate => Error.Validation(
        code: "Invoice.InvalidDueDate",
        description: "Ngày đến hạn không hợp lệ.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "Invoice.InvalidStatusTransition",
        description: "Không thể chuyển hóa đơn sang trạng thái này.");

    public static Error InvoiceNotDueForAutoIssue => Error.Conflict(
        code: "Invoice.InvoiceNotDueForAutoIssue",
        description: "Hóa đơn chưa đủ 72 giờ để tự phát hành.");

    public static Error NotFound => Error.NotFound(
        code: "Invoice.NotFound",
        description: "Hóa đơn không tồn tại.");

    public static Error AlreadyExists => Error.Conflict(
        code: "Invoice.AlreadyExists",
        description: "Kỳ này đã có hóa đơn cho hợp đồng.");
}
