using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Repositories.Concrete;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.IntegrationTests.Infrastructure.Repositories;

public sealed class HardwarePairingRepositoryIntegrationTests
{
    private static readonly Guid HardwareConfigurationGuid = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task ApplyAsync_ShouldPersistManifestLinearMotorInventory()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<SolarTrackerDbContext> options = new DbContextOptionsBuilder<SolarTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        await using SolarTrackerDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.InstallationSites.Add(new InstallationSiteDb
        {
            Id = 7,
            Name = "Roof",
            Latitude = 0m,
            Longitude = 0m,
        });
        await dbContext.SaveChangesAsync();

        HardwarePairingRepository sut = new(dbContext);
        PairingStartRequestDto manifest = new(
            HardwareConfigurationGuid,
            [
                new PairingSolarModuleManifestDto(
                    SolarModuleGuid,
                    new PairingSensorManifestDto("MPU6050"),
                    new PairingSensorManifestDto("INA219"),
                    [new PairingLinearMotorManifestDto("L298N", 1)]),
            ]);

        await sut.ApplyAsync(7, manifest, CancellationToken.None);

        LinearMotorDb persisted = await dbContext.LinearMotors.SingleAsync();
        Assert.Equal("L298N", persisted.Name);
        Assert.Equal(1, persisted.Ordinal);
    }

    [Fact]
    public async Task ApplyAsync_ShouldPreserveMotorRow_WhenConfigurationAlreadyMatches()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<SolarTrackerDbContext> options = new DbContextOptionsBuilder<SolarTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        await using SolarTrackerDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.InstallationSites.Add(new InstallationSiteDb
        {
            Id = 7,
            Name = "Roof",
            Latitude = 0m,
            Longitude = 0m,
            SolarPanels =
            [
                new SolarPanelDb
                {
                    InstallationSiteId = 7,
                    SerialNumber = "module",
                    SolarModuleGuid = SolarModuleGuid,
                    HardwareConfigurationGuid = HardwareConfigurationGuid,
                    LinearMotors =
                    [
                        new LinearMotorDb
                        {
                            Name = "L298N",
                            Ordinal = 1,
                        },
                    ],
                },
            ],
        });
        await dbContext.SaveChangesAsync();
        int databaseLinearMotorId = await dbContext.LinearMotors.Select(motor => motor.Id).SingleAsync();

        HardwarePairingRepository sut = new(dbContext);

        await sut.ApplyAsync(7, BuildManifest(), CancellationToken.None);

        LinearMotorDb persisted = await dbContext.LinearMotors.SingleAsync();
        Assert.Equal(databaseLinearMotorId, persisted.Id);
    }

    [Fact]
    public async Task FindExistingInstallationSiteIdAsync_ShouldReturnSite_WhenManifestMatchesExactlyOneSite()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<SolarTrackerDbContext> options = new DbContextOptionsBuilder<SolarTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        await using SolarTrackerDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.InstallationSites.Add(new InstallationSiteDb
        {
            Id = 7,
            Name = "Roof",
            Latitude = 0m,
            Longitude = 0m,
            SolarPanels =
            [
                new SolarPanelDb
                {
                    InstallationSiteId = 7,
                    SerialNumber = "module",
                    SolarModuleGuid = SolarModuleGuid,
                    HardwareConfigurationGuid = HardwareConfigurationGuid,
                },
            ],
        });
        await dbContext.SaveChangesAsync();

        HardwarePairingRepository sut = new(dbContext);

        int? result = await sut.FindExistingInstallationSiteIdAsync(BuildManifest(), CancellationToken.None);

        Assert.Equal(7, result);
    }

    [Fact]
    public async Task FindExistingInstallationSiteIdAsync_ShouldReturnNull_WhenHardwareConfigurationIsAmbiguous()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<SolarTrackerDbContext> options = new DbContextOptionsBuilder<SolarTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        await using SolarTrackerDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.InstallationSites.AddRange(
            new InstallationSiteDb
            {
                Id = 7,
                Name = "Roof",
                Latitude = 0m,
                Longitude = 0m,
                SolarPanels =
                [
                    new SolarPanelDb
                    {
                        InstallationSiteId = 7,
                        SerialNumber = "module-a",
                        SolarModuleGuid = SolarModuleGuid,
                        HardwareConfigurationGuid = HardwareConfigurationGuid,
                    },
                ],
            },
            new InstallationSiteDb
            {
                Id = 8,
                Name = "Field",
                Latitude = 1m,
                Longitude = 1m,
                SolarPanels =
                [
                    new SolarPanelDb
                    {
                        InstallationSiteId = 8,
                        SerialNumber = "module-b",
                        SolarModuleGuid = SolarModuleGuid,
                        HardwareConfigurationGuid = HardwareConfigurationGuid,
                    },
                ],
            });
        await dbContext.SaveChangesAsync();

        HardwarePairingRepository sut = new(dbContext);

        int? result = await sut.FindExistingInstallationSiteIdAsync(BuildManifest(), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task ClearConfiguredHardwareAsync_ShouldDeleteAllSolarPanelsForInstallationSite()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<SolarTrackerDbContext> options = new DbContextOptionsBuilder<SolarTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        await using SolarTrackerDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.InstallationSites.Add(new InstallationSiteDb
        {
            Id = 7,
            Name = "Roof",
            Latitude = 0m,
            Longitude = 0m,
            SolarPanels =
            [
                new SolarPanelDb
                {
                    InstallationSiteId = 7,
                    SerialNumber = "module",
                    SolarModuleGuid = SolarModuleGuid,
                    HardwareConfigurationGuid = HardwareConfigurationGuid,
                    LinearMotors =
                    [
                        new LinearMotorDb
                        {
                            Name = "L298N",
                            Ordinal = 1,
                        },
                    ],
                    TiltMeasuringUnit = new TiltMeasuringUnitDb { Name = "MPU6050" },
                    CurrentMeasuringUnit = new CurrentMeasuringUnitDb { Name = "INA219" },
                },
            ],
        });
        await dbContext.SaveChangesAsync();

        HardwarePairingRepository sut = new(dbContext);

        await sut.ClearConfiguredHardwareAsync(7, CancellationToken.None);

        Assert.False(await dbContext.SolarPanels.AnyAsync());
        Assert.False(await dbContext.LinearMotors.AnyAsync());
        Assert.False(await dbContext.TiltMeasuringUnits.AnyAsync());
        Assert.False(await dbContext.CurrentMeasuringUnits.AnyAsync());
    }

    private static PairingStartRequestDto BuildManifest() =>
        new(
            HardwareConfigurationGuid,
            [
                new PairingSolarModuleManifestDto(
                    SolarModuleGuid,
                    new PairingSensorManifestDto("MPU6050"),
                    new PairingSensorManifestDto("INA219"),
                    [new PairingLinearMotorManifestDto("L298N", 1)]),
            ]);
}
