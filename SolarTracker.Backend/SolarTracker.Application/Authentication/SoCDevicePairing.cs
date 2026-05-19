using SolarTracker.SoCContracts.Pairing;

using SolarTracker.Application.Enums;
namespace SolarTracker.Application.Authentication;

public sealed class SoCDevicePairing
{
    public required string DeviceCode { get; init; }

    public required string UserCode { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }

    public required PairingStartRequestDto Manifest { get; init; }

    public SoCDevicePairingStatus Status { get; set; } = SoCDevicePairingStatus.Pending;

    public string? IssuedPlaintextToken { get; set; }

    public int? IssuedDeviceId { get; set; }

    public IReadOnlyList<PairingSolarModuleAssignmentDto> IssuedSolarModules { get; set; } = [];

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;
}
