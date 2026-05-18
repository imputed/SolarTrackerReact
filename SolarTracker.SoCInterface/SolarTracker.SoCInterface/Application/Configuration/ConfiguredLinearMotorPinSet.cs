using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Configuration;

internal readonly record struct ConfiguredLinearMotorPinSet(Guid SolarModuleGuid, int LinearMotorId, LinearMotorPinPair Pins);
