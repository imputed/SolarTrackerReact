using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface IHardwarePairingRepository
{
    ValueTask<int?> FindExistingInstallationSiteIdAsync(
        PairingStartRequestDto manifest,
        CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<PairingSolarModuleAssignmentDto>> ApplyAsync(
        int installationSiteId,
        PairingStartRequestDto manifest,
        CancellationToken cancellationToken);

    ValueTask ClearConfiguredHardwareAsync(
        int installationSiteId,
        CancellationToken cancellationToken);
}
