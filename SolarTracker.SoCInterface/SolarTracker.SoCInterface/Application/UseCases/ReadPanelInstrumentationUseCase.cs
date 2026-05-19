using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class ReadPanelInstrumentationUseCase(
    ITiltSensor tiltSensor,
    ICurrentSensor currentSensor,
    IOptions<SoCInterfaceClientOptions> options,
    IGpioPinSetProvider pinSetProvider,
    TimeProvider timeProvider,
    ILogger<ReadPanelInstrumentationUseCase> logger)
{
    internal async ValueTask<ReadPanelInstrumentationResponse> ExecuteAsync(
        ReadPanelInstrumentationRequest request,
        CancellationToken cancellationToken)
    {
        PanelSensorCapabilitiesOptions caps = options.Value.Capabilities;
        bool tiltCap = caps.TiltEnabled;
        bool currentCap = caps.CurrentEnabled;
        ConfiguredGpioPinSet pinSet = pinSetProvider.GetRequired(request.SolarModuleGuid);

        DateTime timestampUtc = timeProvider.GetUtcNow().UtcDateTime;
        double? tiltDegrees = null;
        double? currentMilliamps = null;

        if (tiltCap)
        {
            TiltMeasurement tilt = await tiltSensor
                .ReadAsync(pinSet.TiltSensor, cancellationToken)
                .ConfigureAwait(false);
            tiltDegrees = tilt.Degrees;
        }

        if (currentCap)
        {
            CurrentMeasurement current = await currentSensor
                .ReadAsync(pinSet.CurrentSensor, cancellationToken)
                .ConfigureAwait(false);
            currentMilliamps = current.Milliamps;
        }

        PanelInstrumentationSampleStatus status;
        if (tiltCap && currentCap)
        {
            status = PanelInstrumentationSampleStatus.Complete;
        }
        else if (tiltCap && !currentCap)
        {
            SoCInterfaceLog.Application.PanelInstrumentationPartialTiltOnly(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.PartialTiltOnly;
        }
        else if (!tiltCap && currentCap)
        {
            SoCInterfaceLog.Application.PanelInstrumentationPartialCurrentOnly(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.PartialCurrentOnly;
        }
        else
        {
            SoCInterfaceLog.Application.PanelInstrumentationUnsupported(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.Unsupported;
        }

        return new ReadPanelInstrumentationResponse(status, tiltDegrees, currentMilliamps, timestampUtc);
    }
}
