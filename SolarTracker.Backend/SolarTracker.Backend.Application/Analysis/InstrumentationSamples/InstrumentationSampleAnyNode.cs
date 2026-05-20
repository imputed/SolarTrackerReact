namespace SolarTracker.Application.Analysis.InstrumentationSamples;

public sealed record InstrumentationSampleAnyNode(
    IReadOnlyList<InstrumentationSampleAnalysisNode> Items) : InstrumentationSampleAnalysisNode;
