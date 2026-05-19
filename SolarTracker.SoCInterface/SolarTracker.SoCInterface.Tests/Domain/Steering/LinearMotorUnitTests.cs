using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class LinearMotorUnitTests
{
    [Fact]
    public void Constructor_PositiveId_ExposesProperties()
    {
        LinearMotorPinPair pins = new(moveUpPin: 11, moveDownPin: 12);
        LinearMotor motor = new(id: 30, pins: pins);

        Assert.Equal(30, motor.Id);
        Assert.Equal(pins, motor.Pins);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveId_Throws(int id)
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new LinearMotor(id, new LinearMotorPinPair(11, 12)));

        Assert.Equal("id", ex.ParamName);
    }
}
