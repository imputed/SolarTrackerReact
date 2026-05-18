using System.Net.Http.Json;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Infrastructure.Errors;
using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.SoCInterface.Infrastructure.HardwareTypes;

public sealed class HttpHardwareTypeCatalogClient(HttpClient httpClient) : IHardwareTypeCatalogClient
{
    public async ValueTask<IReadOnlyList<SoCHardwareTypeDto>> ListAsync(CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient
            .GetAsync(SoCApiRouteCatalog.SoCHardwareTypesPath, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        List<SoCHardwareTypeDto>? hardwareTypes = await response.Content
            .ReadFromJsonAsync<List<SoCHardwareTypeDto>>(cancellationToken)
            .ConfigureAwait(false);

        return hardwareTypes ?? throw new InvalidOperationException(InfrastructureTextCatalog.HardwareTypeCatalogResponseEmpty);
    }
}
