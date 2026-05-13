namespace SolarTracker.Application.Realtime.Contracts;

public readonly record struct ReadPanelInstrumentationResponse(
    PanelInstrumentationSampleStatus Status,
    double? TiltDegrees,
    double? CurrentMilliamps,
    DateTime TimestampUtc);
