namespace Kasio.Application.Common.Emails;

public static class RenterOtpEmail
{
    public static EmailMessage Build(string fullName, string code, int expiryMinutes)
    {
        var content = $$"""
            <p style="margin:0 0 14px;">Xin chào <strong>{{EmailLayout.Encode(fullName)}}</strong>,</p>
            <p style="margin:0 0 18px;">Dùng mã dưới đây để đăng nhập Kasio với vai trò khách thuê.</p>

            <div style="margin:0 0 18px;padding:22px 16px;background:#f6faf7;border:1px solid #dbe9df;border-radius:14px;text-align:center;">
              <div style="font-size:12px;font-weight:600;letter-spacing:0.1em;text-transform:uppercase;color:#7b8a81;margin-bottom:8px;">
                Mã đăng nhập
              </div>
              <div style="font-size:36px;line-height:1.1;font-weight:700;letter-spacing:9px;color:#1f6f4a;font-family:'SFMono-Regular',Consolas,monospace;">
                {{EmailLayout.Encode(code)}}
              </div>
            </div>

            <p style="margin:0 0 14px;">
              Mã có hiệu lực trong <strong>{{expiryMinutes}} phút</strong> và chỉ dùng được một lần.
            </p>
            <p style="margin:0;padding:14px 16px;background:#fff8ed;border:1px solid #f2dfc2;border-radius:10px;font-size:13px;line-height:1.6;color:#6d542a;">
              Không chia sẻ mã này với bất kỳ ai. Kasio không bao giờ hỏi mã OTP của bạn.
            </p>
            """;

        return new EmailMessage(
            "[Kasio] Mã đăng nhập của bạn",
            EmailLayout.Render(
                $"Mã đăng nhập Kasio của bạn, hiệu lực {expiryMinutes} phút.",
                "Mã đăng nhập của bạn",
                content));
    }
}
