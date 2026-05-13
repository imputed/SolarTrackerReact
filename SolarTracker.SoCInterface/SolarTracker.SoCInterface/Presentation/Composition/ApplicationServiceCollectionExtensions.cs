using Microsoft.Extensions.DependencyInjection;
using SolarTracker.SoCInterface.Application.UseCases;

namespace SolarTracker.SoCInterface.Presentation.Composition;

internal static class ApplicationServiceCollectionExtensions
{
    internal static IServiceCollection AddSoCInterfaceApplication(this IServiceCollection services)
    {
        services.AddSingleton<ApplySteeringUseCase>();
        services.AddSingleton<StopSteeringUseCase>();
        services.AddSingleton<ReadTiltUseCase>();
        services.AddSingleton<MovePanelToTargetUseCase>();
        return services;
    }
}
