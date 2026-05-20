using SolarTracker.Application.Authentication;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Application.Mapping;

public static class SoCDevicePairingMapping
{
    public static PairingPendingDto ToPendingDto(this SoCDevicePairing pairing, PairingMatchedSoCDeviceDto? matchedDevice)
    {
        ArgumentNullException.ThrowIfNull(pairing);
        return new PairingPendingDto(
            pairing.UserCode,
            SoCPairingUserCode.Format(pairing.UserCode),
            pairing.CreatedAt,
            pairing.ExpiresAt,
            pairing.Manifest.HardwareConfigurationGuid,
            pairing.Manifest.SolarModules.Count,
            matchedDevice);
    }
}
