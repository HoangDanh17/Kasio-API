using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Property;

namespace Kasio.Application.Properties.Queries.GetMyProperties;

public sealed record GetMyPropertiesQuery(Guid ActorUserId) : IQuery<IReadOnlyList<PropertyResponse>>;
