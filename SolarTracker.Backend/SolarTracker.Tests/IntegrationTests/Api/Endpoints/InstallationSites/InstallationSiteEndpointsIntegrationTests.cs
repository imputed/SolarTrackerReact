using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Analysis.Common;
using SolarTracker.Application.Analysis.InstallationSite;
using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.InstallationSites;

[Collection(ApiIntegrationCollection.Name)]
public sealed class InstallationSiteEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task GetByIdAsync_ShouldReturnInstallationSite_WhenSiteExists()
    {

        await fixture.ResetDatabaseAsync();
        int siteId = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb row = new() { Name = "Main site", Latitude = 51.0m, Longitude = 7.4m };
            await dbContext.InstallationSites.AddAsync(row);
            await dbContext.SaveChangesAsync();
            return row.Id;
        });

        HttpResponseMessage response = await fixture.Client.GetAsync($"/api/v1/installation-sites/{siteId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        InstallationSiteDto? payload = await response.Content.ReadFromJsonAsync<InstallationSiteDto>();

        Assert.NotNull(payload);
        Assert.Equal(siteId, payload.Id);
        Assert.Equal("Main site", payload.Name);
        Assert.Equal(51.0m, payload.Latitude);
        Assert.Equal(7.4m, payload.Longitude);
        Assert.Empty(payload.SolarPanels);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistInstallationSiteAndReturnCreated_WhenRequestIsValid()
    {

        await fixture.ResetDatabaseAsync();
        CreateInstallationSiteDto request = new("Created site", 49.5m, 8.1m);

        HttpResponseMessage response = await fixture.Client.PostAsJsonAsync("/api/v1/installation-sites", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        InstallationSiteDto? payload = await response.Content.ReadFromJsonAsync<InstallationSiteDto>();

        Assert.NotNull(payload);
        Assert.True(payload.Id > 0);
        Assert.Equal("Created site", payload.Name);
        Assert.Equal(49.5m, payload.Latitude);
        Assert.Equal(8.1m, payload.Longitude);
        Assert.Equal($"/api/v1/installation-sites/{payload.Id}", response.Headers.Location?.OriginalString);

        InstallationSiteDb persisted = await fixture.ExecuteDbContextAsync(async dbContext =>
            await dbContext.InstallationSites.SingleAsync(site => site.Id == payload.Id));

        Assert.Equal("Created site", persisted.Name);
        Assert.Equal(49.5m, persisted.Latitude);
        Assert.Equal(8.1m, persisted.Longitude);
    }

    [Fact]
    public async Task CreateAsync_ShouldRoundTripCoordinatesAtSixDecimalPlaces()
    {

        await fixture.ResetDatabaseAsync();
        const decimal latitude = 48.532521m;
        const decimal longitude = 11.497739m;
        CreateInstallationSiteDto request = new("High-precision site", latitude, longitude);

        HttpResponseMessage response = await fixture.Client.PostAsJsonAsync("/api/v1/installation-sites", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        InstallationSiteDto? payload = await response.Content.ReadFromJsonAsync<InstallationSiteDto>();
        Assert.NotNull(payload);
        Assert.Equal(latitude, payload.Latitude);
        Assert.Equal(longitude, payload.Longitude);

        InstallationSiteDb persisted = await fixture.ExecuteDbContextAsync(async dbContext =>
            await dbContext.InstallationSites.SingleAsync(site => site.Id == payload.Id));
        Assert.Equal(latitude, persisted.Latitude);
        Assert.Equal(longitude, persisted.Longitude);

        HttpResponseMessage reread = await fixture.Client.GetAsync($"/api/v1/installation-sites/{payload.Id}");
        Assert.Equal(HttpStatusCode.OK, reread.StatusCode);
        InstallationSiteDto? rereadPayload = await reread.Content.ReadFromJsonAsync<InstallationSiteDto>();
        Assert.NotNull(rereadPayload);
        Assert.Equal(latitude, rereadPayload.Latitude);
        Assert.Equal(longitude, rereadPayload.Longitude);
    }

    [Fact]
    public async Task PutAsync_ShouldUpdateInstallationSite_WhenRequestIsValid()
    {

        await fixture.ResetDatabaseAsync();
        int siteId = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb row = new() { Name = "Before update", Latitude = 45.0m, Longitude = 10.0m };
            await dbContext.InstallationSites.AddAsync(row);
            await dbContext.SaveChangesAsync();
            return row.Id;
        });
        UpdateInstallationSiteDto request = new(siteId, "After update", 46.5m, 11.5m);

        HttpResponseMessage response = await fixture.Client.PutAsJsonAsync($"/api/v1/installation-sites/{siteId}", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        InstallationSiteDb updated = await fixture.ExecuteDbContextAsync(async dbContext =>
            await dbContext.InstallationSites.SingleAsync(site => site.Id == siteId));

        Assert.Equal("After update", updated.Name);
        Assert.Equal(46.5m, updated.Latitude);
        Assert.Equal(11.5m, updated.Longitude);
    }

    [Theory]
    [InlineData("dach")]
    [InlineData("DACH")]
    [InlineData("Dach")]
    [InlineData("DaCh")]
    public async Task AnalyzeAsync_ShouldReturnMatch_WhenSearchingNameCaseInsensitively(string searchTerm)
    {

        await fixture.ResetDatabaseAsync();
        await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            await dbContext.InstallationSites.AddRangeAsync(
                new InstallationSiteDb { Name = "Dach Südseite", Latitude = 51.0m, Longitude = 7.4m },
                new InstallationSiteDb { Name = "Wand Westseite", Latitude = 52.0m, Longitude = 8.4m });
            await dbContext.SaveChangesAsync();
        });

        InstallationSiteAnalyzeRequest request = new(
            Filter: new InstallationSiteLeafPredicate(
                InstallationSiteAnalyzeField.Name,
                ScalarComparisonOperator.Contains,
                IntValue: null,
                TextValue: searchTerm),
            SortBy: InstallationSiteAnalyzeField.Id);

        HttpResponseMessage response =
            await fixture.Client.PostAsJsonAsync("/api/v1/installation-sites/analyze", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        InstallationSiteDto[]? payload = await response.Content.ReadFromJsonAsync<InstallationSiteDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload);
        Assert.Equal("Dach Südseite", payload[0].Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveInstallationSite_WhenSiteExists()
    {

        await fixture.ResetDatabaseAsync();
        int siteId = await fixture.ExecuteDbContextAsync(async dbContext =>
        {
            InstallationSiteDb row = new() { Name = "Delete me", Latitude = 47.0m, Longitude = 12.0m };
            await dbContext.InstallationSites.AddAsync(row);
            await dbContext.SaveChangesAsync();
            return row.Id;
        });

        HttpResponseMessage response = await fixture.Client.DeleteAsync($"/api/v1/installation-sites/{siteId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        bool stillExists = await fixture.ExecuteDbContextAsync(async dbContext =>
            await dbContext.InstallationSites.AnyAsync(site => site.Id == siteId));

        Assert.False(stillExists);
    }
}
