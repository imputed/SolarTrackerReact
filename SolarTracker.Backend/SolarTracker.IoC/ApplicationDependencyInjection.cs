using Microsoft.Extensions.DependencyInjection;
using SolarTracker.Application.Interfaces.RateLimiting;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Services;
using SolarTracker.Application.Services.RateLimiting;

namespace SolarTracker.IoC;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddSolarApplication(this IServiceCollection services)
    {
        services.AddSingleton<ILinearMotorCommandRateLimiter, LinearMotorCommandRateLimiter>();
        services.AddSingleton<ILivePanelInstrumentationRateLimiter, LivePanelInstrumentationRateLimiter>();

        services.AddScoped<IInstallationSiteService, InstallationSiteService>();
        services.AddScoped<ISolarPanelService, SolarPanelService>();
        services.AddScoped<ISolarOptimizationScheduleConfigurationService, SolarOptimizationScheduleConfigurationService>();
        services.AddScoped<ISolarTrackingConfigurationService, SolarTrackingConfigurationService>();
        services.AddScoped<ILinearMotorService, LinearMotorService>();
        services.AddScoped<ITiltMeasuringUnitService, TiltMeasuringUnitService>();
        services.AddScoped<ICurrentMeasuringUnitService, CurrentMeasuringUnitService>();
        services.AddScoped<ISoCDeviceService, SoCDeviceService>();
        services.AddScoped<ISoCDevicePairingService, SoCDevicePairingService>();
        services.AddScoped<IPanelInstrumentationCaptureService, PanelInstrumentationCaptureService>();
        services.AddScoped<IPanelInstrumentationCaptureScheduleConfigurationService, PanelInstrumentationCaptureScheduleConfigurationService>();
        return services;
    }
}
