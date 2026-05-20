using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.SoCContracts.Realtime;

namespace SolarTracker.Api.Realtime;

internal sealed class SoCInstallationSiteConnectionDisconnect(
    ISoCConnectionRegistry registry,
    IHubContext<SoCInterfaceHub> hubContext,
    ILogger<SoCInstallationSiteConnectionDisconnect> logger) : ISoCInstallationSiteConnectionDisconnect
{
    public async ValueTask<int> TryDisconnectAsync(int installationSiteId, CancellationToken cancellationToken)
    {
        string? connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId);
        registry.TryUnregisterInstallationSite(installationSiteId, out int deviceId);

        if (connectionId is null)
            return deviceId;

        try
        {
            await hubContext.Clients
                .Client(connectionId)
                .SendAsync(SoCInterfaceHubMethods.Client.PairingRevoked, cancellationToken)
                .ConfigureAwait(false);
            ApiLog.SoCDevicePairingRevokedDisconnectSent(logger, deviceId, installationSiteId, connectionId);
        }
        catch (Exception exception)
        {
            ApiLog.SoCDevicePairingRevokedDisconnectFailed(
                logger,
                deviceId,
                installationSiteId,
                connectionId,
                exception);
        }

        return deviceId;
    }
}
