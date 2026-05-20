using SolarTracker.Application.Enums;

namespace SolarTracker.Application.Analysis.InstrumentationSamples;

public sealed record InstrumentationSampleAnalyzeRequest(
    InstrumentationSampleAnalysisNode? Filter,
    InstrumentationSampleAnalyzeField? SortBy,
    bool SortDescending = false,
    int Skip = 0,
    int Take = 50);
