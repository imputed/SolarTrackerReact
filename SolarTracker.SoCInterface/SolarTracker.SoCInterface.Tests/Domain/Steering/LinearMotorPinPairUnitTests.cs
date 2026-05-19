using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class LinearMotorPinPairUnitTests
{
    [Fact]
    public void Constructor_ValidPins_ExposesProperties()
    {
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);

        Assert.Equal(17, pins.MoveUpPin);
        Assert.Equal(27, pins.MoveDownPin);
    }

    [Fact]
    public void Constructor_EqualPins_Throws()
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => new LinearMotorPinPair(moveUpPin: 17, moveDownPin: 17));

        Assert.Equal("moveDownPin", ex.ParamName);
    }

    [Theory]
    [InlineData(-1, 17, "moveUpPin")]
    [InlineData(17, -1, "moveDownPin")]
    public void Constructor_NegativePin_Throws(int up, int down, string expectedParamName)
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new LinearMotorPinPair(moveUpPin: up, moveDownPin: down));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    [Theory]
    [InlineData(SteeringDirection.Up, 17)]
    [InlineData(SteeringDirection.Down, 27)]
    public void ActivePinFor_ReturnsExpectedPin(SteeringDirection direction, int expectedPin)
    {
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);

        int active = pins.ActivePinFor(direction);

        Assert.Equal(expectedPin, active);
    }

    [Fact]
    public void ActivePinFor_UnknownDirection_Throws()
    {
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => pins.ActivePinFor((SteeringDirection)999));
    }
}
