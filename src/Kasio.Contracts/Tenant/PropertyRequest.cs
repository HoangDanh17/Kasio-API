namespace Kasio.Contracts.Tenant;

public sealed record PropertyRequest(
    string Name,
    string Address,
    string Province,
    string Ward,
    IReadOnlyList<string>? Amenities = null,
    string? Rules = null,
    string? Notes = null);
