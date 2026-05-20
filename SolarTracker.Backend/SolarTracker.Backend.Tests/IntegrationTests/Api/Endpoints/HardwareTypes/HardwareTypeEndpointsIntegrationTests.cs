using System.Net;
using System.Net.Http.Json;
using SolarTracker.Application.Dtos.HardwareType;
using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.HardwareTypes;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.HardwareTypes;

[Collection(ApiIntegrationCollection.Name)]
public sealed class HardwareTypeEndpointsIntegrationTests(SqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task ListAsync_ShouldReturnFrontendHardwareTypes()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.GetAsync("/api/v1/hardware-types");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        IReadOnlyList<HardwareTypeDto>? hardwareTypes =
            await response.Content.ReadFromJsonAsync<IReadOnlyList<HardwareTypeDto>>();
        Assert.NotNull(hardwareTypes);
        Assert.Contains(hardwareTypes, type => type.Id == 1 && type.DisplayName == "MPU-6050" && type.Category == "TiltSensor");
        Assert.Contains(hardwareTypes, type => type.Id == 2 && type.DisplayName == "INA219" && type.Category == "CurrentSensor");
        Assert.Contains(hardwareTypes, type => type.Id == 3 && type.DisplayName == "TCA9548A" && type.Category == "I2cMultiplexer");
        Assert.Contains(hardwareTypes, type => type.Id == 4 && type.DisplayName == "L298N" && type.Category == "MotorDriver");
    }

    [Fact]
    public async Task ListForSoCAsync_ShouldReturnKeyedHardwareTypes()
    {
        await fixture.ResetDatabaseAsync();

        HttpResponseMessage response = await fixture.Client.GetAsync(SoCApiRouteCatalog.SoCHardwareTypesPath);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        IReadOnlyList<SoCHardwareTypeDto>? hardwareTypes =
            await response.Content.ReadFromJsonAsync<IReadOnlyList<SoCHardwareTypeDto>>();
        Assert.NotNull(hardwareTypes);
        Assert.Contains(hardwareTypes, type => type.Key == "MPU6050" && type.Category == "TiltSensor");
        Assert.Contains(hardwareTypes, type => type.Key == "INA219" && type.Category == "CurrentSensor");
        Assert.Contains(hardwareTypes, type => type.Key == "TCA9548A" && type.Category == "I2cMultiplexer");
        Assert.Contains(hardwareTypes, type => type.Key == "L298N" && type.Category == "MotorDriver");
    }
}
