namespace SolarTracker.SoCInterface.Domain.Sensing;

/// <summary>
/// Tilt sensor reading expressed in degrees, clamped to the supported
/// <c>0–90°</c> range, together with the UTC capture timestamp.
/// </summary>
/// <param name="Degrees">Captured tilt, guaranteed within <c>[0, 90]</c>.</param>
/// <param name="TimestampUtc">UTC moment at which the sensor read finished.</param>
public readonly record struct TiltMeasurement(double Degrees, DateTime TimestampUtc)
{
    public const double MinDegrees = 0d;
    public const double MaxDegrees = 90d;

    /// <summary>
    /// Builds a <see cref="TiltMeasurement"/> by clamping a raw degree value into the supported range.
    /// </summary>
    public static TiltMeasurement Clamp(double rawDegrees, DateTime timestampUtc) =>
        new(Math.Clamp(rawDegrees, MinDegrees, MaxDegrees), timestampUtc);
}
