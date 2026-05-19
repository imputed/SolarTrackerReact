using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class StepDurationUnitTests
{
    [Fact]
    public void Constructor_PositiveMs_ExposesMillisecondsAndTimeSpan()
    {
        StepDuration duration = new(250);

        Assert.Equal(250, duration.Milliseconds);
        Assert.Equal(TimeSpan.FromMilliseconds(250), duration.ToTimeSpan());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveMs_Throws(int milliseconds)
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new StepDuration(milliseconds));

        Assert.Equal("milliseconds", ex.ParamName);
    }
}
