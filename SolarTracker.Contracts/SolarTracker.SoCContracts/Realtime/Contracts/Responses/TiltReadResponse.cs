namespace SolarTracker.SoCContracts.Realtime.Contracts;

public readonly record struct TiltReadResponse(double Degrees, DateTime TimestampUtc);
