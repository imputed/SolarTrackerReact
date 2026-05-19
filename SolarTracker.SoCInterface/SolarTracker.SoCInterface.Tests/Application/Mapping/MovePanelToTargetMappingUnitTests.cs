using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Tests.Application.Mapping;

public sealed class MovePanelToTargetMappingUnitTests
{
    private static MovePanelToTargetRequest BuildRequest() => new(
        SolarPanelId: 10,
        SolarModuleGuid: Guid.Parse("22222222-2222-2222-2222-222222222222"),
        TargetDegrees: 45d,
        ThresholdDegrees: 0.5d,
        StepDurationMs: 250,
        MaxAdjustmentSteps: 8);

    [Fact]
    public void BudgetFrom_CopiesAllBudgetFields()
    {
        ClosedLoopMoveBudget budget = BuildRequest().ToBudget();

        Assert.Equal(0.5d, budget.ThresholdDegrees);
        Assert.Equal(250, budget.StepDuration.Milliseconds);
        Assert.Equal(8, budget.MaxSteps);
    }

    [Fact]
    public void ToWire_Success_PreservesFinalMeasurement()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        ClosedLoopMoveResult result = ClosedLoopMoveResult.Success(new TiltMeasurement(45d, sampledAt));

        MovePanelToTargetResponse response = result.ToWire();

        Assert.Equal(PanelMoveOutcome.Success, response.Outcome);
        Assert.Equal(45d, response.FinalDegrees);
        Assert.Equal(sampledAt, response.FinalTimestampUtc);
        Assert.Null(response.FailedMotorId);
        Assert.Null(response.FailureMessage);
        Assert.Null(response.RecoveryFailureMessage);
    }

    [Fact]
    public void ToWire_RecoveryFailed_PreservesFailureAndRecoveryDetails()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        ClosedLoopMoveResult result = ClosedLoopMoveResult.MovementRecoveryFailed(
            failedMotorId: 31,
            failureMessage: "motor 31 blocked",
            recoveryFailureMessage: "revert blocked",
            lastMeasurement: new TiltMeasurement(12.3d, sampledAt));

        MovePanelToTargetResponse response = result.ToWire();

        Assert.Equal(PanelMoveOutcome.MovementRecoveryFailed, response.Outcome);
        Assert.Equal(31, response.FailedMotorId);
        Assert.Equal("motor 31 blocked", response.FailureMessage);
        Assert.Equal("revert blocked", response.RecoveryFailureMessage);
        Assert.Equal(12.3d, response.FinalDegrees);
        Assert.Equal(sampledAt, response.FinalTimestampUtc);
    }
}
