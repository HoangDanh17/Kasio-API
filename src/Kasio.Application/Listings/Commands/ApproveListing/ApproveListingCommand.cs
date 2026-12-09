using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.ApproveListing;

public sealed record ApproveListingCommand(
    Guid ListingId, Guid ActorUserId) : ICommand<ListingResponse>;
