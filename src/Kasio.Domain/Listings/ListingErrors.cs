using ErrorOr;

namespace Kasio.Domain.Listings;

public static class ListingErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Listing.InvalidTenant", description: "Tin đăng phải thuộc một nhà trọ.");

    public static Error InvalidRoom => Error.Validation(
        code: "Listing.InvalidRoom", description: "Tin đăng phải gắn với một phòng.");

    public static Error InvalidProperty => Error.Validation(
        code: "Listing.InvalidProperty", description: "Tin đăng phải gắn với một cơ sở.");

    public static Error RoomNotVacant => Error.Conflict(
        code: "Listing.RoomNotVacant", description: "Chỉ có thể đăng tin cho phòng đang trống.");

    public static Error AlreadyExists => Error.Conflict(
        code: "Listing.AlreadyExists", description: "Phòng này đã có tin đang hoạt động.");

    public static Error InvalidTitle => Error.Validation(
        code: "Listing.InvalidTitle", description: "Tiêu đề phải từ 10 đến 200 ký tự.");

    public static Error InvalidDescription => Error.Validation(
        code: "Listing.InvalidDescription", description: "Mô tả phải từ 10 đến 4000 ký tự.");

    public static Error InvalidMoney => Error.Validation(
        code: "Listing.InvalidMoney", description: "Giá thuê và tiền cọc không hợp lệ.");

    public static Error InvalidArea => Error.Validation(
        code: "Listing.InvalidArea", description: "Diện tích phải lớn hơn 0.");

    public static Error InvalidAmenities => Error.Validation(
        code: "Listing.InvalidAmenities", description: "Danh sách tiện nghi không hợp lệ.");

    public static Error InvalidPhotos => Error.Validation(
        code: "Listing.InvalidPhotos", description: "Tin đăng phải có từ 1 đến 20 ảnh hợp lệ.");

    public static Error PendingRevisionExists => Error.Conflict(
        code: "Listing.PendingRevisionExists", description: "Tin đang có một bản sửa chờ duyệt.");

    public static Error NoPendingRevision => Error.Conflict(
        code: "Listing.NoPendingRevision", description: "Tin không có bản sửa chờ duyệt.");

    public static Error Closed => Error.Conflict(
        code: "Listing.Closed", description: "Tin đã đóng, không thể sửa.");

    public static Error InvalidStatusTransition => Error.Conflict(
        code: "Listing.InvalidStatusTransition", description: "Không thể chuyển tin sang trạng thái này.");

    public static Error InvalidRejectReason => Error.Validation(
        code: "Listing.InvalidRejectReason", description: "Vui lòng nhập lý do từ chối.");

    public static Error NotFound => Error.NotFound(
        code: "Listing.NotFound", description: "Tin đăng không tồn tại.");
}
