namespace SolarTracker.SoCInterface.Domain.Sensing;

public readonly record struct CurrentMeasurement(double Milliamps, DateTime TimestampUtc)
{
    public const double MinMilliamps = 0d;
    public const double MaxMilliamps = 1_000_000d;

    public static CurrentMeasurement Clamp(double rawMilliamps, DateTime timestampUtc) =>
        new(Math.Clamp(rawMilliamps, MinMilliamps, MaxMilliamps), timestampUtc);
}
