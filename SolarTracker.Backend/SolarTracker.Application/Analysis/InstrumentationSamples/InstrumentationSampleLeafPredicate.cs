using SolarTracker.Application.Analysis.Common;

namespace SolarTracker.Application.Analysis.InstrumentationSamples;

public sealed record InstrumentationSampleLeafPredicate(
    InstrumentationSampleAnalyzeField Field,
    ScalarComparisonOperator Operator,
    int? IntValue,
    double? DoubleValue,
    string? TextValue) : InstrumentationSampleAnalysisNode;
