using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.Seeders;

/// <summary>Seed một mẫu hợp đồng hệ thống mặc định để có thể tạo Lease ngay.</summary>
public sealed class LeaseTemplateSeeder(KasioDbContext dbContext, ILogger<LeaseTemplateSeeder> logger)
{
    private const string DefaultCode = "system-standard";

    private const string DefaultBody = """
        Điều 1: Bên thuê sử dụng phòng đúng mục đích thuê ở.
        Điều 2: Giá thuê và tiền cọc theo thỏa thuận trong hợp đồng.
        Điều 3: Tiền điện, nước và dịch vụ thanh toán theo bảng giá của chủ trọ.
        Điều 4: Bên thuê giữ gìn tài sản, không tự ý sửa chữa hoặc chuyển nhượng.
        Điều 5: Chấm dứt hợp đồng trước hạn theo thỏa thuận của hai bên.
        """;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.LeaseTemplates
            .AnyAsync(template => template.Scope == LeaseTemplateScope.System
                && template.Code == DefaultCode, cancellationToken);

        if (exists)
            return;

        var created = LeaseTemplate.Create(
            LeaseTemplateScope.System,
            tenantId: null,
            DefaultCode,
            "Hợp đồng thuê nhà trọ mẫu",
            DefaultBody,
            new UserId(Guid.Empty),
            version: 1);

        if (created.IsError)
            throw new InvalidOperationException(
                $"Không tạo được template hệ thống: {created.FirstError.Description}");

        var template = created.Value;
        template.Publish(new UserId(Guid.Empty));
        ((IAggregateRoot)template).ClearDomainEvents();

        dbContext.LeaseTemplates.Add(template);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Đã seed template hệ thống {Code}.", DefaultCode);
    }
}
