using System.Net;
using System.Net.Http.Json;
using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.LinearMotors;

[Collection(ApiIntegrationCollection.Name)]
public sealed class LinearMotorEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task CreateAsync_ShouldReturn405_WhenCreationIsAttemptedThroughPublicApi()
    {
        await fixture.ResetDatabaseAsync();
        CreateLinearMotorDto request = new(1, "Motor", MoveUpGpioPin: 17, MoveDownGpioPin: 18);

        HttpResponseMessage response = await fixture.Client.PostAsJsonAsync("/api/v1/linear-motors", request);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturn405_WhenDeletionIsAttemptedThroughPublicApi()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.DeleteAsync("/api/v1/linear-motors/1");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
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
