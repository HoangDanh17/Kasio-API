using Kasio.Application.Common.ReadModels;

namespace Kasio.Application.Common.Interfaces;

/// <summary>Read model Mongo cho trang chi tiết cơ sở (dữ liệu tổng hợp nhiều bảng).</summary>
public interface IPropertyOverviewReadModel
{
    Task UpsertAsync(
        PropertyOverviewReadDocument document, CancellationToken cancellationToken = default);
    Task<PropertyOverviewReadDocument?> GetAsync(
        Guid propertyId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid propertyId, CancellationToken cancellationToken = default);
}
