namespace SolarTracker.Application.Realtime.Contracts;

public readonly record struct ReadPanelInstrumentationRequest(
    int InstallationSiteId,
    int TiltGpioPin,
    int CurrentGpioPin);
