namespace SolarTracker.SoCContracts.Realtime.Contracts.Requests;

public readonly record struct ReadPanelInstrumentationRequest(
    int InstallationSiteId,
    int SolarPanelId,
    Guid SolarModuleGuid);
