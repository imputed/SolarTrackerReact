using Microsoft.AspNetCore.SignalR;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Abstractions;

namespace SolarTracker.Api.Realtime.Adapters;

/// <summary>
/// SignalR-backed adapter for <see cref="ISteeringCommandReceiver"/>. Routes
/// each move/stop call through the <see cref="SoCInterfaceHub"/> to the SoC
/// device currently registered for the supplied installation site. Throws
/// <see cref="SoCDeviceNotConnectedException"/> if no live SoC connection
/// is available for the site.
/// </summary>
internal sealed class SignalRSteeringCommandReceiver(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry) : ISteeringCommandReceiver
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
        await hubContext.Clients
            .Client(connectionId)
            .SendAsync(methodName, payload, cancellationToken)
            .ConfigureAwait(false);
    }
}
