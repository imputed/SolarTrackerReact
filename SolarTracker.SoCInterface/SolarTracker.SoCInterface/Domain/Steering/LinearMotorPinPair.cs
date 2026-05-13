using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Pair of GPIO pin numbers that drive a single linear motor. The pair enforces
/// the invariant that the move-up and move-down pins must differ and be
/// non-negative; it also knows which pin to energise for a
/// <see cref="SteeringDirection"/>.
/// </summary>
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

    /// <summary>Returns the active pin for the requested direction.</summary>
    public int ActivePinFor(SteeringDirection direction) => direction switch
    {
        SteeringDirection.Up => MoveUpPin,
        SteeringDirection.Down => MoveDownPin,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, DomainTextCatalog.UnknownSteeringDirection(direction)),
    };
}
