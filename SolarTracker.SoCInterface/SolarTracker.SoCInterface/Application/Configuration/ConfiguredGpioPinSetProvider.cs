using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Application.Configuration;

internal sealed class ConfiguredGpioPinSetProvider(IOptions<SoCInterfaceClientOptions> options) : IGpioPinSetProvider
{
    public ConfiguredGpioPinSet GetRequired(int solarPanelId)
    {
        GpioPinSetOptions pinSet = options.Value.PinSets.FirstOrDefault(p => p.SolarPanelId == solarPanelId)
            ?? throw new InvalidOperationException(
                SoCInterfaceConfigurationTextCatalog.PinSetNotFound(solarPanelId));

        LinearMotorPinPair[] motorPinPairs = [.. pinSet.LinearMotors
            .Select(static motor => new LinearMotorPinPair(motor.MoveUpPin, motor.MoveDownPin))];
        LinearMotor[] linearMotors = [.. pinSet.LinearMotors
            .Select(static motor => new LinearMotor(
                motor.LinearMotorId,
                new LinearMotorPinPair(motor.MoveUpPin, motor.MoveDownPin)))];

        return new ConfiguredGpioPinSet(
            pinSet.SolarPanelId,
            ToDomain(pinSet.TiltSensor),
            ToDomain(pinSet.CurrentSensor),
            motorPinPairs,
            linearMotors);
    }

    public ConfiguredLinearMotorPinSet GetRequiredLinearMotor(int solarPanelId, int linearMotorId)
    {
        GpioPinSetOptions pinSet = options.Value.PinSets.FirstOrDefault(p => p.SolarPanelId == solarPanelId)
            ?? throw new InvalidOperationException(
                SoCInterfaceConfigurationTextCatalog.PinSetNotFound(solarPanelId));

        LinearMotorPinOptions motor = pinSet.LinearMotors.FirstOrDefault(m => m.LinearMotorId == linearMotorId)
            ?? throw new InvalidOperationException(
                SoCInterfaceConfigurationTextCatalog.LinearMotorPinSetNotFound(solarPanelId, linearMotorId));

        return new ConfiguredLinearMotorPinSet(
            pinSet.SolarPanelId,
            motor.LinearMotorId,
            new LinearMotorPinPair(motor.MoveUpPin, motor.MoveDownPin));
    }

    public IReadOnlyList<ConfiguredLinearMotorPinSet> ListLinearMotors()
    {
        List<ConfiguredLinearMotorPinSet> linearMotors = [];
        foreach (GpioPinSetOptions pinSet in options.Value.PinSets)
        {
            foreach (LinearMotorPinOptions motor in pinSet.LinearMotors)
            {
                linearMotors.Add(new ConfiguredLinearMotorPinSet(
                    pinSet.SolarPanelId,
                    motor.LinearMotorId,
                    new LinearMotorPinPair(motor.MoveUpPin, motor.MoveDownPin)));
            }
        }

        return linearMotors
            .OrderBy(motor => motor.SolarPanelId)
            .ThenBy(motor => motor.LinearMotorId)
            .ToList();
    }

    private static I2cSensorEndpoint ToDomain(I2cSensorOptions sensor) =>
        new(sensor.Type, sensor.MultiplexerChannel, sensor.DeviceAddress);
}
