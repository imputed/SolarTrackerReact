using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SolarTracker.IoC.Configuration;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Infrastructure.Authentication;
using SolarTracker.Infrastructure.Calculators;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.QueryHandlers.HardwareType;
using SolarTracker.Infrastructure.QueryHandlers.CurrentMeasuringUnit;
using SolarTracker.Infrastructure.QueryHandlers.InstallationSite;
using SolarTracker.Infrastructure.QueryHandlers.LinearMotor;
using SolarTracker.Infrastructure.QueryHandlers.InstrumentationSampleQueries;
using SolarTracker.Infrastructure.QueryHandlers.SoCDevice;
using SolarTracker.Infrastructure.QueryHandlers.SolarPanel;
using SolarTracker.Infrastructure.QueryHandlers.TiltMeasuringUnit;
using SolarTracker.Infrastructure.Repositories.Concrete;
using SolarTracker.Infrastructure.Services;

namespace SolarTracker.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddSolarInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("SolarTracker");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(IoCTextCatalog.MissingSolarTrackerConnectionString());

        services.AddDbContext<SolarTrackerDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IInstallationSiteRepository, InstallationSiteRepository>();
        services.AddScoped<ISolarPanelRepository, SolarPanelRepository>();
        services.AddScoped<IHardwarePairingRepository, HardwarePairingRepository>();
        services.AddScoped<ILinearMotorRepository, LinearMotorRepository>();
        services.AddScoped<ITiltMeasuringUnitRepository, TiltMeasuringUnitRepository>();
        services.AddScoped<ICurrentMeasuringUnitRepository, CurrentMeasuringUnitRepository>();
        services.AddScoped<IInstallationSiteGpioPinReader, InstallationSiteGpioPinReader>();
        services.AddScoped<ISolarOptimizationScheduleConfigurationRepository, SolarOptimizationScheduleConfigurationRepository>();
        services.AddScoped<ISolarTrackingConfigurationRepository, SolarTrackingConfigurationRepository>();
        services.AddScoped<IHardwareTypeQueryHandler, HardwareTypeQueryHandler>();
        services.AddScoped<IInstallationSiteQueryHandler, InstallationSiteQueryHandler>();
        services.AddScoped<ISolarPanelQueryHandler, SolarPanelQueryHandler>();
        services.AddScoped<ILinearMotorQueryHandler, LinearMotorQueryHandler>();
        services.AddScoped<ITiltMeasuringUnitQueryHandler, TiltMeasuringUnitQueryHandler>();
        services.AddScoped<ICurrentMeasuringUnitQueryHandler, CurrentMeasuringUnitQueryHandler>();
        services.AddScoped<ISoCDeviceRepository, SoCDeviceRepository>();
        services.AddScoped<IPanelInstrumentationSampleRepository, PanelInstrumentationSampleRepository>();
        services.AddScoped<IPanelInstrumentationCaptureScheduleConfigurationRepository, PanelInstrumentationCaptureScheduleConfigurationRepository>();
        services.AddScoped<IPanelInstrumentationSampleQueryHandler, PanelInstrumentationSampleQueryHandler>();
        services.AddHostedService<PanelInstrumentationCaptureBackgroundService>();
        services.AddScoped<ISoCDeviceQueryHandler, SoCDeviceQueryHandler>();
        services.AddSingleton<ISoCDevicePairingStore, InMemorySoCDevicePairingStore>();
        services.AddSingleton<ISolarOptimalPositionCalculator, SolarOptimalPositionCalculator>();
        services.AddSingleton(TimeProvider.System);
        services.AddHostedService<SolarPanelOptimizationBackgroundService>();

        return services;
    }
}
