using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Services;

public sealed class LinearMotorService(
    ILinearMotorRepository repository,
    ILogger<LinearMotorService> logger) : ILinearMotorService
{
    public async ValueTask<int> AddAsync(CreateLinearMotorDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        LinearMotor entity = dto.ToDomain();
        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.CreatedLinearMotor(logger, entity.Id, entity.SolarPanelId);
        return entity.Id;
    }

    public async ValueTask UpdateAsync(UpdateLinearMotorDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        LinearMotor entity = dto.ToDomain();
        await repository.UpdateAsync(entity, cancellationToken);
        ApplicationLog.UpdatedLinearMotor(logger, entity.Id);
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedLinearMotor(logger, id);
    }

}
