using System.Globalization;
using SolarTracker.Application.Analysis.Common;

namespace SolarTracker.Infrastructure.Errors;

internal static class InfrastructureTextCatalog
{
    private const string UnsupportedIntegerOperatorTemplate = "Operator {0} is not supported for integer fields.";
    private const string UnsupportedStringOperatorTemplate = "Operator {0} is not supported for string fields.";
    private const string UnsupportedDoubleOperatorTemplate = "Operator {0} is not supported for double fields.";
    private const string UnsupportedLongOperatorTemplate = "Operator {0} is not supported for long fields.";

    internal static string UnsupportedIntegerOperator(ScalarComparisonOperator op) =>
        string.Format(CultureInfo.InvariantCulture, UnsupportedIntegerOperatorTemplate, op);

    internal static string UnsupportedStringOperator(ScalarComparisonOperator op) =>
        string.Format(CultureInfo.InvariantCulture, UnsupportedStringOperatorTemplate, op);

    internal static string UnsupportedDoubleOperator(ScalarComparisonOperator op) =>
        string.Format(CultureInfo.InvariantCulture, UnsupportedDoubleOperatorTemplate, op);

    internal static string UnsupportedLongOperator(ScalarComparisonOperator op) =>
        string.Format(CultureInfo.InvariantCulture, UnsupportedLongOperatorTemplate, op);
}
