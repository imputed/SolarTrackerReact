namespace SolarTracker.SoCContracts.Realtime.Contracts.Requests;

public readonly record struct LinearMotorHardwareRequest(int SolarPanelId, Guid SolarModuleGuid, int LinearMotorId);
