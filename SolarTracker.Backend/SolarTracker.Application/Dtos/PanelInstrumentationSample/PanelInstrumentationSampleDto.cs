namespace SolarTracker.Application.Dtos.PanelInstrumentationSample;

public readonly record struct PanelInstrumentationSampleDto(
    long Id,
    int SolarPanelId,
    DateTime RecordedAtUtc,
    double TiltDegrees,
    double CurrentMilliamps);
