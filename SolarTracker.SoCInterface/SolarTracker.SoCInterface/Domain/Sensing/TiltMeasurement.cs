namespace SolarTracker.SoCInterface.Domain.Sensing;

public readonly record struct TiltMeasurement(double Degrees, DateTime TimestampUtc)
{
    public const double MinDegrees = 0d;
    public const double MaxDegrees = 90d;

    public static TiltMeasurement Clamp(double rawDegrees, DateTime timestampUtc) =>
        new(Math.Clamp(rawDegrees, MinDegrees, MaxDegrees), timestampUtc);
}
