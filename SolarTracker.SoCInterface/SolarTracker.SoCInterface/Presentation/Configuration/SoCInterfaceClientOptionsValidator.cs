using Microsoft.Extensions.Options;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

internal sealed class SoCInterfaceClientOptionsValidator : IValidateOptions<SoCInterfaceClientOptions>
{
    public ValidateOptionsResult Validate(string? name, SoCInterfaceClientOptions options)
    {
        List<string> failures = [];
        AddI2cFailures(options.I2c, failures);

        if (options.PinSets.Count == 0)
        {
            failures.Add(SoCInterfaceConfigurationTextCatalog.PinSetsRequired());
            return ValidateOptionsResult.Fail(failures);
        }

        HashSet<int> solarPanelIds = [];
        foreach (GpioPinSetOptions pinSet in options.PinSets)
        {
            if (pinSet.SolarPanelId <= 0)
                failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidSolarPanelId(pinSet.SolarPanelId));

            if (!solarPanelIds.Add(pinSet.SolarPanelId))
                failures.Add(SoCInterfaceConfigurationTextCatalog.DuplicateSolarPanelPinSet(pinSet.SolarPanelId));

            if (pinSet.LinearMotors.Count == 0)
                failures.Add(SoCInterfaceConfigurationTextCatalog.PinSetLinearMotorRequired(pinSet.SolarPanelId));

            AddSensorFailures(pinSet.SolarPanelId, nameof(GpioPinSetOptions.TiltSensor), pinSet.TiltSensor, failures);
            AddSensorFailures(pinSet.SolarPanelId, nameof(GpioPinSetOptions.CurrentSensor), pinSet.CurrentSensor, failures);
            AddDuplicatePinFailures(pinSet, failures);
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }

    private static void AddI2cFailures(I2cBusOptions i2c, List<string> failures)
    {
        if (i2c.BusId < 0)
            failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidI2cBusId(i2c.BusId));

        AddHardwareTypeFailure("I2c.Multiplexer", i2c.Multiplexer.Type, failures);
        AddI2cAddressFailure("TCA9548A", i2c.Multiplexer.Address, failures);
    }

    private static void AddSensorFailures(
        int solarPanelId,
        string sensorName,
        I2cSensorOptions? sensor,
        List<string> failures)
    {
        if (sensor is null)
        {
            failures.Add(SoCInterfaceConfigurationTextCatalog.MissingSensor(solarPanelId, sensorName));
            return;
        }

        AddHardwareTypeFailure(sensorName, sensor.Type, failures);
        AddI2cAddressFailure(sensorName, sensor.DeviceAddress, failures);
        if (sensor.MultiplexerChannel is < 0 or > 7)
            failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidMultiplexerChannel(sensorName, sensor.MultiplexerChannel));
    }

    private static void AddHardwareTypeFailure(string name, string type, List<string> failures)
    {
        if (string.IsNullOrWhiteSpace(type))
            failures.Add(SoCInterfaceConfigurationTextCatalog.MissingHardwareType(name));
    }

    private static void AddI2cAddressFailure(string name, int address, List<string> failures)
    {
        if (address is < 0 or > 127)
            failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidI2cAddress(name, address));
    }

    private static void AddDuplicatePinFailures(GpioPinSetOptions pinSet, List<string> failures)
    {
        HashSet<int> pins = [];
        HashSet<int> linearMotorIds = [];

        foreach (LinearMotorPinOptions motor in pinSet.LinearMotors)
        {
            if (motor.LinearMotorId <= 0)
                failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidLinearMotorId(pinSet.SolarPanelId, motor.LinearMotorId));

            if (!linearMotorIds.Add(motor.LinearMotorId))
                failures.Add(SoCInterfaceConfigurationTextCatalog.DuplicateLinearMotor(pinSet.SolarPanelId, motor.LinearMotorId));

            AddHardwareTypeFailure(nameof(LinearMotorPinOptions), motor.Type, failures);
            AddPin(pinSet, motor.MoveUpPin, pins, failures);
            AddPin(pinSet, motor.MoveDownPin, pins, failures);
        }
    }

    private static void AddPin(GpioPinSetOptions pinSet, int pin, HashSet<int> pins, List<string> failures)
    {
        if (pin < 0)
        {
            failures.Add(SoCInterfaceConfigurationTextCatalog.InvalidGpioPin(pinSet.SolarPanelId, pin));
            return;
        }

        if (!pins.Add(pin))
            failures.Add(SoCInterfaceConfigurationTextCatalog.DuplicatePinInSet(pinSet.SolarPanelId, pin));
    }
}
