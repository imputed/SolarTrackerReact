using FluentValidation;
using SolarTracker.Api.Validation;
using SolarTracker.Application.Analysis.InstrumentationSamples;

using SolarTracker.Application.Enums;
namespace SolarTracker.Api.Validation.Analyze;

public sealed class InstrumentationSampleAnalyzeRequestValidator : AbstractValidator<InstrumentationSampleAnalyzeRequest>
{
    private const int MaxDepth = 32;
    private const int MaxLeafCount = 100;

    public InstrumentationSampleAnalyzeRequestValidator()
    {
        RuleFor(r => r.Take).InclusiveBetween(1, 100);
        RuleFor(r => r.Skip).GreaterThanOrEqualTo(0);
        RuleFor(r => r.SortBy).Must(f => !f.HasValue || Enum.IsDefined(f.Value))
            .WithMessage(ValidationMessageCatalog.SortByMustBeDefinedWhitelistedField());
        RuleFor(r => r).Custom(ValidateGraph);
    }

    private static void ValidateGraph(
        InstrumentationSampleAnalyzeRequest request,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context)
    {
        var leafCounter = new LeafCounter();
        ValidateNode(request.Filter, context, "filter", 0, leafCounter);

        if (leafCounter.Count > MaxLeafCount)
        {
            context.AddFailure(
                nameof(InstrumentationSampleAnalyzeRequest.Filter),
                ValidationMessageCatalog.MaximumPredicateLeavesSupported(MaxLeafCount));
        }
    }

    private static void ValidateNode(
        InstrumentationSampleAnalysisNode? node,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context,
        string path,
        int depth,
        LeafCounter leafCounter)
    {
        if (node is null)
            return;

        if (depth > MaxDepth)
        {
            context.AddFailure(path, ValidationMessageCatalog.FilterNestingMustNotExceed(MaxDepth));
            return;
        }

        switch (node)
        {
            case InstrumentationSampleLeafPredicate leaf:
                ValidateLeaf(leaf, context, $"{path}.{leaf.Field}", leafCounter);
                break;
            case InstrumentationSampleAllNode all:
                ValidateItems(all.Items, context, path, $"{path}.items", depth, leafCounter, "All");
                break;
            case InstrumentationSampleAnyNode any:
                ValidateItems(any.Items, context, path, $"{path}.items", depth, leafCounter, "Any");
                break;
        }
    }

    private static void ValidateItems(
        IReadOnlyList<InstrumentationSampleAnalysisNode>? items,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context,
        string path,
        string itemsPath,
        int depth,
        LeafCounter leafCounter,
        string combiner)
    {
        if (items is null)
        {
            context.AddFailure(itemsPath, ValidationMessageCatalog.CombinerItemsCannotBeNull(combiner));
            return;
        }

        int i = 0;
        foreach (InstrumentationSampleAnalysisNode item in items)
        {
            ValidateNode(item, context, $"{path}[{i}]", depth + 1, leafCounter);
            i++;
        }
    }

    private static void ValidateLeaf(
        InstrumentationSampleLeafPredicate leaf,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context,
        string path,
        LeafCounter leafCounter)
    {
        leafCounter.Count++;

        if (!Enum.IsDefined(leaf.Field))
        {
            context.AddFailure(path, ValidationMessageCatalog.PredicateFieldMustBeDefinedOnWhitelist());
            return;
        }

        switch (leaf.Field)
        {
            case InstrumentationSampleAnalyzeField.Id:
            case InstrumentationSampleAnalyzeField.SolarPanelId:
                ValidateIntLeaf(leaf, context, path);
                break;
            case InstrumentationSampleAnalyzeField.TiltDegrees:
            case InstrumentationSampleAnalyzeField.CurrentMilliamps:
                ValidateDoubleLeaf(leaf, context, path);
                break;
            case InstrumentationSampleAnalyzeField.RecordedAtUtc:
                context.AddFailure(path, ValidationMessageCatalog.FieldNotUsableInFilterPredicates(leaf.Field));
                break;
            default:
                context.AddFailure(path, ValidationMessageCatalog.FieldNotWhitelistedRootScalar(leaf.Field));
                break;
        }
    }

    private static void ValidateIntLeaf(
        InstrumentationSampleLeafPredicate leaf,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context,
        string path)
    {
        if (leaf.IntValue is null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueRequiredForIntegerWhitelistFields(nameof(leaf.IntValue)));
        }

        if (leaf.DoubleValue is not null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueMustNotBeSetForIntegerWhitelistFields(nameof(leaf.DoubleValue)));
        }

        if (leaf.TextValue is not null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueMustNotBeSetForIntegerWhitelistFields(nameof(leaf.TextValue)));
        }

        if (!AnalyzeOperatorRules.AllowsIntOperands(leaf.Operator))
        {
            context.AddFailure(nameof(leaf.Operator), ValidationMessageCatalog.OperatorNotPermittedForIntegerFields(leaf.Operator));
        }
    }

    private static void ValidateDoubleLeaf(
        InstrumentationSampleLeafPredicate leaf,
        ValidationContext<InstrumentationSampleAnalyzeRequest> context,
        string path)
    {
        if (leaf.DoubleValue is null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueRequiredForDoubleWhitelistFields(nameof(leaf.DoubleValue)));
        }

        if (leaf.IntValue is not null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueMustNotBeSetForIntegerWhitelistFields(nameof(leaf.IntValue)));
        }

        if (leaf.TextValue is not null)
        {
            context.AddFailure(path, ValidationMessageCatalog.ValueMustNotBeSetForIntegerWhitelistFields(nameof(leaf.TextValue)));
        }

        if (!AnalyzeOperatorRules.AllowsDoubleOperands(leaf.Operator))
        {
            context.AddFailure(nameof(leaf.Operator), ValidationMessageCatalog.OperatorNotPermittedForIntegerFields(leaf.Operator));
        }
    }

    private sealed class LeafCounter
    {
        internal int Count;
    }
}
