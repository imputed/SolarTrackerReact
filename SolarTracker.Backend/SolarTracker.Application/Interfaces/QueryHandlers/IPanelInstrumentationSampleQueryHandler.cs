using SolarTracker.Application.Analysis.InstrumentationSamples;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Interfaces.QueryHandlers;

public interface IPanelInstrumentationSampleQueryHandler
{
    ValueTask<IReadOnlyList<PanelInstrumentationSample>> AnalyzeAsync(
        InstrumentationSampleAnalyzeRequest request,
        CancellationToken cancellationToken);
}
