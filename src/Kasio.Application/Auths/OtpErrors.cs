using ErrorOr;

namespace Kasio.Application.Auths;

public static class OtpErrors
{
    public static Error Invalid => Error.Unauthorized(
        code: "Otp.Invalid",
        description: "Mã OTP không đúng hoặc đã hết hạn.");

    public static Error TooManyAttempts => Error.Custom(
        type: 429,
        code: "Otp.TooManyAttempts",
        description: "Bạn đã nhập sai quá nhiều lần. Yêu cầu mã mới để tiếp tục.");

    public static Error SendFailed => Error.Custom(
        type: 503,
        code: "Otp.SendFailed",
        description: "Chưa gửi được mã OTP. Vui lòng thử lại sau.");

    public static Error StoreUnavailable => Error.Custom(
        type: 503,
        code: "Otp.StoreUnavailable",
        description: "Dịch vụ đăng nhập tạm thời không khả dụng. Vui lòng thử lại sau.");
}
