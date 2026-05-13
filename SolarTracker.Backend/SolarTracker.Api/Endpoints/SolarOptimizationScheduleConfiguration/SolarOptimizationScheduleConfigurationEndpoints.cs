using SolarTracker.Application.Dtos.SolarOptimizationScheduleConfiguration;

namespace SolarTracker.Api.Endpoints.SolarOptimizationScheduleConfiguration;

internal static class SolarOptimizationScheduleConfigurationEndpoints
{
    internal static IEndpointRouteBuilder MapSolarOptimizationScheduleConfigurationEndpoints(
        this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/solar-optimization-schedule")
            .WithTags("SolarOptimizationScheduleConfiguration");

        group.MapGet("/", SolarOptimizationScheduleConfigurationHandlers.GetAsync)
            .WithName("GetSolarOptimizationScheduleConfiguration")
            .Produces<SolarOptimizationScheduleConfigurationDto>(StatusCodes.Status200OK);

        group.MapPut("/", SolarOptimizationScheduleConfigurationHandlers.PutAsync)
            .WithName("UpdateSolarOptimizationScheduleConfiguration")
            .Produces<SolarOptimizationScheduleConfigurationDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
