namespace SolarTracker.Application.Interfaces.Services;

public interface ISoCDeviceService
{
    ValueTask DeleteAsync(int id, CancellationToken cancellationToken);

    ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken);
}
