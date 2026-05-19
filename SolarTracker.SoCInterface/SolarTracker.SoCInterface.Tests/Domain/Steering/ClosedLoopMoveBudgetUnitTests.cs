using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveBudgetUnitTests
{
    [Fact]
    public void Constructor_ValidArguments_ExposesProperties()
    {
        StepDuration step = new(200);

        ClosedLoopMoveBudget budget = new(thresholdDegrees: 0.5d, stepDuration: step, maxSteps: 12);

        Assert.Equal(0.5d, budget.ThresholdDegrees);
        Assert.Equal(step, budget.StepDuration);
        Assert.Equal(12, budget.MaxSteps);
    }

    [Theory]
    [InlineData(-0.1d)]
    [InlineData(double.NaN)]
    public void Constructor_InvalidThreshold_Throws(double threshold)
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ClosedLoopMoveBudget(threshold, new StepDuration(100), 5));

        Assert.Equal("thresholdDegrees", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Constructor_NonPositiveMaxSteps_Throws(int maxSteps)
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ClosedLoopMoveBudget(0.5d, new StepDuration(100), maxSteps));

        Assert.Equal("maxSteps", ex.ParamName);
    }
}
