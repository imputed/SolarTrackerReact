using SolarTracker.Application.Dtos.HardwareType;
using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.Api.Endpoints.HardwareTypes;

internal static class HardwareTypeEndpoints
{
    internal static IEndpointRouteBuilder MapHardwareTypeEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/hardware-types")
            .WithTags("HardwareTypes");

        group.MapGet("/", HardwareTypeHandlers.ListAsync)
            .WithName("ListHardwareTypes")
            .Produces<IReadOnlyList<HardwareTypeDto>>(StatusCodes.Status200OK);

        RouteGroupBuilder socGroup = app.MapGroup(SoCApiRouteCatalog.SoCHardwareTypesPath)
            .WithTags("SoCHardwareTypes");

        socGroup.MapGet("/", HardwareTypeHandlers.ListForSoCAsync)
            .WithName("ListSoCHardwareTypes")
            .Produces<IReadOnlyList<SoCHardwareTypeDto>>(StatusCodes.Status200OK);

        return app;
    }
}
