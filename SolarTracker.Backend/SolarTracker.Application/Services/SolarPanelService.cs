using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Services;

public sealed class SolarPanelService(
    ISolarPanelRepository repository,
    ISolarPanelQueryHandler queryHandler,
    IPanelMovementExecutor executor,
    ISolarOptimalPositionCalculator calculator,
    TimeProvider timeProvider,
    ILogger<SolarPanelService> logger) : ISolarPanelService
{
    public async ValueTask<int> AddAsync(CreateSolarPanelDto dto, CancellationToken cancellationToken)
    {
        SolarPanel entity = dto.ToDomain();
        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.CreatedSolarPanel(logger, entity.Id, entity.InstallationSiteId);
        return entity.Id;
    }

    public async ValueTask UpdateAsync(UpdateSolarPanelDto dto, CancellationToken cancellationToken)
    {
        SolarPanel entity = dto.ToDomain();
        await repository.UpdateAsync(entity, cancellationToken);
        ApplicationLog.UpdatedSolarPanel(logger, entity.Id);
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedSolarPanel(logger, id);
    }

    public async ValueTask<Result> OptimizeAsync(int id, CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetByIdAsync(id, cancellationToken);
        if (panel is null)
            return Result.NotFound(SolarTrackerErrorCatalog.SolarPanel.NotFound(id));

        SolarPanelOptimizationResult result = await panel.OptimizeAsync(
            calculator,
            timeProvider.GetUtcNow(),
            executor,
            cancellationToken);

        if (result.IsSuccess)
        {
            ApplicationLog.SolarPanelMoveToOptimumCompleted(logger, id);
            return Result.Success();
        }

        if (result.IsDisabled)
        {
            ApplicationLog.SolarPanelMoveToOptimumSkippedDisabled(logger, id);
            return Result.Failure(SolarTrackerErrorCatalog.SolarPanel.Disabled(id));
        }

        ResultError error = SolarTrackerErrorCatalog.SolarPanel.OptimizationFailure(id, result);
        ApplicationLog.SolarPanelMoveToOptimumFailed(logger, id, error.Code, error.Message);
        return Result.Failure(error);
    }
}
