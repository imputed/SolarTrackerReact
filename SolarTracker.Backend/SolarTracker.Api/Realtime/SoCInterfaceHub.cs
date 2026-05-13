using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Authentication;
using SolarTracker.Api.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Services;

namespace SolarTracker.Api.Realtime;

[Authorize(AuthenticationSchemes = SoCDeviceAuthenticationDefaults.AuthenticationScheme)]
internal sealed class SoCInterfaceHub(
    ISoCConnectionRegistry registry,
    ISoCDeviceService deviceService,
    TimeProvider timeProvider,
    ILogger<SoCInterfaceHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (!TryGetClaims(out int deviceId, out int installationSiteId))
        {
            ApiLog.SoCDeviceHubConnectionMissingClaims(logger, deviceId);
            Context.Abort();
            return;
        }

        registry.Register(deviceId, installationSiteId, Context.ConnectionId);
        await deviceService
            .TouchLastSeenAsync(deviceId, timeProvider.GetUtcNow(), Context.ConnectionAborted)
            .ConfigureAwait(false);

        ApiLog.SoCDeviceConnected(logger, deviceId, installationSiteId, Context.ConnectionId);
        await base.OnConnectedAsync().ConfigureAwait(false);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (TryGetClaims(out int deviceId, out _))
        {
            registry.Unregister(deviceId, Context.ConnectionId);
            await deviceService
                .TouchLastSeenAsync(deviceId, timeProvider.GetUtcNow(), CancellationToken.None)
                .ConfigureAwait(false);

            ApiLog.SoCDeviceDisconnected(logger, deviceId, Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception).ConfigureAwait(false);
    }

    public string Heartbeat(string payload) => payload ?? string.Empty;

    private bool TryGetClaims(out int deviceId, out int installationSiteId)
    {
        deviceId = 0;
        installationSiteId = 0;
        return Context.User.TryGetSoCDeviceId(out deviceId) &&
               Context.User.TryGetInstallationSiteId(out installationSiteId);
    }
}
