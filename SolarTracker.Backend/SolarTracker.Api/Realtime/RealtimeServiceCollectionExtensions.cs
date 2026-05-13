using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SolarTracker.Api.Authentication;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Infrastructure.Hardware;

namespace SolarTracker.Api.Realtime;

internal static class RealtimeServiceCollectionExtensions
{
    /// <summary>
    /// Registers the SignalR hub, connection registry and the SoC interface
    /// options. Hardware ports themselves are registered by
    /// <see cref="AddSoCInterfacePorts"/> based on the configured
    /// <see cref="SoCInterfaceMode"/>.
    /// </summary>
    internal static IServiceCollection AddSoCInterfaceRealtime(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<SoCInterfaceOptions>()
            .Bind(configuration.GetSection(SoCInterfaceOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ISoCConnectionRegistry, SoCConnectionRegistry>();
        services.AddSignalR();
        return services;
    }

    /// <summary>
    /// Registers the hardware-facing ports the backend talks to: the
    /// fine-grained <see cref="ISteeringCommandReceiver"/> and
    /// <see cref="ITiltMeasuringUnitPositionReader"/> (kept for direct manual
    /// control), plus the high-level <see cref="IPanelMovementExecutor"/> that
    /// runs the closed-loop on the SoC. <see cref="SoCInterfaceMode.Fake"/>
    /// wires the in-process simulators; <see cref="SoCInterfaceMode.SignalR"/>
    /// wires the SignalR adapters that dispatch through the SoC interface hub.
    /// </summary>
    internal static IServiceCollection AddSoCInterfacePorts(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        SoCInterfaceOptions options = configuration
            .GetSection(SoCInterfaceOptions.SectionName)
            .Get<SoCInterfaceOptions>() ?? new SoCInterfaceOptions();

        switch (options.Mode)
        {
            case SoCInterfaceMode.SignalR:
                services.AddSingleton<ISteeringCommandReceiver, SignalRSteeringCommandReceiver>();
                services.AddSingleton<ITiltMeasuringUnitPositionReader, SignalRTiltMeasuringUnitPositionReader>();
                services.AddSingleton<IPanelMovementExecutor, SignalRPanelMovementExecutor>();
                break;
            case SoCInterfaceMode.Fake:
            default:
                services.AddSingleton<ISteeringCommandReceiver, FakeLinearMotorActuator>();
                services.AddSingleton<ITiltMeasuringUnitPositionReader, FakeTiltMeasuringUnitPositionReader>();
                services.AddSingleton<IPanelMovementExecutor, FakePanelMovementExecutor>();
                break;
        }

        return services;
    }

    internal static AuthenticationBuilder AddSoCInterfaceAuthentication(this IServiceCollection services) =>
        services
            .AddAuthentication(SoCDeviceAuthenticationDefaults.AuthenticationScheme)
            .AddSoCDevice();
}
