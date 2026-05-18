namespace SolarTracker.SoCContracts.Realtime.Contracts.Requests;

public readonly record struct SolarPanelHardwareRequest(int SolarPanelId, Guid SolarModuleGuid);
