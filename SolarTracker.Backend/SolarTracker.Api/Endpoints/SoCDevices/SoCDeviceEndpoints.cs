using SolarTracker.Application.Dtos.SoCDevice;

namespace SolarTracker.Api.Endpoints.SoCDevices;

internal static class SoCDeviceEndpoints
{
    internal static IEndpointRouteBuilder MapSoCDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/soc-devices")
            .WithTags("SoCDevices");

        group.MapGet("/", SoCDeviceHandlers.ListAsync)
            .WithName("ListSoCDevices")
            .Produces<IReadOnlyList<SoCDeviceDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", SoCDeviceHandlers.GetByIdAsync)
            .WithName("GetSoCDeviceById")
            .Produces<SoCDeviceDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", SoCDeviceHandlers.CreateAsync)
            .WithName("CreateSoCDevice")
            .Produces<SoCDeviceIssuanceDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:int}", SoCDeviceHandlers.DeleteAsync)
            .WithName("DeleteSoCDevice")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
