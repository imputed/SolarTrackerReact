using SolarTracker.Application.Dtos.HardwareType;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.Application.Interfaces.QueryHandlers;

public interface IHardwareTypeQueryHandler
{
    ValueTask<IReadOnlyList<HardwareTypeDto>> ListAsync(CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<SoCHardwareTypeDto>> ListForSoCAsync(CancellationToken cancellationToken);
}
