using Microsoft.Extensions.Logging;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Services;

public sealed class PanelInstrumentationCaptureService(
    ISolarPanelQueryHandler solarPanelQueryHandler,
    IPanelInstrumentationReader instrumentationReader,
    IPanelInstrumentationSampleRepository sampleRepository,
    ILogger<PanelInstrumentationCaptureService> logger) : IPanelInstrumentationCaptureService
{
    public async ValueTask CaptureAsync(int solarPanelId, CancellationToken cancellationToken)
    {
        SolarPanel? panel = await solarPanelQueryHandler.GetByIdAsync(solarPanelId, cancellationToken);
        if (panel is null)
        {
            ApplicationLog.PanelInstrumentationCapturePanelMissing(logger, solarPanelId);
            return;
        }

        if (panel.TiltMeasuringUnit is null || panel.CurrentMeasuringUnit is null)
        {
            ApplicationLog.PanelInstrumentationCaptureMissingSensors(logger, solarPanelId);
            return;
        }

        try
        {
            PanelInstrumentationReadResult outcome =
                await instrumentationReader.ReadAsync(panel, cancellationToken).ConfigureAwait(false);

            if (!outcome.IsComplete)
            {
                ApplicationLog.PanelInstrumentationSampleSkippedIncomplete(
                    logger,
                    solarPanelId,
                    outcome.TiltDegrees,
                    outcome.CurrentMilliamps);
                return;
            }

            var sample = new PanelInstrumentationSample
            {
                SolarPanelId = panel.Id,
                RecordedAtUtc = outcome.TimestampUtc,
                TiltDegrees = outcome.TiltDegrees!.Value,
                CurrentMilliamps = outcome.CurrentMilliamps!.Value,
            };

            await sampleRepository.AddAsync(sample, cancellationToken).ConfigureAwait(false);
            ApplicationLog.PanelInstrumentationSamplePersisted(
                logger,
                solarPanelId,
                sample.RecordedAtUtc,
                sample.TiltDegrees,
                sample.CurrentMilliamps);
        }
        catch (SoCDeviceNotConnectedException ex)
        {
            ApplicationLog.PanelInstrumentationCaptureFailed(
                logger,
                solarPanelId,
                nameof(SoCDeviceNotConnectedException),
                ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ApplicationLog.PanelInstrumentationCaptureFailed(
                logger,
                solarPanelId,
                ex.GetType().Name,
                ex.Message);
        }
    }
}
