using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Realtime.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.Api.Realtime.Adapters;

internal sealed class SignalRTiltMeasuringUnitPositionReader(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry,
    ILogger<SignalRTiltMeasuringUnitPositionReader> logger) : ITiltMeasuringUnitPositionReader
{
    public async ValueTask<TiltMeasurement> GetCurrentPositionAsync(
        TiltMeasuringUnit unit,
        int installationSiteId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);

        string connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId)
            ?? throw new SoCDeviceNotConnectedException(installationSiteId);

        SolarPanelHardwareRequest request = new(unit.SolarPanelId, solarModuleGuid);

        RealtimeLog.BackendQueryInvoked(
            logger,
            SoCInterfaceHubMethods.Client.ReadTilt,
            installationSiteId,
            request);

        TiltReadResponse response = await hubContext.Clients
            .Client(connectionId)
            .InvokeAsync<TiltReadResponse>(
                SoCInterfaceHubMethods.Client.ReadTilt,
                request,
                cancellationToken)
            .ConfigureAwait(false);

        RealtimeLog.BackendQueryResponseReceived(
            logger,
            SoCInterfaceHubMethods.Client.ReadTilt,
            installationSiteId,
            response);

        return new TiltMeasurement(response.Degrees, response.TimestampUtc);
    }
}
