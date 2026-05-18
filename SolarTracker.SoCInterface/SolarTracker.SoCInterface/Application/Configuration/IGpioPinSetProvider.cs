namespace SolarTracker.SoCInterface.Application.Configuration;

internal interface IGpioPinSetProvider
{
    ConfiguredGpioPinSet GetRequired(int solarPanelId);

    ConfiguredLinearMotorPinSet GetRequiredLinearMotor(int solarPanelId, int linearMotorId);

    IReadOnlyList<ConfiguredLinearMotorPinSet> ListLinearMotors();
}
