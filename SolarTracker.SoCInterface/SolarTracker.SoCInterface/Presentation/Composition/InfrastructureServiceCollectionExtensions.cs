using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Infrastructure.Hardware;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Presentation.Composition;

internal static class InfrastructureServiceCollectionExtensions
{
    internal static IServiceCollection AddSoCInterfaceInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.TryAddTimeProvider();
        services.AddSingleton<IStepClock, SystemStepClock>();

        SoCInterfaceMode mode = configuration
            .GetSection(SoCInterfaceClientOptions.SectionName)
            .GetValue<SoCInterfaceMode?>(nameof(SoCInterfaceClientOptions.Mode))
            ?? SoCInterfaceMode.Fake;

        if (mode == SoCInterfaceMode.Real)
        {
            services.AddSingleton<ILinearMotorActuator, GpioLinearMotorActuator>();
            services.AddSingleton<ITiltSensor, GpioTiltSensor>();
        }
        else
        {
            services.AddSingleton<ILinearMotorActuator, FakeLinearMotorActuator>();
            services.AddSingleton<ITiltSensor, FakeTiltSensor>();
        }

        return services;
    }

    private static void TryAddTimeProvider(this IServiceCollection services)
    {
        if (!services.Any(d => d.ServiceType == typeof(TimeProvider)))
            services.AddSingleton(TimeProvider.System);
    }
}
