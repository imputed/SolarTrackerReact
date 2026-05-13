using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// One physical linear motor attached to a SoC, identified by the backend's
/// motor id and described by its GPIO pin pair. The id is carried through to
/// failure diagnostics so the backend can correlate it to the original motor.
/// </summary>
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
