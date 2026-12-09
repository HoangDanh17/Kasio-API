using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.CreateViewingRequest;

public sealed record CreateViewingRequestCommand(
    Guid ListingId,
    string Name,
    string Phone,
    string? Message,
    DateTime? DesiredAt) : ICommand<ViewingRequestResponse>;
