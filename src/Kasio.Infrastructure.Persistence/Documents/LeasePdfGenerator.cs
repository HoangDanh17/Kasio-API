using System.Globalization;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Leases;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class LeasePdfGenerator : ILeasePdfGenerator
{
    static LeasePdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(LeasePdfModel model)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(text => text.FontSize(11));

                page.Header()
                    .AlignCenter()
                    .Text("HỢP ĐỒNG THUÊ PHÒNG")
                    .SemiBold()
                    .FontSize(18);

                page.Content().PaddingVertical(20).Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Mã hợp đồng: {model.LeaseId}");
                    column.Item().Text($"Nhà trọ: {model.TenantName} / {model.PropertyName} / Phòng {model.RoomCode}");
                    column.Item().Text($"Người thuê: {model.RenterFullName}");
                    column.Item().Text($"Email: {model.RenterEmail} - Điện thoại: {model.RenterPhone}");
                    column.Item().Text($"Địa chỉ: {model.RenterAddress}");
                    column.Item().Text($"Thời hạn: {FormatDate(model.StartDate)} - {FormatDate(model.EndDate)}");
                    column.Item().Text($"Giá thuê: {FormatMoney(model.Rent)}");
                    column.Item().Text($"Tiền cọc: {FormatMoney(model.Deposit)}");
                    column.Item().Text($"Chu kỳ thanh toán: {model.BillingCycle}, ngày {model.PaymentDueDay}");
                    column.Item().PaddingTop(12).Text("Điều khoản hợp đồng").SemiBold();
                    column.Item().Text(model.TemplateBody);
                    column.Item().PaddingTop(20).Text(
                        "Hợp đồng được xác nhận điện tử trên web; không phải chữ ký số có giá trị pháp lý.");
                });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Trang ");
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    private static string FormatDate(DateOnly date) =>
        date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string FormatMoney(long value) =>
        $"{value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))} đ";
}
