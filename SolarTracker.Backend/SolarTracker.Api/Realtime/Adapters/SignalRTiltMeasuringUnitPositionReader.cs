using Microsoft.AspNetCore.SignalR;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Api.Realtime.Adapters;

/// <summary>
/// SignalR-backed adapter for <see cref="ITiltMeasuringUnitPositionReader"/>.
/// Issues a request/response client invocation to the SoC connected for the
/// supplied installation site and unwraps the <see cref="TiltReadResponse"/>
/// wire payload into the domain <see cref="TiltMeasurement"/>.
/// </summary>
internal sealed class SignalRTiltMeasuringUnitPositionReader(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry) : ITiltMeasuringUnitPositionReader
{
    public async ValueTask<TiltMeasurement> GetCurrentPositionAsync(
        TiltMeasuringUnit unit,
        int installationSiteId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);

        string connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId)
            ?? throw new SoCDeviceNotConnectedException(installationSiteId);

        TiltReadResponse response = await hubContext.Clients
            .Client(connectionId)
            .InvokeAsync<TiltReadResponse>(
                SoCInterfaceHubMethods.Client.ReadTilt,
                unit.GpioPin,
                cancellationToken)
            .ConfigureAwait(false);

        return new TiltMeasurement(response.Degrees, response.TimestampUtc);
    }
}
