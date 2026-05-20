using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SolarTracker.Application.Enums;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Services;

namespace SolarTracker.Tests.IntegrationTests.Common;

public sealed class SolarTrackerWebApplicationFactory(
    string connectionString,
    SoCInterfaceMode socInterfaceMode = SoCInterfaceMode.Fake,
    Action<IServiceCollection>? configureTestServices = null) : WebApplicationFactory<Program>
{
    private static readonly string IntegrationTestLogDirectory =
        Path.Combine(Path.GetTempPath(), "solartracker-integration-tests");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
        builder.UseSetting("ConnectionStrings:SolarTracker", connectionString);
        builder.UseSetting("SoCInterface:Mode", socInterfaceMode.ToString());

        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(
            [
                new KeyValuePair<string, string?>("ConnectionStrings:SolarTracker", connectionString),
                new KeyValuePair<string, string?>("SoCInterface:Mode", socInterfaceMode.ToString()),
                new KeyValuePair<string, string?>("Logging:FileRetention:Directory", IntegrationTestLogDirectory),
            ]);
        });

        builder.ConfigureServices(services =>
        {
            RemoveHostedService<SolarPanelOptimizationBackgroundService>(services);
            RemoveHostedService<PanelInstrumentationCaptureBackgroundService>(services);
        });

        if (configureTestServices is not null)
            builder.ConfigureTestServices(configureTestServices);
    }

    private static void RemoveHostedService<TImplementation>(IServiceCollection services)
        where TImplementation : class, IHostedService
    {
        ServiceDescriptor? descriptor = services.SingleOrDefault(d =>
            d.ServiceType == typeof(IHostedService) &&
            d.ImplementationType == typeof(TImplementation));

        if (descriptor is not null)
            services.Remove(descriptor);
    }

    public async ValueTask InitializeDatabaseAsync()
    {
        using IServiceScope scope = Services.CreateScope();
        SolarTrackerDbContext dbContext = scope.ServiceProvider.GetRequiredService<SolarTrackerDbContext>();
        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();
    }
}
