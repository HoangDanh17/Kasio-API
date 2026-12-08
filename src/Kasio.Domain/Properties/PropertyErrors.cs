using ErrorOr;

namespace Kasio.Domain.Properties;

public static class PropertyErrors
{
    public static Error InvalidTenant => Error.Validation(
        code: "Property.InvalidTenant",
        description: "Property phải thuộc một tenant.");

    public static Error InvalidName => Error.Validation(
        code: "Property.InvalidName",
        description: "Tên property không được để trống.");

    public static Error InvalidAddress => Error.Validation(
        code: "Property.InvalidAddress",
        description: "Địa chỉ property không được để trống.");

    public static Error InvalidProvince => Error.Validation(
        code: "Property.InvalidProvince",
        description: "Tỉnh/thành phố không được để trống.");

    public static Error InvalidWard => Error.Validation(
        code: "Property.InvalidWard",
        description: "Phường/xã không được để trống.");

    public static Error RulesTooLong => Error.Validation(
        code: "Property.RulesTooLong",
        description: "Nội quy tối đa 2000 ký tự.");

    public static Error NotesTooLong => Error.Validation(
        code: "Property.NotesTooLong",
        description: "Ghi chú tối đa 2000 ký tự.");

    public static Error Archived => Error.Conflict(
        code: "Property.Archived",
        description: "Property đã lưu trữ, không thể sửa.");

    public static Error NotFound => Error.NotFound(
        code: "Property.NotFound",
        description: "Property không tồn tại.");
}
