using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.SoCInterface.Application.HardwareTypes;

public interface IHardwareTypeCatalogClient
{
    ValueTask<IReadOnlyList<SoCHardwareTypeDto>> ListAsync(CancellationToken cancellationToken);
}
