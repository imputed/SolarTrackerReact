using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Configuration;

internal sealed record ConfiguredGpioPinSet(
    Guid SolarModuleGuid,
    I2cSensorEndpoint TiltSensor,
    I2cSensorEndpoint CurrentSensor,
    IReadOnlyList<LinearMotorPinPair> MotorPinPairs,
    IReadOnlyList<LinearMotor> LinearMotors);
