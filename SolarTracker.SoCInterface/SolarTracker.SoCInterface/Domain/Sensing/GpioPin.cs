using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Sensing;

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
