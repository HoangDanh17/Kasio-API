using ErrorOr;

namespace Kasio.Domain.Listings;

public static class ViewingRequestErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "ViewingRequest.InvalidTenant", description: "Yêu cầu xem phòng phải thuộc một nhà trọ.");

    public static Error InvalidListing => Error.Validation(
        code: "ViewingRequest.InvalidListing", description: "Yêu cầu xem phòng phải gắn với một tin đăng.");

    public static Error InvalidName => Error.Validation(
        code: "ViewingRequest.InvalidName", description: "Họ tên phải từ 2 đến 200 ký tự.");

    public static Error InvalidPhone => Error.Validation(
        code: "ViewingRequest.InvalidPhone", description: "Số điện thoại không hợp lệ.");

    public static Error InvalidMessage => Error.Validation(
        code: "ViewingRequest.InvalidMessage", description: "Lời nhắn tối đa 1000 ký tự.");

    public static Error InvalidDesiredAt => Error.Validation(
        code: "ViewingRequest.InvalidDesiredAt", description: "Thời gian mong muốn không hợp lệ.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "ViewingRequest.InvalidStatusTransition", description: "Không thể chuyển trạng thái yêu cầu.");

    public static Error NotFound => Error.NotFound(
        code: "ViewingRequest.NotFound", description: "Yêu cầu xem phòng không tồn tại.");
}
