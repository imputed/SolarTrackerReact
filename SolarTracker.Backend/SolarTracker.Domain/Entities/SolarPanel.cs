using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

using SolarTracker.Domain.Enums;
namespace SolarTracker.Domain.Entities;

public sealed class SolarPanel
{
    public int Id { get; set; }

    public InstallationSite? InstallationSite { get; set; }
    public int InstallationSiteId { get; set; }

    public string? SerialNumber { get; set; }

    public Guid SolarModuleGuid { get; set; }

    public Guid HardwareConfigurationGuid { get; set; }

    public SolarTrackingConfiguration? SolarTrackingConfiguration { get; set; }

    public TiltMeasuringUnit? TiltMeasuringUnit { get; set; }

    public CurrentMeasuringUnit? CurrentMeasuringUnit { get; set; }

    public ICollection<LinearMotor> LinearMotors { get; set; } = [];

    public async ValueTask<TiltMeasurement> GetPosition(ITiltMeasuringUnitPositionReader positionReader, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(positionReader);

        if (TiltMeasuringUnit is null)
            throw new InvalidOperationException(DomainTextCatalog.SolarPanel.PositionRequiresTiltMeasuringUnit());

        return await TiltMeasuringUnit.GetCurrentPosition(
            positionReader,
            InstallationSiteId,
            SolarModuleGuid,
            cancellationToken);
    }

    public SolarPanelMovementValidationResult ValidateSolarPanelForMovement()
    {
        if (TiltMeasuringUnit is null)
            return SolarPanelMovementValidationResult.TiltMeasuringUnitMissing;

        if (LinearMotors.Count == 0)
            return SolarPanelMovementValidationResult.LinearMotorsMissing;

        return SolarPanelMovementValidationResult.Valid;
    }

    public async ValueTask<SolarPanelOptimizationResult> OptimizeAsync(
        ISolarOptimalPositionCalculator calculator,
        DateTimeOffset timestamp,
        IPanelMovementExecutor executor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(executor);

        if (InstallationSite is null)
            throw new InvalidOperationException(DomainTextCatalog.SolarPanel.OptimizationRequiresInstallationSite(Id));

        if (SolarTrackingConfiguration is null)
            throw new InvalidOperationException(DomainTextCatalog.SolarPanel.OptimizationRequiresSolarTrackingConfiguration(Id));

        if (!SolarTrackingConfiguration.Enabled)
            return SolarPanelOptimizationResult.Disabled();

        SolarPanelMovementValidationResult validationResult = ValidateSolarPanelForMovement();
        if (validationResult != SolarPanelMovementValidationResult.Valid)
            return SolarPanelOptimizationResult.ValidationFailed(validationResult);

        double targetDegrees = InstallationSite.GetOptimalPosition(calculator, timestamp);
        SolarPanelMoveResult moveResult = await executor.MoveToTargetAsync(this, targetDegrees, cancellationToken);
        return moveResult.IsSuccess
            ? SolarPanelOptimizationResult.Success()
            : SolarPanelOptimizationResult.MovementFailed(moveResult);
    }
}
