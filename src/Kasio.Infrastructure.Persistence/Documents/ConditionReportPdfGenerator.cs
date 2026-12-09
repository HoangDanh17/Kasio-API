#pragma warning disable MA0051
using System.Globalization;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.ConditionReports;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class ConditionReportPdfGenerator : IConditionReportPdfGenerator
{
    static ConditionReportPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(ConditionReportPdfModel model)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(text => text.FontSize(10.5f));

                page.Header()
                    .AlignCenter()
                    .Text($"BIÊN BẢN {(string.Equals(model.Type, "CheckIn", StringComparison.Ordinal) ? "CHECK-IN" : "CHECK-OUT")}")
                    .SemiBold()
                    .FontSize(18);

                page.Content().PaddingVertical(18).Column(column =>
                {
                    column.Spacing(7);

                    column.Item().Text($"Nhà trọ: {model.TenantName} / {model.PropertyName} / Phòng {model.RoomCode}");
                    column.Item().Text($"Hợp đồng: {model.LeaseId}");
                    column.Item().Text($"Người thuê: {model.RenterName}");
                    column.Item().Text($"Trạng thái: {StatusLabel(model.Status)}");
                    column.Item().Text($"Ngày tạo: {FormatDateTime(model.CreatedAt)}");
                    column.Item().Text($"Ngày gửi: {FormatDateTime(model.SubmittedAt)}");
                    column.Item().Text($"Ngày khóa: {FormatDateTime(model.LockedAt)}");

                    if (model.UnconfirmedCheckout)
                    {
                        column.Item()
                            .Padding(8)
                            .Background(Colors.Orange.Lighten4)
                            .Text("Check-out được chốt sau 72 giờ không có phản hồi của Renter (unconfirmedCheckout).")
                            .SemiBold();
                    }

                    if (!string.IsNullOrWhiteSpace(model.Note))
                        column.Item().Text($"Ghi chú: {model.Note}");

                    if (!string.IsNullOrWhiteSpace(model.RenterDisputeReason))
                        column.Item().Text($"Phản hồi của Renter: {model.RenterDisputeReason}");

                    foreach (var item in model.Items)
                    {
                        column.Item().PaddingTop(8).Text(item.Area).SemiBold().FontSize(12);
                        column.Item().Text($"Tình trạng: {ConditionLabel(item.Condition)}");

                        if (!string.IsNullOrWhiteSpace(item.Note))
                            column.Item().Text($"Ghi chú: {item.Note}");

                        if (item.PhotoUrls.Count > 0)
                        {
                            column.Item().Text("Ảnh hiện trạng:").SemiBold();

                            foreach (var url in item.PhotoUrls)
                                column.Item().Text(url).FontSize(9).FontColor(Colors.Grey.Darken1);
                        }
                    }

                    column.Item().PaddingTop(18).Text(
                        "Biên bản này không xử lý khấu trừ/hoàn cọc; hai bên thực hiện trực tiếp ngoài hệ thống.")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });

                page.Footer().AlignCenter().Text(text =>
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

    private static string StatusLabel(string status) => status switch
    {
        "Draft" => "Nháp",
        "PendingRenter" => "Chờ Renter xác nhận",
        "Disputed" => "Renter phản hồi",
        "Locked" => "Đã khóa",
        _ => status
    };

    private static string ConditionLabel(string condition) => condition switch
    {
        "Good" => "Tốt",
        "Average" => "Trung bình",
        "Damaged" => "Hư hỏng",
        _ => condition
    };

    private static string FormatDateTime(DateTime? value) =>
        value?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "—";
}
