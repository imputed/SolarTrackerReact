using System.Globalization;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

internal static class SoCInterfaceConfigurationTextCatalog
{
    private const string PinSetsRequiredMessage = "At least one SoCInterface pin set must be configured.";
    private const string InvalidI2cBusIdTemplate = "SoCInterface I2C bus id must be greater than or equal to zero; configured value was {0}.";
    private const string InvalidI2cAddressTemplate = "SoCInterface {0} I2C address must be between 0 and 127; configured value was {1}.";
    private const string InvalidMultiplexerChannelTemplate = "SoCInterface {0} multiplexer channel must be between 0 and 7; configured value was {1}.";
    private const string MissingHardwareTypeTemplate = "SoCInterface {0} hardware type must be configured.";
    private const string MissingSensorTemplate = "SoCInterface pin set for SolarPanelId {0} must configure {1}.";
    private const string InvalidSolarPanelIdTemplate = "SoCInterface pin set SolarPanelId must be greater than zero; configured value was {0}.";
    private const string InvalidLinearMotorIdTemplate = "SoCInterface pin set for SolarPanelId {0} contains invalid LinearMotorId {1}.";
    private const string DuplicateLinearMotorTemplate = "SoCInterface pin set for SolarPanelId {0} contains duplicate LinearMotorId {1}.";
    private const string InvalidGpioPinTemplate = "SoCInterface pin set for SolarPanelId {0} contains invalid GPIO pin {1}.";
    private const string DuplicateSolarPanelPinSetTemplate = "SoCInterface pin sets contain duplicate SolarPanelId {0}.";
    private const string PinSetLinearMotorRequiredTemplate = "SoCInterface pin set for SolarPanelId {0} must contain at least one linear motor.";
    private const string DuplicatePinInSetTemplate = "SoCInterface pin set for SolarPanelId {0} contains duplicate GPIO pin {1}.";
    private const string PinSetNotFoundTemplate = "No SoCInterface pin set is configured for SolarPanelId {0}.";
    private const string LinearMotorPinSetNotFoundTemplate = "No linear motor pin set is configured for SolarPanelId {0} and LinearMotorId {1}.";

    internal static string PinSetsRequired() =>
        PinSetsRequiredMessage;

    internal static string InvalidI2cBusId(int busId) =>
        string.Format(CultureInfo.InvariantCulture, InvalidI2cBusIdTemplate, busId);

    internal static string InvalidI2cAddress(string name, int address) =>
        string.Format(CultureInfo.InvariantCulture, InvalidI2cAddressTemplate, name, address);

    internal static string InvalidMultiplexerChannel(string name, int channel) =>
        string.Format(CultureInfo.InvariantCulture, InvalidMultiplexerChannelTemplate, name, channel);

    internal static string MissingHardwareType(string name) =>
        string.Format(CultureInfo.InvariantCulture, MissingHardwareTypeTemplate, name);

    internal static string MissingSensor(int solarPanelId, string sensorName) =>
        string.Format(CultureInfo.InvariantCulture, MissingSensorTemplate, solarPanelId, sensorName);

    internal static string InvalidSolarPanelId(int solarPanelId) =>
        string.Format(CultureInfo.InvariantCulture, InvalidSolarPanelIdTemplate, solarPanelId);

    internal static string InvalidLinearMotorId(int solarPanelId, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, InvalidLinearMotorIdTemplate, solarPanelId, linearMotorId);

    internal static string DuplicateLinearMotor(int solarPanelId, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, DuplicateLinearMotorTemplate, solarPanelId, linearMotorId);

    internal static string InvalidGpioPin(int solarPanelId, int gpioPin) =>
        string.Format(CultureInfo.InvariantCulture, InvalidGpioPinTemplate, solarPanelId, gpioPin);

    internal static string DuplicateSolarPanelPinSet(int solarPanelId) =>
        string.Format(CultureInfo.InvariantCulture, DuplicateSolarPanelPinSetTemplate, solarPanelId);

    internal static string PinSetLinearMotorRequired(int solarPanelId) =>
        string.Format(CultureInfo.InvariantCulture, PinSetLinearMotorRequiredTemplate, solarPanelId);

    internal static string DuplicatePinInSet(int solarPanelId, int gpioPin) =>
        string.Format(CultureInfo.InvariantCulture, DuplicatePinInSetTemplate, solarPanelId, gpioPin);

    internal static string PinSetNotFound(int solarPanelId) =>
        string.Format(CultureInfo.InvariantCulture, PinSetNotFoundTemplate, solarPanelId);

    internal static string LinearMotorPinSetNotFound(int solarPanelId, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, LinearMotorPinSetNotFoundTemplate, solarPanelId, linearMotorId);
}
