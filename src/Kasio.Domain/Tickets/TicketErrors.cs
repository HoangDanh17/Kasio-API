using ErrorOr;

namespace Kasio.Domain.Tickets;

public static class TicketErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Ticket.InvalidTenant",
        description: "Ticket phải thuộc một nhà trọ.");

    public static Error InvalidRoom => Error.Validation(
        code: "Ticket.InvalidRoom",
        description: "Ticket phải gắn với một phòng.");

    public static Error InvalidRequester => Error.Validation(
        code: "Ticket.InvalidRequester",
        description: "Ticket phải có người gửi.");

    public static Error InvalidTitle => Error.Validation(
        code: "Ticket.InvalidTitle",
        description: "Tiêu đề ticket không hợp lệ.");

    public static Error InvalidDescription => Error.Validation(
        code: "Ticket.InvalidDescription",
        description: "Mô tả ticket không hợp lệ.");

    public static Error InvalidStatus => Error.Validation(
        code: "Ticket.InvalidStatus",
        description: "Trạng thái ticket không hợp lệ.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "Ticket.InvalidStatusTransition",
        description: "Không thể chuyển ticket sang trạng thái này.");

    public static Error NotFound => Error.NotFound(
        code: "Ticket.NotFound",
        description: "Ticket không tồn tại.");
}
