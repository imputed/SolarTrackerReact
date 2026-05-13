using Microsoft.Extensions.DependencyInjection;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Application.UseCases;

namespace SolarTracker.SoCInterface.Presentation.Composition;

internal static class ApplicationServiceCollectionExtensions
{
    internal static IServiceCollection AddSoCInterfaceApplication(this IServiceCollection services)
    {
        services.AddSingleton<ApplySteeringUseCase>();
        services.AddSingleton<StopSteeringUseCase>();
        services.AddSingleton<ReadTiltUseCase>();
        services.AddSingleton<ReadPanelInstrumentationUseCase>();
        services.AddSingleton<MovePanelToTargetUseCase>();
        services.AddSingleton<DeviceTokenHolder>();
        services.AddSingleton<PairingFlow>();
        return services;
    }
}
