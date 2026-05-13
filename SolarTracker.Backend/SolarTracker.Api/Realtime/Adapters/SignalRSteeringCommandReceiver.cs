using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Realtime.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Abstractions;

namespace SolarTracker.Api.Realtime.Adapters;

internal sealed class SignalRSteeringCommandReceiver(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry,
    ILogger<SignalRSteeringCommandReceiver> logger) : ISteeringCommandReceiver
{
    public ValueTask MoveUpAsync(
        int installationSiteId,
        int moveUpPin,
        int moveDownPin,
        CancellationToken cancellationToken) =>
        SendAsync(installationSiteId, SoCInterfaceHubMethods.Client.MoveUp, moveUpPin, moveDownPin, cancellationToken);

    public ValueTask MoveDownAsync(
        int installationSiteId,
        int moveUpPin,
        int moveDownPin,
        CancellationToken cancellationToken) =>
        SendAsync(installationSiteId, SoCInterfaceHubMethods.Client.MoveDown, moveUpPin, moveDownPin, cancellationToken);

    public ValueTask StopAsync(
        int installationSiteId,
        int moveUpPin,
        int moveDownPin,
        CancellationToken cancellationToken) =>
        SendAsync(installationSiteId, SoCInterfaceHubMethods.Client.Stop, moveUpPin, moveDownPin, cancellationToken);

    private async ValueTask SendAsync(
        int installationSiteId,
        string methodName,
        int moveUpPin,
        int moveDownPin,
        CancellationToken cancellationToken)
    {
        string connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId)
            ?? throw new SoCDeviceNotConnectedException(installationSiteId);

        SteeringPinPair payload = new(moveUpPin, moveDownPin);

        RealtimeLog.BackendCommandSent(logger, methodName, installationSiteId, payload);

        await hubContext.Clients
            .Client(connectionId)
            .SendAsync(methodName, payload, cancellationToken)
            .ConfigureAwait(false);
    }
}
