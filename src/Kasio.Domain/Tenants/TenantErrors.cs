using ErrorOr;

namespace Kasio.Domain.Tenants;

public static class TenantErrors
{
    public static Error InvalidName => Error.Validation(
        code: "Tenant.InvalidName",
        description: "Tên tenant không được để trống.");

    public static Error NotFound => Error.NotFound(
        code: "Tenant.NotFound",
        description: "Tenant không tồn tại.");

    public static Error AlreadyHasOwner => Error.Conflict(
        code: "Tenant.AlreadyHasOwner",
        description: "Tenant đã có Owner, không thể gắn thêm.");

    public static Error InvalidOwner => Error.Validation(
        code: "Tenant.InvalidOwner",
        description: "Owner không hợp lệ.");

    public static Error StatusReasonRequired => Error.Validation(
        code: "Tenant.StatusReasonRequired",
        description: "Lý do khóa tenant là bắt buộc.");

    public static Error Suspended => Error.Forbidden(
        code: "Tenant.Suspended",
        description: "Tenant đang bị khóa, không thể tạo hoặc gia hạn hợp đồng.");
}
