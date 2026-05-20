using Microsoft.Extensions.Logging;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;

namespace SolarTracker.Application.Services;

public sealed class SoCDeviceService(
    ISoCDeviceRepository repository,
    ILogger<SoCDeviceService> logger) : ISoCDeviceService
{
    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedSoCDevice(logger, id);
    }

    public ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken) =>
        repository.TouchLastSeenAsync(id, timestamp, cancellationToken);
}
