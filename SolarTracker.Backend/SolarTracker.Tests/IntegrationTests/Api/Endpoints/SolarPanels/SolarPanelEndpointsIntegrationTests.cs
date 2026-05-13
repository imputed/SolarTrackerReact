using System.Net;
using System.Net.Http.Json;
using SolarTracker.Application.Analysis.Common;
using SolarTracker.Application.Analysis.SolarPanel;
using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.SolarPanels;

[Collection(ApiIntegrationCollection.Name)]
public sealed class SolarPanelEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Theory]
    [InlineData("abc")]
    [InlineData("ABC")]
    [InlineData("Abc")]
    [InlineData("aBc")]
    public async Task AnalyzeAsync_ShouldReturnMatch_WhenSearchingSerialNumberCaseInsensitively(string searchTerm)
    {

        await fixture.ResetDatabaseAsync();
        await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb site = new() { Name = "Site", Latitude = 51.0m, Longitude = 7.4m };
            await dbContext.InstallationSites.AddAsync(site);
            await dbContext.SaveChangesAsync();

            await dbContext.SolarPanels.AddRangeAsync(
                new SolarPanelDb { InstallationSiteId = site.Id, SerialNumber = "ABC-001" },
                new SolarPanelDb { InstallationSiteId = site.Id, SerialNumber = "XYZ-002" });
            await dbContext.SaveChangesAsync();
        });

        SolarPanelAnalyzeRequest request = new(
            Filter: new SolarPanelLeafPredicate(
                SolarPanelAnalyzeField.SerialNumber,
                ScalarComparisonOperator.Contains,
                IntValue: null,
                TextValue: searchTerm),
            SortBy: SolarPanelAnalyzeField.Id);

        HttpResponseMessage response =
            await fixture.Client.PostAsJsonAsync("/api/v1/solar-panels/analyze", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        SolarPanelDto[]? payload = await response.Content.ReadFromJsonAsync<SolarPanelDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload);
        Assert.Equal("ABC-001", payload[0].SerialNumber);
    }
}
