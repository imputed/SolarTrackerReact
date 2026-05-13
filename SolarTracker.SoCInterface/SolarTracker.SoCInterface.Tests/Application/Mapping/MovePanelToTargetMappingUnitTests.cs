using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Application.Mapping;

public sealed class MovePanelToTargetMappingUnitTests
{
    private static MovePanelToTargetRequest BuildRequest() => new(
        TargetDegrees: 45d,
        ThresholdDegrees: 0.5d,
        StepDurationMs: 250,
        MaxAdjustmentSteps: 8,
        TiltSensorGpioPin: 17,
        Motors:
        [
            new MotorPinAssignment(30, 11, 12),
            new MotorPinAssignment(31, 13, 14),
        ]);

    [Fact]
    public void TiltPinFrom_WrapsRequestPin()
    {
        GpioPin pin = MovePanelToTargetMapping.TiltPinFrom(BuildRequest());

        Assert.Equal(17, pin.Number);
    }

    [Fact]
    public void MotorsFrom_PreservesIdAndPinAssignments()
    {
        IReadOnlyList<LinearMotor> motors = MovePanelToTargetMapping.MotorsFrom(BuildRequest());

        Assert.Equal(2, motors.Count);
        Assert.Equal(30, motors[0].Id);
        Assert.Equal(new LinearMotorPinPair(11, 12), motors[0].Pins);
        Assert.Equal(31, motors[1].Id);
        Assert.Equal(new LinearMotorPinPair(13, 14), motors[1].Pins);
    }

    [Fact]
    public void BudgetFrom_CopiesAllBudgetFields()
    {
        ClosedLoopMoveBudget budget = MovePanelToTargetMapping.BudgetFrom(BuildRequest());

        Assert.Equal(0.5d, budget.ThresholdDegrees);
        Assert.Equal(250, budget.StepDuration.Milliseconds);
        Assert.Equal(8, budget.MaxSteps);
    }

    [Fact]
    public void ToWire_Success_PreservesFinalMeasurement()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        ClosedLoopMoveResult result = ClosedLoopMoveResult.Success(new TiltMeasurement(45d, sampledAt));

        MovePanelToTargetResponse response = MovePanelToTargetMapping.ToWire(result);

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

        MovePanelToTargetResponse response = MovePanelToTargetMapping.ToWire(result);

        Assert.Equal(PanelMoveOutcome.MovementRecoveryFailed, response.Outcome);
        Assert.Equal(31, response.FailedMotorId);
        Assert.Equal("motor 31 blocked", response.FailureMessage);
        Assert.Equal("revert blocked", response.RecoveryFailureMessage);
        Assert.Equal(12.3d, response.FinalDegrees);
        Assert.Equal(sampledAt, response.FinalTimestampUtc);
    }
}
