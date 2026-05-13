using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;

namespace SolarTracker.Api.Endpoints.PanelInstrumentationCaptureScheduleConfiguration;

internal static class PanelInstrumentationCaptureScheduleConfigurationEndpoints
{
    internal static IEndpointRouteBuilder MapPanelInstrumentationCaptureScheduleConfigurationEndpoints(
        this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/panel-instrumentation-capture-schedule")
            .WithTags("PanelInstrumentationCaptureScheduleConfiguration");

        group.MapGet("/", PanelInstrumentationCaptureScheduleConfigurationHandlers.GetAsync)
            .WithName("GetPanelInstrumentationCaptureScheduleConfiguration")
            .Produces<PanelInstrumentationCaptureScheduleConfigurationDto>(StatusCodes.Status200OK);

        group.MapPut("/", PanelInstrumentationCaptureScheduleConfigurationHandlers.PutAsync)
            .WithName("UpdatePanelInstrumentationCaptureScheduleConfiguration")
            .Produces<PanelInstrumentationCaptureScheduleConfigurationDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
