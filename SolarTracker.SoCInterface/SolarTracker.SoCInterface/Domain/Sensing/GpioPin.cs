using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Sensing;

/// <summary>
/// Non-negative GPIO pin number used by a sensor or motor port. Wrapping the
/// number in a domain type prevents accidental swaps with arbitrary integers
/// (e.g. installation-site id, sample count).
/// </summary>
public readonly record struct GpioPin
{
    public GpioPin(int number)
    {
        if (number < 0)
            throw new ArgumentOutOfRangeException(nameof(number), number, DomainTextCatalog.GpioPinMustBeNonNegative);

        Number = number;
    }

    public int Number { get; }

    public override string ToString() => Number.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
