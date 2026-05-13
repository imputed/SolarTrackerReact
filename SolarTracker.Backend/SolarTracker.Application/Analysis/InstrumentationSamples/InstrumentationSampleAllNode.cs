namespace SolarTracker.Application.Analysis.InstrumentationSamples;

public sealed record InstrumentationSampleAllNode(
    IReadOnlyList<InstrumentationSampleAnalysisNode> Items) : InstrumentationSampleAnalysisNode;
