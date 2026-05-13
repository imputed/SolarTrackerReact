using System.Linq.Expressions;
using SolarTracker.Application.Analysis.Common;
using SolarTracker.Infrastructure.Errors;

namespace SolarTracker.Infrastructure.Analysis.Common;

internal static class Primitives
{
    internal static Expression IntComparison(MemberExpression property, ScalarComparisonOperator op, int value)
    {
        Expression rhs = Expression.Constant(value);
        return op switch
        {
            ScalarComparisonOperator.Equal => Expression.Equal(property, rhs),
            ScalarComparisonOperator.NotEqual => Expression.NotEqual(property, rhs),
            ScalarComparisonOperator.GreaterThan => Expression.GreaterThan(property, rhs),
            ScalarComparisonOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, rhs),
            ScalarComparisonOperator.LessThan => Expression.LessThan(property, rhs),
            ScalarComparisonOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, rhs),
            _ => throw new NotSupportedException(InfrastructureTextCatalog.UnsupportedIntegerOperator(op)),
        };
    }

    internal static Expression LongComparison(MemberExpression property, ScalarComparisonOperator op, long value)
    {
        Expression rhs = Expression.Constant(value);
        return op switch
        {
            ScalarComparisonOperator.Equal => Expression.Equal(property, rhs),
            ScalarComparisonOperator.NotEqual => Expression.NotEqual(property, rhs),
            ScalarComparisonOperator.GreaterThan => Expression.GreaterThan(property, rhs),
            ScalarComparisonOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, rhs),
            ScalarComparisonOperator.LessThan => Expression.LessThan(property, rhs),
            ScalarComparisonOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, rhs),
            _ => throw new NotSupportedException(InfrastructureTextCatalog.UnsupportedLongOperator(op)),
        };
    }

    internal static Expression DoubleComparison(MemberExpression property, ScalarComparisonOperator op, double value)
    {
        Expression rhs = Expression.Constant(value);
        return op switch
        {
            ScalarComparisonOperator.Equal => Expression.Equal(property, rhs),
            ScalarComparisonOperator.NotEqual => Expression.NotEqual(property, rhs),
            ScalarComparisonOperator.GreaterThan => Expression.GreaterThan(property, rhs),
            ScalarComparisonOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, rhs),
            ScalarComparisonOperator.LessThan => Expression.LessThan(property, rhs),
            ScalarComparisonOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, rhs),
            _ => throw new NotSupportedException(InfrastructureTextCatalog.UnsupportedDoubleOperator(op)),
        };
    }

    internal static Expression StringComparison(MemberExpression property, ScalarComparisonOperator op, string text)
    {
        Expression valueExpr = Expression.Constant(text, typeof(string));
        Expression lowerValueExpr = Expression.Constant(text.ToLowerInvariant(), typeof(string));
        MethodCallExpression lowerProperty = Expression.Call(property, nameof(string.ToLower), Type.EmptyTypes);

        return op switch
        {
            ScalarComparisonOperator.Equal => Expression.Equal(property, valueExpr),
            ScalarComparisonOperator.NotEqual => Expression.NotEqual(property, valueExpr),
            ScalarComparisonOperator.GreaterThan => Expression.GreaterThan(property, valueExpr),
            ScalarComparisonOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, valueExpr),
            ScalarComparisonOperator.LessThan => Expression.LessThan(property, valueExpr),
            ScalarComparisonOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, valueExpr),
            ScalarComparisonOperator.Contains =>
                Expression.AndAlso(
                    Expression.NotEqual(property, Expression.Constant(null, property.Type)),
                    Expression.Call(lowerProperty, nameof(string.Contains), Type.EmptyTypes, lowerValueExpr)),
            ScalarComparisonOperator.StartsWith =>
                Expression.AndAlso(
                    Expression.NotEqual(property, Expression.Constant(null, property.Type)),
                    Expression.Call(lowerProperty, nameof(string.StartsWith), Type.EmptyTypes, lowerValueExpr)),
            _ => throw new NotSupportedException(InfrastructureTextCatalog.UnsupportedStringOperator(op)),
        };
    }
}
