using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Results;

namespace SolarTracker.Application.Interfaces.Services;

public interface ISoCDeviceService
{
    Task<Result<SoCDeviceIssuanceDto>> AddAsync(CreateSoCDeviceDto dto, CancellationToken cancellationToken);

    ValueTask DeleteAsync(int id, CancellationToken cancellationToken);

    ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken);
}
