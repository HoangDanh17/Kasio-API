namespace Kasio.Contracts.Listing;

public sealed record CreateViewingRequestRequest(
    string Name,
    string Phone,
    string? Message,
    DateTime? DesiredAt);
