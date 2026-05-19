using SolarTracker.SoCInterface.Domain.Errors;

using SolarTracker.SoCInterface.Enums;
namespace SolarTracker.SoCInterface.Domain.Steering;

public readonly record struct LinearMotorPinPair
{
    public LinearMotorPinPair(int moveUpPin, int moveDownPin)
    {
        if (moveUpPin < 0)
            throw new ArgumentOutOfRangeException(nameof(moveUpPin), moveUpPin, DomainTextCatalog.GpioPinMustBeNonNegative);
        if (moveDownPin < 0)
            throw new ArgumentOutOfRangeException(nameof(moveDownPin), moveDownPin, DomainTextCatalog.GpioPinMustBeNonNegative);
        if (moveUpPin == moveDownPin)
            throw new ArgumentException(DomainTextCatalog.LinearMotorPinPairMustDiffer, nameof(moveDownPin));

        MoveUpPin = moveUpPin;
        MoveDownPin = moveDownPin;
    }

    public int MoveUpPin { get; }

    public int MoveDownPin { get; }

    public int ActivePinFor(SteeringDirection direction) => direction switch
    {
        SteeringDirection.Up => MoveUpPin,
        SteeringDirection.Down => MoveDownPin,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, DomainTextCatalog.UnknownSteeringDirection(direction)),
    };
}
