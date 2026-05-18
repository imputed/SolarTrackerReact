using SolarTracker.Application.Dtos.HardwareType;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.Api.Endpoints.HardwareTypes;

internal static class HardwareTypeHandlers
{
    internal static async Task<IResult> ListAsync(
        IHardwareTypeQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<HardwareTypeDto> hardwareTypes = await queryHandler
            .ListAsync(cancellationToken)
            .ConfigureAwait(false);

        return TypedResults.Ok(hardwareTypes);
    }

    internal static async Task<IResult> ListForSoCAsync(
        IHardwareTypeQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<SoCHardwareTypeDto> hardwareTypes = await queryHandler
            .ListForSoCAsync(cancellationToken)
            .ConfigureAwait(false);

        return TypedResults.Ok(hardwareTypes);
    }
}
