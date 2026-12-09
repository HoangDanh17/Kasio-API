using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.RejectListing;

public sealed record RejectListingCommand(
    Guid ListingId, string Reason, Guid ActorUserId) : ICommand<ListingResponse>;
