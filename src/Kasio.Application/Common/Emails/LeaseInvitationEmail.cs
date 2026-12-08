using Kasio.Domain.Leases;

namespace Kasio.Application.Common.Emails;

public static class LeaseInvitationEmail
{
    public static EmailMessage Build(
        Lease lease,
        string tenantName,
        string propertyName,
        string roomCode,
        string link,
        int expiryDays)
    {
        var subject = $"[Kasio] Xác nhận hợp đồng thuê phòng {roomCode}";
        var safeLink = EmailLayout.Encode(link);
        var content = BuildContent(
            lease, tenantName, propertyName, roomCode, safeLink, expiryDays);

        return new EmailMessage(
            subject,
            EmailLayout.Render(
                $"Hợp đồng phòng {roomCode} tại {propertyName} đang chờ bạn xác nhận.",
                "Hợp đồng thuê phòng đang chờ bạn xác nhận",
                content));
    }

    private static string BuildContent(
        Lease lease,
        string tenantName,
        string propertyName,
        string roomCode,
        string safeLink,
        int expiryDays) => $$"""
            <p style="margin:0 0 14px;">Xin chào <strong>{{EmailLayout.Encode(lease.RenterFullName)}}</strong>,</p>
            <p style="margin:0 0 18px;">
              <strong>{{EmailLayout.Encode(tenantName)}}</strong> đã lập hợp đồng thuê phòng
              <strong>{{EmailLayout.Encode(roomCode)}}</strong> tại
              <strong>{{EmailLayout.Encode(propertyName)}}</strong> cho bạn.
            </p>

            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0"
                   style="margin:0 0 22px;background:#f6faf7;border:1px solid #e1ebe4;border-radius:14px;">
              <tr>
                <td style="padding:18px 20px;">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Giá thuê</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Money(lease.Rent)}} / kỳ</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Tiền cọc</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Money(lease.Deposit)}}</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Thời hạn</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Date(lease.StartDate)}} → {{EmailLayout.Date(lease.EndDate)}}</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Thanh toán</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Encode(lease.BillingCycle)}} · ngày {{lease.PaymentDueDay}}</td>
                    </tr>
                  </table>
                </td>
              </tr>
            </table>

            <table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:0 auto 20px;">
              <tr>
                <td align="center" bgcolor="#1f6f4a" style="border-radius:10px;">
                  <a href="{{safeLink}}" target="_blank"
                     style="display:inline-block;padding:14px 26px;font-size:15px;font-weight:700;color:#ffffff;text-decoration:none;border-radius:10px;">
                    Xem và xác nhận hợp đồng
                  </a>
                </td>
              </tr>
            </table>

            <p style="margin:0 0 8px;font-size:13px;color:#7b8a81;">
              Liên kết hết hạn sau <strong>{{expiryDays}} ngày</strong>. Nếu nút không mở được, dán liên kết này vào trình duyệt:
            </p>
            <p style="margin:0 0 20px;font-size:12px;line-height:1.6;word-break:break-all;">
              <a href="{{safeLink}}" target="_blank" style="color:#1f6f4a;">{{safeLink}}</a>
            </p>

            <p style="margin:0;padding:14px 16px;background:#fff8ed;border:1px solid #f2dfc2;border-radius:10px;font-size:13px;line-height:1.6;color:#6d542a;">
              Chỉ mở liên kết này nếu bạn đúng là người thuê. Không chuyển tiếp email cho người khác.
            </p>
            """;
}
