using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Realtime.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;

namespace SolarTracker.Api.Realtime.Adapters;

internal sealed class SignalRSteeringCommandReceiver(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry,
    ILogger<SignalRSteeringCommandReceiver> logger) : ISteeringCommandReceiver
{
    public ValueTask MoveUpAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken) =>
        SendAsync(
            installationSiteId,
            SoCInterfaceHubMethods.Client.MoveUp,
            solarPanelId,
            solarModuleGuid,
            cancellationToken);

    public ValueTask MoveDownAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken) =>
        SendAsync(
            installationSiteId,
            SoCInterfaceHubMethods.Client.MoveDown,
            solarPanelId,
            solarModuleGuid,
            cancellationToken);

    public ValueTask StopAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken) =>
        SendAsync(
            installationSiteId,
            SoCInterfaceHubMethods.Client.Stop,
            solarPanelId,
            solarModuleGuid,
            cancellationToken);

    private async ValueTask SendAsync(
        int installationSiteId,
        string methodName,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken)
    {
        string connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId)
            ?? throw new SoCDeviceNotConnectedException(installationSiteId);

        SolarPanelHardwareRequest payload = new(solarPanelId, solarModuleGuid);

        RealtimeLog.BackendCommandSent(logger, methodName, installationSiteId, payload);

        await hubContext.Clients
            .Client(connectionId)
            .SendAsync(methodName, payload, cancellationToken)
            .ConfigureAwait(false);
    }
}
