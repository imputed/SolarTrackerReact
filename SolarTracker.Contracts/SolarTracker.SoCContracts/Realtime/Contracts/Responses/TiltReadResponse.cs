namespace SolarTracker.SoCContracts.Realtime.Contracts.Responses;

public readonly record struct TiltReadResponse(double Degrees, DateTime TimestampUtc);
