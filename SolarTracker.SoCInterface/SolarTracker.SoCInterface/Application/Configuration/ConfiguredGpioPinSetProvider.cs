using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Application.Configuration;

internal sealed class ConfiguredGpioPinSetProvider(IOptions<SoCInterfaceClientOptions> options) : IGpioPinSetProvider
{
    public ConfiguredGpioPinSet GetRequired(Guid solarModuleGuid)
    {
        GpioPinSetOptions pinSet = options.Value.PinSets.FirstOrDefault(p => p.SolarModuleGuid == solarModuleGuid)
            ?? throw new InvalidOperationException(
                SoCInterfaceConfigurationTextCatalog.PinSetNotFound(solarModuleGuid));

        LinearMotorPinPair[] motorPinPairs = [.. pinSet.LinearMotors.Select(static motor => ToPinPair(motor))];
        LinearMotor[] linearMotors = [.. pinSet.LinearMotors
            .Select(static (motor, index) => new LinearMotor(index + 1, ToPinPair(motor)))];

        return new ConfiguredGpioPinSet(
            pinSet.SolarModuleGuid,
            ToDomain(pinSet.TiltSensor),
            ToDomain(pinSet.CurrentSensor),
            motorPinPairs,
            linearMotors);
    }

    public IReadOnlyList<ConfiguredGpioPinSet> ListPinSets() =>
        [.. options.Value.PinSets
            .OrderBy(pinSet => pinSet.SolarModuleGuid)
            .Select(pinSet => GetRequired(pinSet.SolarModuleGuid))];

    private static I2cSensorEndpoint ToDomain(I2cSensorOptions sensor) =>
        new(sensor.Type, sensor.MultiplexerChannel, sensor.DeviceAddress);

    private static LinearMotorPinPair ToPinPair(LinearMotorPinOptions motor) =>
        new(motor.MoveUpPin, motor.MoveDownPin);
}
