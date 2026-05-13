using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Api.Endpoints.SoCDevices;

internal static class SoCDeviceHandlers
{
    internal static async Task<Ok<IReadOnlyList<SoCDeviceDto>>> ListAsync(
        ISoCDeviceQueryHandler queryHandler,
        ISoCConnectionRegistry connectionRegistry,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<SoCDevice> entities = await queryHandler.ListAsync(cancellationToken);
        IReadOnlyList<SoCDeviceDto> dtos = entities
            .Select(entity => entity.ToDto(connectionRegistry.GetConnectionId(entity.Id) is not null))
            .ToList();
        return TypedResults.Ok(dtos);
    }

    internal static async Task<Results<Ok<SoCDeviceDto>, NotFound>> GetByIdAsync(
        int id,
        ISoCDeviceQueryHandler queryHandler,
        ISoCConnectionRegistry connectionRegistry,
        CancellationToken cancellationToken)
    {
        SoCDevice? entity = await queryHandler.GetByIdAsync(id, cancellationToken);
        return entity is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(entity.ToDto(connectionRegistry.GetConnectionId(entity.Id) is not null));
    }

    internal static async Task<Results<NoContent, NotFound>> DeleteAsync(
        int id,
        ISoCDeviceService service,
        ISoCDeviceQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        if (await queryHandler.GetByIdAsync(id, cancellationToken) is null)
            return TypedResults.NotFound();

        await service.DeleteAsync(id, cancellationToken);
        return TypedResults.NoContent();
    }
}
