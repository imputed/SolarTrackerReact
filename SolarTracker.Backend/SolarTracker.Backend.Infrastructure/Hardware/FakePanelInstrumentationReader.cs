using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

public sealed class FakePanelInstrumentationReader(
    ILogger<FakePanelInstrumentationReader> logger,
    TimeProvider timeProvider) : IPanelInstrumentationReader
{
    public ValueTask<PanelInstrumentationReadResult> ReadAsync(SolarPanel panel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);
        cancellationToken.ThrowIfCancellationRequested();

        InfrastructureLog.SimulatingPanelInstrumentationRead(
            logger,
            panel.InstallationSiteId,
            panel.Id);

        DateTime timestampUtc = timeProvider.GetUtcNow().UtcDateTime;
        return ValueTask.FromResult(new PanelInstrumentationReadResult(
            IsComplete: true,
            TiltDegrees: 45d,
            CurrentMilliamps: 1250.75d,
            TimestampUtc: timestampUtc));
    }
}
