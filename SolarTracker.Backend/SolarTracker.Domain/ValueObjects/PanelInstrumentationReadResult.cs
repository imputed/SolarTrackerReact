namespace SolarTracker.Domain.ValueObjects;

public sealed record PanelInstrumentationReadResult(
    bool IsComplete,
    double? TiltDegrees,
    double? CurrentMilliamps,
    DateTime TimestampUtc);
