using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.IntegrationTests.Common;

internal static class IntegrationTestPairingManifest
{
    internal static readonly Guid HardwareConfigurationGuid =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    internal static readonly Guid SolarModuleGuid =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    internal static PairingStartRequestDto Build() =>
        new(
            HardwareConfigurationGuid,
            [
                new PairingSolarModuleManifestDto(
                    SolarModuleGuid,
                    new PairingSensorManifestDto("MPU6050"),
                    new PairingSensorManifestDto("INA219"),
                    [new PairingLinearMotorManifestDto("L298N", 1)]),
            ]);
}
