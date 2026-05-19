using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Console;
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
        services.AddSingleton<IValidateOptions<SoCInterfaceClientOptions>, SoCInterfaceClientOptionsValidator>();

        services.AddSingleton<IConsoleIO, SystemConsoleIO>();
        services.AddSingleton<StartupConsoleMenu>();
        services.AddSingleton<ManualSteeringConsoleMenu>();
        services.AddSingleton<ISoCHubConnectionFactory, SoCHubConnectionFactory>();
        services.AddSingleton<SoCHubMethodBindings>();
        services.AddHostedService<SoCInterfaceWorker>();

        return services;
    }
}
