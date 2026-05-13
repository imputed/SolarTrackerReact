using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Presentation.Composition;

internal static class PresentationServiceCollectionExtensions
{
    internal static IServiceCollection AddSoCInterfacePresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<SoCInterfaceClientOptions>()
            .Bind(configuration.GetSection(SoCInterfaceClientOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<SoCHubConnectionFactory>();
        services.AddSingleton<SoCHubMethodBindings>();
        services.AddHostedService<SoCInterfaceWorker>();

        return services;
    }
}
