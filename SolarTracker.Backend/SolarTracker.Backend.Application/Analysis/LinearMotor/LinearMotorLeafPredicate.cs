
using SolarTracker.Application.Enums;
namespace SolarTracker.Application.Analysis.LinearMotor;

public sealed record LinearMotorLeafPredicate(
    LinearMotorAnalyzeField Field,
    ScalarComparisonOperator Operator,
    int? IntValue,
    string? TextValue) : LinearMotorAnalysisNode;
