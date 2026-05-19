using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.SoCInterface.Application.HardwareTypes;

public sealed class HardwareTypeCatalogValidator(
    IHardwareTypeCatalogClient client,
    IOptions<SoCInterfaceClientOptions> options) : IHardwareTypeCatalogValidator
{
    public async ValueTask ValidateAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<SoCHardwareTypeDto> supportedHardwareTypes = await client
            .ListAsync(cancellationToken)
            .ConfigureAwait(false);

        HashSet<string> supportedKeys = supportedHardwareTypes
            .Select(hardwareType => hardwareType.Key)
            .ToHashSet(StringComparer.Ordinal);

        List<string> missingKeys = GetConfiguredHardwareTypeKeys(options.Value)
            .Where(key => !supportedKeys.Contains(key))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        if (missingKeys.Count > 0)
            throw new HardwareTypeCatalogValidationException(missingKeys);
    }

    private static IEnumerable<string> GetConfiguredHardwareTypeKeys(SoCInterfaceClientOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.I2c.Multiplexer.Type))
            yield return options.I2c.Multiplexer.Type.Trim();

        foreach (GpioPinSetOptions pinSet in options.PinSets)
        {
            if (!string.IsNullOrWhiteSpace(pinSet.TiltSensor.Type))
                yield return pinSet.TiltSensor.Type.Trim();

            if (!string.IsNullOrWhiteSpace(pinSet.CurrentSensor.Type))
                yield return pinSet.CurrentSensor.Type.Trim();

            foreach (LinearMotorPinOptions linearMotor in pinSet.LinearMotors)
            {
                if (!string.IsNullOrWhiteSpace(linearMotor.Type))
                    yield return linearMotor.Type.Trim();
            }
        }
    }
}
