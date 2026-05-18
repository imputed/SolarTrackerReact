using System.Net;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.LinearMotors;

[Collection(ApiIntegrationCollection.Name)]
public sealed class LinearMotorEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task CreateAsync_ShouldReturn404_WhenPublicEndpointIsRemoved()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.PostAsync("/api/v1/linear-motors", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturn404_WhenPublicEndpointIsRemoved()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.DeleteAsync("/api/v1/linear-motors/1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutAsync_ShouldReturn404_WhenPublicEndpointIsRemoved()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.PutAsync("/api/v1/linear-motors/1", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
