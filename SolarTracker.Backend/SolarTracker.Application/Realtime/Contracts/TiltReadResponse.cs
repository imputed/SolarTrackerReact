namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Wire-level reply for <see cref="SoCInterfaceHubMethods.Client.ReadTilt"/>:
/// a single tilt measurement captured by the SoC's local sensor stack.
/// </summary>
/// <param name="Degrees">Measured tilt in degrees, clamped by the SoC to its supported range.</param>
/// <param name="TimestampUtc">UTC timestamp at which the SoC completed the measurement.</param>
public readonly record struct TiltReadResponse(double Degrees, DateTime TimestampUtc);
