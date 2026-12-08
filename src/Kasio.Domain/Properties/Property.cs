using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Properties.Events;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Properties;

/// <summary>Nhà trọ/khu trọ thuộc một Tenant. Room sẽ treo vào Property.</summary>
public sealed class Property : AggregateRoot<PropertyId>
{
    public TenantId TenantId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string Province { get; private set; } = null!;
    public string Ward { get; private set; } = null!;
    public IReadOnlyList<string> Amenities { get; private set; } = [];
    public string? Rules { get; private set; }
    public string? Notes { get; private set; }
    public PropertyStatus Status { get; private set; } = PropertyStatus.Active;
    public DateTime? ArchivedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Property() { }

    private Property(
        PropertyId id,
        TenantId tenantId,
        string name,
        string address,
        string province,
        string ward,
        List<string> amenities,
        string? rules,
        string? notes,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        Address = address;
        Province = province;
        Ward = ward;
        Amenities = amenities;
        Rules = rules;
        Notes = notes;
        Status = PropertyStatus.Active;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Property> Create(
        TenantId tenantId,
        string name,
        string address,
        string province,
        string ward,
        IEnumerable<string>? amenities = null,
        string? rules = null,
        string? notes = null)
    {
        if (tenantId.Value == Guid.Empty)
            return PropertyErrors.InvalidTenant;

        var validated = Validate(name, address, province, ward, rules, notes);

        if (validated.IsError)
            return validated.Errors;

        var now = DateTime.UtcNow;

        var property = new Property(
            PropertyId.New(),
            tenantId,
            name.Trim(),
            address.Trim(),
            province.Trim(),
            ward.Trim(),
            NormalizeAmenities(amenities),
            NormalizeOptional(rules),
            NormalizeOptional(notes),
            now);

        property.RaiseDomainEvent(new PropertyCreatedDomainEvent(
            property.Id,
            property.TenantId,
            property.Name,
            property.Address,
            property.Province,
            property.Ward,
            property.Amenities,
            property.Rules,
            property.Notes,
            property.Status.ToString(),
            property.CreatedAt,
            DateTime.UtcNow));

        return property;
    }

    public ErrorOr<Success> Update(
        string name,
        string address,
        string province,
        string ward,
        IEnumerable<string>? amenities = null,
        string? rules = null,
        string? notes = null)
    {
        if (Status == PropertyStatus.Archived)
            return PropertyErrors.Archived;

        var validated = Validate(name, address, province, ward, rules, notes);

        if (validated.IsError)
            return validated.Errors;

        Name = name.Trim();
        Address = address.Trim();
        Province = province.Trim();
        Ward = ward.Trim();
        Amenities = NormalizeAmenities(amenities);
        Rules = NormalizeOptional(rules);
        Notes = NormalizeOptional(notes);
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new PropertyUpdatedDomainEvent(
            Id,
            TenantId,
            Name,
            Address,
            Province,
            Ward,
            Amenities,
            Rules,
            Notes,
            Status.ToString(),
            UpdatedAt,
            DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> Archive()
    {
        if (Status == PropertyStatus.Archived)
            return Result.Success;

        Status = PropertyStatus.Archived;
        ArchivedAt = DateTime.UtcNow;
        UpdatedAt = ArchivedAt.Value;

        RaiseDomainEvent(new PropertyArchivedDomainEvent(Id, TenantId, ArchivedAt.Value, UpdatedAt));

        return Result.Success;
    }

    private static ErrorOr<Success> Validate(
        string name,
        string address,
        string province,
        string ward,
        string? rules,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
            return PropertyErrors.InvalidName;

        if (string.IsNullOrWhiteSpace(address))
            return PropertyErrors.InvalidAddress;

        if (string.IsNullOrWhiteSpace(province))
            return PropertyErrors.InvalidProvince;

        if (string.IsNullOrWhiteSpace(ward))
            return PropertyErrors.InvalidWard;

        if (rules is { Length: > 2000 })
            return PropertyErrors.RulesTooLong;

        if (notes is { Length: > 2000 })
            return PropertyErrors.NotesTooLong;

        return Result.Success;
    }

    private static List<string> NormalizeAmenities(IEnumerable<string>? amenities) =>
        amenities?
            .Where(amenity => !string.IsNullOrWhiteSpace(amenity))
            .Select(amenity => amenity.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList() ?? [];

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
