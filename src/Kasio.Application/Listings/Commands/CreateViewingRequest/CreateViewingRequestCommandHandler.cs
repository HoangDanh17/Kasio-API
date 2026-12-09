using ErrorOr;
using Kasio.Application.Listings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using MediatR;

namespace Kasio.Application.Listings.Commands.CreateViewingRequest;

public sealed class CreateViewingRequestCommandHandler(
    IListingRepository listingRepository,
    IViewingRequestRepository viewingRequestRepository)
    : IRequestHandler<CreateViewingRequestCommand, ErrorOr<ViewingRequestResponse>>
{
    public async Task<ErrorOr<ViewingRequestResponse>> Handle(
        CreateViewingRequestCommand request, CancellationToken cancellationToken)
    {
        var listing = await listingRepository.GetByIdAsync(
            new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
            return ListingErrors.NotFound;

        if (listing.Status != ListingStatus.Published || listing.CurrentRevision is not { } revision)
            return ListingErrors.InvalidStatusTransition;

        var created = ViewingRequest.Create(
            listing.TenantId,
            listing.Id,
            request.Name,
            request.Phone,
            request.Message,
            request.DesiredAt);

        if (created.IsError)
            return created.Errors;

        await viewingRequestRepository.AddAsync(created.Value, cancellationToken);

        return ListingMapping.ToResponse(created.Value, revision.Title);
    }
}
