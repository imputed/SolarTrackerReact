using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Dtos.HardwareType;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.Infrastructure.QueryHandlers.HardwareType;

public sealed class HardwareTypeQueryHandler(SolarTrackerDbContext dbContext) : IHardwareTypeQueryHandler
{
    public async ValueTask<IReadOnlyList<HardwareTypeDto>> ListAsync(CancellationToken cancellationToken)
    {
        List<HardwareTypeDto> hardwareTypes = await dbContext.HardwareTypes
            .AsNoTracking()
            .OrderBy(hardwareType => hardwareType.Category)
            .ThenBy(hardwareType => hardwareType.DisplayName)
            .Select(hardwareType => new HardwareTypeDto(
                hardwareType.Id,
                hardwareType.DisplayName,
                hardwareType.Category,
                hardwareType.Description))
            .ToListAsync(cancellationToken);

        return hardwareTypes;
    }

    public async ValueTask<IReadOnlyList<SoCHardwareTypeDto>> ListForSoCAsync(CancellationToken cancellationToken)
    {
        List<SoCHardwareTypeDto> hardwareTypes = await dbContext.HardwareTypes
            .AsNoTracking()
            .OrderBy(hardwareType => hardwareType.Category)
            .ThenBy(hardwareType => hardwareType.DisplayName)
            .Select(hardwareType => new SoCHardwareTypeDto(
                hardwareType.Key,
                hardwareType.DisplayName,
                hardwareType.Category,
                hardwareType.Description))
            .ToListAsync(cancellationToken);

        return hardwareTypes;
    }
}
