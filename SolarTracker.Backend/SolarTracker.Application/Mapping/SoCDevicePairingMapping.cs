using SolarTracker.Application.Authentication;
using SolarTracker.Application.Dtos.SoCDevicePairing;

namespace SolarTracker.Application.Mapping;

public static class SoCDevicePairingMapping
{
    public static PairingPendingDto ToPendingDto(this SoCDevicePairing pairing)
    {
        ArgumentNullException.ThrowIfNull(pairing);
        return new PairingPendingDto(
            pairing.UserCode,
            SoCPairingUserCode.Format(pairing.UserCode),
            pairing.CreatedAt,
            pairing.ExpiresAt);
    }
}
