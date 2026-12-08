using System.Globalization;
using System.Net;

namespace Kasio.Application.Common.Emails;

/// <summary>
/// Layout HTML dùng inline style để hiển thị ổn định trên Gmail, Outlook và mobile.
/// Không dùng ảnh ngoài, CSS variables hay JavaScript.
/// </summary>
public static class EmailLayout
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public static string Render(string preheader, string heading, string contentHtml) => $$"""
        <!doctype html>
        <html lang="vi">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width,initial-scale=1">
          <meta name="color-scheme" content="light">
          <title>{{Encode(heading)}}</title>
        </head>
        <body style="margin:0;padding:0;background:#f3f6f3;color:#16201a;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;">
          <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;">
            {{Encode(preheader)}}
          </div>
          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background:#f3f6f3;">
            <tr>
              <td align="center" style="padding:36px 16px;">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:600px;background:#ffffff;border:1px solid #e2e9e3;border-radius:18px;overflow:hidden;">
                  <tr>
                    <td style="padding:26px 32px 0 32px;">
                      <div style="font-size:22px;font-weight:700;letter-spacing:-0.02em;color:#16201a;">
                        Kasio<span style="color:#2f8f63;">.</span>
                      </div>
                    </td>
                  </tr>
                  <tr>
                    <td style="padding:22px 32px 0 32px;">
                      <h1 style="margin:0;font-size:26px;line-height:1.25;letter-spacing:-0.025em;color:#16201a;">
                        {{Encode(heading)}}
                      </h1>
                    </td>
                  </tr>
                  <tr>
                    <td style="padding:18px 32px 30px 32px;font-size:15px;line-height:1.7;color:#3d4a43;">
                      {{contentHtml}}
                    </td>
                  </tr>
                  <tr>
                    <td style="padding:18px 32px 26px 32px;border-top:1px solid #e6ece7;font-size:12px;line-height:1.6;color:#7b8a81;">
                      Email tự động từ Kasio. Không trả lời trực tiếp email này.<br>
                      Nếu bạn không mong đợi email này, hãy bỏ qua và liên hệ chủ trọ.
                    </td>
                  </tr>
                </table>
                <div style="max-width:600px;padding:14px 8px 0 8px;font-size:11px;line-height:1.6;color:#8a978f;text-align:center;">
                  Kasio · Quản lý nhà trọ
                </div>
              </td>
            </tr>
          </table>
        </body>
        </html>
        """;

    public static string Encode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

    public static string Money(long value) => $"{value.ToString("N0", Vietnamese)} ₫";

    public static string Date(DateOnly value) => value.ToString("dd/MM/yyyy", Vietnamese);
}
