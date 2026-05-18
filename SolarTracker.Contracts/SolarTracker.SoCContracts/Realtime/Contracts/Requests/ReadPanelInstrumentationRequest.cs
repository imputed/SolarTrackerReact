namespace SolarTracker.SoCContracts.Realtime.Contracts;

public readonly record struct ReadPanelInstrumentationRequest(
    int InstallationSiteId,
    int SolarPanelId);
