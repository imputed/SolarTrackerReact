using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Infrastructure.Authentication;
using SolarTracker.SoCInterface.Infrastructure.Hardware;
using SolarTracker.SoCInterface.Infrastructure.Hardware.Actuator;
using SolarTracker.SoCInterface.Infrastructure.Hardware.CurrentSensor;
using SolarTracker.SoCInterface.Infrastructure.Hardware.TiltSensor;
using SolarTracker.SoCInterface.Infrastructure.HardwareTypes;
using SolarTracker.SoCInterface.Infrastructure.Pairing;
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
            services.AddSingleton<ICurrentSensor, GpioCurrentSensor>();
        }
        else
        {
            services.AddSingleton<ILinearMotorActuator, FakeLinearMotorActuator>();
            services.AddSingleton<ITiltSensor, FakeTiltSensor>();
            services.AddSingleton<ICurrentSensor, FakeCurrentSensor>();
        }

        services.AddSingleton<IDeviceTokenStore>(sp =>
        {
            SoCInterfaceClientOptions opts = sp.GetRequiredService<IOptions<SoCInterfaceClientOptions>>().Value;
            ILogger<FileDeviceTokenStore> log = sp.GetRequiredService<ILogger<FileDeviceTokenStore>>();
            return new FileDeviceTokenStore(opts.DeviceTokenStorePath, log);
        });

        services.AddHttpClient<ISoCPairingClient, HttpSoCPairingClient>((sp, client) =>
        {
            SoCInterfaceClientOptions opts = sp.GetRequiredService<IOptions<SoCInterfaceClientOptions>>().Value;
            client.BaseAddress = new Uri(opts.BackendUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddHttpClient<IHardwareTypeCatalogClient, HttpHardwareTypeCatalogClient>((sp, client) =>
        {
            SoCInterfaceClientOptions opts = sp.GetRequiredService<IOptions<SoCInterfaceClientOptions>>().Value;
            client.BaseAddress = new Uri(opts.BackendUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }

    private static void TryAddTimeProvider(this IServiceCollection services)
    {
        if (!services.Any(d => d.ServiceType == typeof(TimeProvider)))
            services.AddSingleton(TimeProvider.System);
    }
}
