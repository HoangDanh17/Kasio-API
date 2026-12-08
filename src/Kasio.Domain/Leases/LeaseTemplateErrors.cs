using ErrorOr;

namespace Kasio.Domain.Leases;

public static class LeaseTemplateErrors
{
    public static Error InvalidScope => Error.Validation(
        code: "LeaseTemplate.InvalidScope",
        description: "Template hệ thống không thuộc tenant; template tenant phải có tenant.");

    public static Error InvalidCode => Error.Validation(
        code: "LeaseTemplate.InvalidCode",
        description: "Mã template không được để trống.");

    public static Error InvalidName => Error.Validation(
        code: "LeaseTemplate.InvalidName",
        description: "Tên template không được để trống.");

    public static Error InvalidBody => Error.Validation(
        code: "LeaseTemplate.InvalidBody",
        description: "Nội dung template không được để trống.");

    public static Error InvalidVersion => Error.Validation(
        code: "LeaseTemplate.InvalidVersion",
        description: "Version template phải lớn hơn 0.");

    public static Error NotFound => Error.NotFound(
        code: "LeaseTemplate.NotFound",
        description: "Template không tồn tại.");

    public static Error NotPublished => Error.Conflict(
        code: "LeaseTemplate.NotPublished",
        description: "Template chưa được publish.");

    public static Error Archived => Error.Conflict(
        code: "LeaseTemplate.Archived",
        description: "Template đã archive.");
}
