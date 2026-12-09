using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Listing;

namespace Kasio.Application.Listings.Commands.UpdateViewingRequestStatus;

public sealed record UpdateViewingRequestStatusCommand(
    Guid ViewingRequestId, string Status, Guid ActorUserId) : ICommand<ViewingRequestResponse>;
