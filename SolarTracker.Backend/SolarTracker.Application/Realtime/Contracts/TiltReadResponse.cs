namespace SolarTracker.Application.Realtime.Contracts;

public readonly record struct TiltReadResponse(double Degrees, DateTime TimestampUtc);
