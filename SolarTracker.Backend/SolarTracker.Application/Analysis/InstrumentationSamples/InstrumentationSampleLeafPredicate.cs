
using SolarTracker.Application.Enums;
namespace SolarTracker.Application.Analysis.InstrumentationSamples;

public sealed record InstrumentationSampleLeafPredicate(
    InstrumentationSampleAnalyzeField Field,
    ScalarComparisonOperator Operator,
    int? IntValue,
    double? DoubleValue,
    string? TextValue) : InstrumentationSampleAnalysisNode;
