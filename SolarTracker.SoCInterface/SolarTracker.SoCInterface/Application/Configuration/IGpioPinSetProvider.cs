namespace SolarTracker.SoCInterface.Application.Configuration;

internal interface IGpioPinSetProvider
{
    ConfiguredGpioPinSet GetRequired(Guid solarModuleGuid);

    ConfiguredLinearMotorPinSet GetRequiredLinearMotor(Guid solarModuleGuid, int linearMotorId);

    IReadOnlyList<ConfiguredLinearMotorPinSet> ListLinearMotors();
}
