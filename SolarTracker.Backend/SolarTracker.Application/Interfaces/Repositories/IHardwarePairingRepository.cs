using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface IHardwarePairingRepository
{
    ValueTask<IReadOnlyList<PairingSolarModuleAssignmentDto>> ApplyAsync(
        int installationSiteId,
        PairingStartRequestDto manifest,
        CancellationToken cancellationToken);
}
