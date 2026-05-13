using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class ReadPanelInstrumentationUseCase(
    ITiltSensor tiltSensor,
    ICurrentSensor currentSensor,
    IOptions<SoCInterfaceClientOptions> options,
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

        DateTime timestampUtc = timeProvider.GetUtcNow().UtcDateTime;
        double? tiltDegrees = null;
        double? currentMilliamps = null;

        if (tiltCap)
        {
            TiltMeasurement tilt = await tiltSensor
                .ReadAsync(new GpioPin(request.TiltGpioPin), cancellationToken)
                .ConfigureAwait(false);
            tiltDegrees = tilt.Degrees;
        }

        if (currentCap)
        {
            CurrentMeasurement current = await currentSensor
                .ReadAsync(new GpioPin(request.CurrentGpioPin), cancellationToken)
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
            ApplicationLog.PanelInstrumentationPartialTiltOnly(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.PartialTiltOnly;
        }
        else if (!tiltCap && currentCap)
        {
            ApplicationLog.PanelInstrumentationPartialCurrentOnly(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.PartialCurrentOnly;
        }
        else
        {
            ApplicationLog.PanelInstrumentationUnsupported(logger, request.InstallationSiteId);
            status = PanelInstrumentationSampleStatus.Unsupported;
        }

        return new ReadPanelInstrumentationResponse(status, tiltDegrees, currentMilliamps, timestampUtc);
    }
}
