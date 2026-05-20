using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SolarTracker.Api.Authentication;
using SolarTracker.Application.Enums;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Infrastructure.Hardware;

namespace SolarTracker.Api.Realtime;

internal static class RealtimeServiceCollectionExtensions
{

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
        services.AddSingleton<ISoCInstallationSiteConnectionDisconnect, SoCInstallationSiteConnectionDisconnect>();
        services.AddSignalR(options =>
        {
            options.MaximumReceiveMessageSize = 32 * 1024;
            options.StreamBufferCapacity = 5;
            options.HandshakeTimeout = TimeSpan.FromSeconds(15);
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
            options.EnableDetailedErrors = false;
        });
        return services;
    }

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
                services.AddSingleton<IPanelInstrumentationReader, SignalRPanelInstrumentationReader>();
                break;
            case SoCInterfaceMode.Fake:
            default:
                services.AddSingleton<ISteeringCommandReceiver, FakeLinearMotorActuator>();
                services.AddSingleton<ITiltMeasuringUnitPositionReader, FakeTiltMeasuringUnitPositionReader>();
                services.AddSingleton<IPanelMovementExecutor, FakePanelMovementExecutor>();
                services.AddSingleton<IPanelInstrumentationReader, FakePanelInstrumentationReader>();
                break;
        }

        return services;
    }

    internal static AuthenticationBuilder AddSoCInterfaceAuthentication(this IServiceCollection services) =>
        services
            .AddAuthentication(SoCDeviceAuthenticationDefaults.AuthenticationScheme)
            .AddSoCDevice();
}
