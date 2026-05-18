using SolarTracker.SoCContracts.Realtime.Contracts.Enums;

namespace SolarTracker.SoCContracts.Realtime.Contracts.Responses;

public readonly record struct ReadPanelInstrumentationResponse(
    PanelInstrumentationSampleStatus Status,
    double? TiltDegrees,
    double? CurrentMilliamps,
    DateTime TimestampUtc);
