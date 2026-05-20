namespace SolarTracker.Application.Dtos.PanelInstrumentation;

public sealed record LivePanelInstrumentationDto(
    int SolarPanelId,
    bool IsComplete,
    double? TiltDegrees,
    double? CurrentMilliamps,
    DateTime TimestampUtc);
