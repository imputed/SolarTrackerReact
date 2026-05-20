using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Domain.Abstractions;

public interface IPanelInstrumentationReader
{
    ValueTask<PanelInstrumentationReadResult> ReadAsync(SolarPanel panel, CancellationToken cancellationToken);
}
