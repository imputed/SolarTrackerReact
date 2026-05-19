using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SolarTracker.Application.Enums;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Tests.IntegrationTests.Common;

public sealed class SignalRSqliteApiIntegrationTestFixture : IAsyncLifetime
{
    private readonly TemporarySqliteDatabase database = new();

    public SteeringHubInvocationCapture SteeringHubCapture { get; } = new();

    public SolarTrackerWebApplicationFactory Factory { get; private set; } = null!;

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await ResetDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
        await database.DisposeAsync();
    }

    public async Task ResetDatabaseAsync()
    {
        if (Client is not null)
            Client.Dispose();

        if (Factory is not null)
            await Factory.DisposeAsync();

        database.DeleteDatabaseFile();
        Factory = new SolarTrackerWebApplicationFactory(
            database.ConnectionString,
            SoCInterfaceMode.SignalR,
            SteeringHubCapture.Install);

        using IServiceScope scope = Factory.Services.CreateScope();
        SolarTrackerDbContext dbContext = scope.ServiceProvider.GetRequiredService<SolarTrackerDbContext>();
        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    public async Task ExecuteDbContextAsync(Func<SolarTrackerDbContext, Task> action)
    {
        using IServiceScope scope = Factory.Services.CreateScope();
        SolarTrackerDbContext dbContext = scope.ServiceProvider.GetRequiredService<SolarTrackerDbContext>();
        await action(dbContext);
    }

    public async Task<T> ExecuteDbContextAsync<T>(Func<SolarTrackerDbContext, Task<T>> action)
    {
        using IServiceScope scope = Factory.Services.CreateScope();
        SolarTrackerDbContext dbContext = scope.ServiceProvider.GetRequiredService<SolarTrackerDbContext>();
        return await action(dbContext);
    }

    public async Task RegisterPairedSoCDeviceAsConnectedAsync(int installationSiteId)
    {
        SoCDeviceDb device = await ExecuteDbContextAsync(async dbContext =>
            await dbContext.SoCDevices.SingleAsync(d => d.InstallationSiteId == installationSiteId));

        using IServiceScope scope = Factory.Services.CreateScope();
        ISoCConnectionRegistry registry = scope.ServiceProvider.GetRequiredService<ISoCConnectionRegistry>();
        SteeringHubCapture.RegisterConnectedDevice(registry, device.Id, installationSiteId);
    }
}
