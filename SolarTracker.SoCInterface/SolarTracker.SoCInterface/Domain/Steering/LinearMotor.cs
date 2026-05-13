using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

public sealed class LinearMotor
{
    public LinearMotor(int id, LinearMotorPinPair pins)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), id, DomainTextCatalog.LinearMotorIdMustBePositive);

        Id = id;
        Pins = pins;
    }

    public int Id { get; }

    public LinearMotorPinPair Pins { get; }
}
