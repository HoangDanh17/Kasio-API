using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Properties.Events;
using Kasio.Domain.Rooms.Events;
using Kasio.Domain.Tenants.Events;
using Kasio.Domain.Users.Events;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>CAP subscriber giữ bản tổng hợp cơ sở đồng bộ khi property/room/tenant/user/lease đổi.</summary>
public sealed class PropertyOverviewProjectionConsumer(
    PropertyOverviewProjector projector,
    ILogger<PropertyOverviewProjectionConsumer> logger) : ICapSubscribe
{
    [CapSubscribe(PropertyEventTypes.PropertyCreated, Group = "kasio.projection")]
    [CapSubscribe(PropertyEventTypes.PropertyUpdated, Group = "kasio.projection")]
    [CapSubscribe(PropertyEventTypes.PropertyArchived, Group = "kasio.projection")]
    public Task OnProperty(JsonElement content) =>
        ProjectFromIdAsync(content, "Id", projector.RefreshAsync);

    [CapSubscribe(RoomEventTypes.RoomCreated, Group = "kasio.projection")]
    [CapSubscribe(RoomEventTypes.RoomUpdated, Group = "kasio.projection")]
    [CapSubscribe(RoomEventTypes.RoomStatusChanged, Group = "kasio.projection")]
    public Task OnRoom(JsonElement content) =>
        ProjectFromIdAsync(content, "PropertyId", projector.RefreshAsync);

    [CapSubscribe(TenantEventTypes.TenantOwnerAssigned, Group = "kasio.projection")]
    [CapSubscribe(TenantEventTypes.TenantStatusChanged, Group = "kasio.projection")]
    public Task OnTenant(JsonElement content) => ProjectTenantAsync(content);

    private async Task ProjectTenantAsync(JsonElement content)
    {
        var id = EventPayloadReader.ReadId(content, "TenantId")
            ?? EventPayloadReader.ReadId(content, "Id");

        if (id is null)
            return;

        await projector.RefreshTenantAsync(id.Value, CancellationToken.None).ConfigureAwait(false);
    }

    [CapSubscribe(UserEventTypes.UserTenantAssigned, Group = "kasio.projection")]
    [CapSubscribe(UserEventTypes.AssignRoleUser, Group = "kasio.projection")]
    [CapSubscribe(UserEventTypes.UserDeactivated, Group = "kasio.projection")]
    [CapSubscribe(UserEventTypes.UserReactivated, Group = "kasio.projection")]
    public Task OnUser(JsonElement content) =>
        ProjectFromIdAsync(content, "UserId", projector.RefreshByUserAsync);

    [CapSubscribe(LeaseEventTypes.Created, Group = "kasio.projection")]
    [CapSubscribe(LeaseEventTypes.Activated, Group = "kasio.projection")]
    [CapSubscribe(LeaseEventTypes.Cancelled, Group = "kasio.projection")]
    [CapSubscribe(LeaseEventTypes.Renewed, Group = "kasio.projection")]
    [CapSubscribe(LeaseEventTypes.Terminated, Group = "kasio.projection")]
    [CapSubscribe(LeaseEventTypes.EndingSoon, Group = "kasio.projection")]
    public Task OnLease(JsonElement content) =>
        ProjectFromIdAsync(content, "Id", projector.RefreshByLeaseAsync);

    private async Task ProjectFromIdAsync(
        JsonElement content, string propertyName, Func<Guid, CancellationToken, Task> refresh)
    {
        var id = EventPayloadReader.ReadId(content, propertyName);

        if (id is null)
        {
            logger.LogDebug(
                "Bỏ qua projection cơ sở: event không có {PropertyName}.", propertyName);
            return;
        }

        await refresh(id.Value, CancellationToken.None).ConfigureAwait(false);
    }
}
