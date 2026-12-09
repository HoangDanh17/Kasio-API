#pragma warning disable MA0048
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;

namespace Kasio.Application.Common.Emails;

public enum InvoiceReminderKind
{
    Issued = 0,
    DueSoon = 1,
    Overdue = 2
}

/// <summary>Email nhắc hóa đơn: phát hành, trước hạn 1 ngày, quá hạn.</summary>
public static class InvoiceReminderEmail
{
    public static EmailMessage Build(
        Invoice invoice,
        Lease lease,
        string link,
        InvoiceReminderKind kind)
    {
        var period = $"{invoice.PeriodMonth:00}/{invoice.PeriodYear}";
        var room = invoice.RoomCode;
        var safeLink = EmailLayout.Encode(link);

        var subject = kind switch
        {
            InvoiceReminderKind.DueSoon =>
                $"[Kasio] Nhắc thanh toán hóa đơn phòng {room} trước {EmailLayout.Date(invoice.DueDate)}",
            InvoiceReminderKind.Overdue =>
                $"[Kasio] Hóa đơn phòng {room} đã quá hạn",
            _ => $"[Kasio] Hóa đơn phòng {room} kỳ {period}"
        };

        var heading = kind switch
        {
            InvoiceReminderKind.DueSoon => "Hóa đơn sắp đến hạn thanh toán",
            InvoiceReminderKind.Overdue => "Hóa đơn đã quá hạn",
            _ => "Hóa đơn đã được phát hành"
        };

        var preheader = kind switch
        {
            InvoiceReminderKind.DueSoon =>
                $"Hóa đơn phòng {room} sẽ đến hạn vào {EmailLayout.Date(invoice.DueDate)}.",
            InvoiceReminderKind.Overdue =>
                $"Hóa đơn phòng {room} đã quá hạn. Liên hệ chủ trọ/nhân viên nếu cần gia hạn.",
            _ => $"Hóa đơn phòng {room} kỳ {period} đã phát hành, hạn đóng {EmailLayout.Date(invoice.DueDate)}."
        };

        return new EmailMessage(
            subject,
            EmailLayout.Render(preheader, heading, BuildContent(invoice, lease, safeLink, kind)));
    }

    private static string BuildContent(
        Invoice invoice,
        Lease lease,
        string safeLink,
        InvoiceReminderKind kind)
    {
        var intro = kind switch
        {
            InvoiceReminderKind.DueSoon =>
                $"Hóa đơn phòng <strong>{EmailLayout.Encode(invoice.RoomCode)}</strong> sẽ đến hạn vào " +
                $"<strong>{EmailLayout.Date(invoice.DueDate)}</strong>. Vui lòng thanh toán đúng hạn.",
            InvoiceReminderKind.Overdue =>
                $"Hóa đơn phòng <strong>{EmailLayout.Encode(invoice.RoomCode)}</strong> đã quá hạn. " +
                "Vui lòng liên hệ chủ trọ hoặc nhân viên quản lý để được hỗ trợ gia hạn.",
            _ =>
                $"Hóa đơn phòng <strong>{EmailLayout.Encode(invoice.RoomCode)}</strong> kỳ " +
                $"<strong>{invoice.PeriodMonth:00}/{invoice.PeriodYear}</strong> đã được phát hành."
        };

        return $$"""
            <p style="margin:0 0 14px;">Xin chào <strong>{{EmailLayout.Encode(lease.RenterFullName)}}</strong>,</p>
            <p style="margin:0 0 18px;">{{intro}}</p>

            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0"
                   style="margin:0 0 22px;background:#f6faf7;border:1px solid #e1ebe4;border-radius:14px;">
              <tr>
                <td style="padding:18px 20px;">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Phòng</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Encode(invoice.RoomCode)}}</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Kỳ</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{invoice.PeriodMonth:00}}/{{invoice.PeriodYear}}</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Tổng tiền</td>
                      <td style="padding:5px 0;font-size:17px;font-weight:700;color:#1f6f4a;text-align:right;">{{EmailLayout.Money(invoice.Total)}}</td>
                    </tr>
                    <tr>
                      <td style="padding:5px 0;font-size:12px;color:#7b8a81;text-transform:uppercase;letter-spacing:0.06em;">Hạn thanh toán</td>
                      <td style="padding:5px 0;font-size:15px;font-weight:700;color:#16201a;text-align:right;">{{EmailLayout.Date(invoice.DueDate)}}</td>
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
                    Xem hóa đơn
                  </a>
                </td>
              </tr>
            </table>

            <p style="margin:0;padding:14px 16px;background:#fff8ed;border:1px solid #f2dfc2;border-radius:10px;font-size:13px;line-height:1.6;color:#6d542a;">
              Nếu cần gia hạn hoặc có thắc mắc, vui lòng liên hệ trực tiếp chủ trọ hoặc nhân viên quản lý.
            </p>
            """;
    }
}
