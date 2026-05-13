using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.LinearMotors;

[Collection(ApiIntegrationCollection.Name)]
public sealed class LinearMotorEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task CreateAsync_ShouldReturn400WithFieldKeyedError_WhenMoveUpPinIsTakenOnAnotherPanelOfSameSite()
    {

        await fixture.ResetDatabaseAsync();
        int panelBId = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb site = new() { Name = "Site 1", Latitude = 51.0m, Longitude = 7.4m };
            await dbContext.InstallationSites.AddAsync(site);
            await dbContext.SaveChangesAsync();

            SolarPanelDb panelA = new() { InstallationSiteId = site.Id, SerialNumber = "A" };
            SolarPanelDb panelB = new() { InstallationSiteId = site.Id, SerialNumber = "B" };
            await dbContext.SolarPanels.AddRangeAsync(panelA, panelB);
            await dbContext.SaveChangesAsync();

            TiltMeasuringUnitDb tilt = new() { SolarPanelId = panelA.Id, Name = "Tilt A", GpioPin = 17 };
            await dbContext.TiltMeasuringUnits.AddAsync(tilt);
            await dbContext.SaveChangesAsync();

            return panelB.Id;
        });

        CreateLinearMotorDto request = new(panelBId, "Motor on B", MoveUpGpioPin: 17, MoveDownGpioPin: 18);

        HttpResponseMessage response = await fixture.Client.PostAsJsonAsync("/api/v1/linear-motors", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.True(problem.Errors.ContainsKey(nameof(CreateLinearMotorDto.MoveUpGpioPin)));
        Assert.Contains(
            problem.Errors[nameof(CreateLinearMotorDto.MoveUpGpioPin)],
            static msg => msg.Contains("17", StringComparison.Ordinal));
    }

    [Fact]
    public async Task CreateAsync_ShouldReturn201_WhenSamePinIsUsedOnDifferentSite()
    {

        await fixture.ResetDatabaseAsync();
        int site2PanelId = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb site1 = new() { Name = "Site 1", Latitude = 51.0m, Longitude = 7.4m };
            InstallationSiteDb site2 = new() { Name = "Site 2", Latitude = 52.0m, Longitude = 8.4m };
            await dbContext.InstallationSites.AddRangeAsync(site1, site2);
            await dbContext.SaveChangesAsync();

            SolarPanelDb panel1 = new() { InstallationSiteId = site1.Id, SerialNumber = "S1P1" };
            SolarPanelDb panel2 = new() { InstallationSiteId = site2.Id, SerialNumber = "S2P1" };
            await dbContext.SolarPanels.AddRangeAsync(panel1, panel2);
            await dbContext.SaveChangesAsync();

            LinearMotorDb motor1 = new()
            {
                SolarPanelId = panel1.Id,
                Name = "Motor on S1",
                MoveUpGpioPin = 17,
                MoveDownGpioPin = 18,
            };
            await dbContext.LinearMotors.AddAsync(motor1);
            await dbContext.SaveChangesAsync();

            return panel2.Id;
        });

        CreateLinearMotorDto request = new(site2PanelId, "Motor on S2", MoveUpGpioPin: 17, MoveDownGpioPin: 18);

        HttpResponseMessage response = await fixture.Client.PostAsJsonAsync("/api/v1/linear-motors", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PutAsync_ShouldAllowSamePinsForOwnMotor_WhenOnlyNameChanges()
    {

        await fixture.ResetDatabaseAsync();
        (int motorId, int panelId) = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb site = new() { Name = "Site 1", Latitude = 51.0m, Longitude = 7.4m };
            await dbContext.InstallationSites.AddAsync(site);
            await dbContext.SaveChangesAsync();

            SolarPanelDb panel = new() { InstallationSiteId = site.Id, SerialNumber = "P1" };
            await dbContext.SolarPanels.AddAsync(panel);
            await dbContext.SaveChangesAsync();

            LinearMotorDb motor = new()
            {
                SolarPanelId = panel.Id,
                Name = "Old name",
                MoveUpGpioPin = 17,
                MoveDownGpioPin = 18,
            };
            await dbContext.LinearMotors.AddAsync(motor);
            await dbContext.SaveChangesAsync();
            return (motor.Id, panel.Id);
        });

        UpdateLinearMotorDto request = new(motorId, panelId, "New name", MoveUpGpioPin: 17, MoveDownGpioPin: 18);

        HttpResponseMessage response = await fixture.Client.PutAsJsonAsync($"/api/v1/linear-motors/{motorId}", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
