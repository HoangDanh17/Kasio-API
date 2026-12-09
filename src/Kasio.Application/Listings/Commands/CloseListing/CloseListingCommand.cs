using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.CloseListing;

public sealed record CloseListingCommand(
    Guid ListingId, Guid ActorUserId) : ICommand<ListingResponse>;
