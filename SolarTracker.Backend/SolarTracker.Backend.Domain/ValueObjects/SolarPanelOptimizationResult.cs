using SolarTracker.Domain.Enums;

namespace SolarTracker.Domain.ValueObjects;

public readonly record struct SolarPanelOptimizationResult
{
    public SolarPanelOptimizationResultStatus Status { get; init; }

    public SolarPanelMovementValidationResult? ValidationResult { get; init; }

    public SolarPanelMoveResult? MoveResult { get; init; }

    public bool IsSuccess => Status == SolarPanelOptimizationResultStatus.Success;

    public bool IsDisabled => Status == SolarPanelOptimizationResultStatus.Disabled;

    public static SolarPanelOptimizationResult Success() =>
        new() { Status = SolarPanelOptimizationResultStatus.Success };

    public static SolarPanelOptimizationResult Disabled() =>
        new() { Status = SolarPanelOptimizationResultStatus.Disabled };

    public static SolarPanelOptimizationResult ValidationFailed(
        SolarPanelMovementValidationResult validationResult) =>
        new()
        {
            Status = SolarPanelOptimizationResultStatus.ValidationFailed,
            ValidationResult = validationResult,
        };

    public static SolarPanelOptimizationResult MovementFailed(SolarPanelMoveResult moveResult) =>
        new()
        {
            Status = SolarPanelOptimizationResultStatus.MovementFailed,
            MoveResult = moveResult,
        };
}
