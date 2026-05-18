using System.Globalization;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

internal static class SoCInterfaceConfigurationTextCatalog
{
    private const string PinSetsRequiredMessage = "At least one SoCInterface pin set must be configured.";
    private const string HardwareConfigurationGuidRequiredMessage = "SoCInterface hardware configuration GUID must be configured.";
    private const string InvalidI2cBusIdTemplate = "SoCInterface I2C bus id must be greater than or equal to zero; configured value was {0}.";
    private const string InvalidI2cAddressTemplate = "SoCInterface {0} I2C address must be between 0 and 127; configured value was {1}.";
    private const string InvalidMultiplexerChannelTemplate = "SoCInterface {0} multiplexer channel must be between 0 and 7; configured value was {1}.";
    private const string MissingHardwareTypeTemplate = "SoCInterface {0} hardware type must be configured.";
    private const string MissingSensorTemplate = "SoCInterface pin set for SolarModuleGuid {0} must configure {1}.";
    private const string InvalidSolarModuleGuidTemplate = "SoCInterface pin set SolarModuleGuid must be configured.";
    private const string InvalidLinearMotorIdTemplate = "SoCInterface pin set for SolarModuleGuid {0} contains invalid LinearMotorId {1}.";
    private const string DuplicateLinearMotorTemplate = "SoCInterface pin set for SolarModuleGuid {0} contains duplicate LinearMotorId {1}.";
    private const string InvalidGpioPinTemplate = "SoCInterface pin set for SolarModuleGuid {0} contains invalid GPIO pin {1}.";
    private const string DuplicateSolarModulePinSetTemplate = "SoCInterface pin sets contain duplicate SolarModuleGuid {0}.";
    private const string PinSetLinearMotorRequiredTemplate = "SoCInterface pin set for SolarModuleGuid {0} must contain at least one linear motor.";
    private const string DuplicatePinInSetTemplate = "SoCInterface pin set for SolarModuleGuid {0} contains duplicate GPIO pin {1}.";
    private const string PinSetNotFoundTemplate = "No SoCInterface pin set is configured for SolarModuleGuid {0}.";
    private const string LinearMotorPinSetNotFoundTemplate = "No linear motor pin set is configured for SolarModuleGuid {0} and LinearMotorId {1}.";

    internal static string PinSetsRequired() =>
        PinSetsRequiredMessage;

    internal static string HardwareConfigurationGuidRequired() =>
        HardwareConfigurationGuidRequiredMessage;

    internal static string InvalidI2cBusId(int busId) =>
        string.Format(CultureInfo.InvariantCulture, InvalidI2cBusIdTemplate, busId);

    internal static string InvalidI2cAddress(string name, int address) =>
        string.Format(CultureInfo.InvariantCulture, InvalidI2cAddressTemplate, name, address);

    internal static string InvalidMultiplexerChannel(string name, int channel) =>
        string.Format(CultureInfo.InvariantCulture, InvalidMultiplexerChannelTemplate, name, channel);

    internal static string MissingHardwareType(string name) =>
        string.Format(CultureInfo.InvariantCulture, MissingHardwareTypeTemplate, name);

    internal static string MissingSensor(Guid solarModuleGuid, string sensorName) =>
        string.Format(CultureInfo.InvariantCulture, MissingSensorTemplate, solarModuleGuid, sensorName);

    internal static string InvalidSolarModuleGuid(Guid solarModuleGuid) =>
        string.Format(CultureInfo.InvariantCulture, InvalidSolarModuleGuidTemplate, solarModuleGuid);

    internal static string InvalidLinearMotorId(Guid solarModuleGuid, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, InvalidLinearMotorIdTemplate, solarModuleGuid, linearMotorId);

    internal static string DuplicateLinearMotor(Guid solarModuleGuid, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, DuplicateLinearMotorTemplate, solarModuleGuid, linearMotorId);

    internal static string InvalidGpioPin(Guid solarModuleGuid, int gpioPin) =>
        string.Format(CultureInfo.InvariantCulture, InvalidGpioPinTemplate, solarModuleGuid, gpioPin);

    internal static string DuplicateSolarModulePinSet(Guid solarModuleGuid) =>
        string.Format(CultureInfo.InvariantCulture, DuplicateSolarModulePinSetTemplate, solarModuleGuid);

    internal static string PinSetLinearMotorRequired(Guid solarModuleGuid) =>
        string.Format(CultureInfo.InvariantCulture, PinSetLinearMotorRequiredTemplate, solarModuleGuid);

    internal static string DuplicatePinInSet(Guid solarModuleGuid, int gpioPin) =>
        string.Format(CultureInfo.InvariantCulture, DuplicatePinInSetTemplate, solarModuleGuid, gpioPin);

    internal static string PinSetNotFound(Guid solarModuleGuid) =>
        string.Format(CultureInfo.InvariantCulture, PinSetNotFoundTemplate, solarModuleGuid);

    internal static string LinearMotorPinSetNotFound(Guid solarModuleGuid, int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, LinearMotorPinSetNotFoundTemplate, solarModuleGuid, linearMotorId);
}
