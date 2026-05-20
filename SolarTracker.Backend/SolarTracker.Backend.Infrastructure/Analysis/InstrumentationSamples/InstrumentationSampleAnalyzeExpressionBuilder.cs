using System.Linq.Expressions;
using SolarTracker.Application.Analysis.InstrumentationSamples;
using SolarTracker.Infrastructure.Analysis.Common;
using SolarTracker.Infrastructure.Persistence.Entities;

using SolarTracker.Application.Enums;
namespace SolarTracker.Infrastructure.Analysis.InstrumentationSamples;

internal static class InstrumentationSampleAnalyzeExpressionBuilder
{
    internal static Expression<Func<PanelInstrumentationSampleDb, bool>> BuildPredicate(
        InstrumentationSampleAnalysisNode? root)
    {
        ParameterExpression parameter = Expression.Parameter(typeof(PanelInstrumentationSampleDb), "sample");
        Expression body = root is null ? Expression.Constant(true) : Build(parameter, root);
        return Expression.Lambda<Func<PanelInstrumentationSampleDb, bool>>(body, parameter);
    }

    private static Expression Build(ParameterExpression parameter, InstrumentationSampleAnalysisNode node) =>
        node switch
        {
            InstrumentationSampleLeafPredicate leaf => BuildLeaf(parameter, leaf),
            InstrumentationSampleAllNode all => Aggregators.CombineAll(MapChildren(parameter, all.Items)),
            InstrumentationSampleAnyNode any => Aggregators.CombineAny(MapChildren(parameter, any.Items)),
            _ => throw new ArgumentOutOfRangeException(nameof(node), node.GetType().Name, null),
        };

    private static List<Expression> MapChildren(
        ParameterExpression parameter,
        IReadOnlyList<InstrumentationSampleAnalysisNode> nodes) =>
        nodes.Select(child => Build(parameter, child)).ToList();

    private static Expression BuildLeaf(ParameterExpression parameter, InstrumentationSampleLeafPredicate leaf) =>
        leaf.Field switch
        {
            InstrumentationSampleAnalyzeField.Id => Primitives.LongComparison(
                Expression.Property(parameter, nameof(PanelInstrumentationSampleDb.Id)),
                leaf.Operator,
                leaf.IntValue!.Value),
            InstrumentationSampleAnalyzeField.SolarPanelId => Primitives.IntComparison(
                Expression.Property(parameter, nameof(PanelInstrumentationSampleDb.SolarPanelId)),
                leaf.Operator,
                leaf.IntValue!.Value),
            InstrumentationSampleAnalyzeField.TiltDegrees => Primitives.DoubleComparison(
                Expression.Property(parameter, nameof(PanelInstrumentationSampleDb.TiltDegrees)),
                leaf.Operator,
                leaf.DoubleValue!.Value),
            InstrumentationSampleAnalyzeField.CurrentMilliamps => Primitives.DoubleComparison(
                Expression.Property(parameter, nameof(PanelInstrumentationSampleDb.CurrentMilliamps)),
                leaf.Operator,
                leaf.DoubleValue!.Value),
            InstrumentationSampleAnalyzeField.RecordedAtUtc =>
                throw new NotSupportedException("Filtering on RecordedAtUtc is not supported."),
            _ => throw new ArgumentOutOfRangeException(nameof(leaf.Field), leaf.Field, null),
        };
}
