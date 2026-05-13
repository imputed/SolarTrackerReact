using SolarTracker.Domain.Services;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Services;

public sealed class GpioPinUniquenessCheckerUnitTests
{
    [Fact]
    public void FindConflicts_ShouldReturnEmpty_WhenNoExistingAssignments()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing: [],
            proposedOwnerKind: GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId: null,
            proposedPins: [(17, "MoveUpGpioPin"), (18, "MoveDownGpioPin")]);

        Assert.Empty(result);
    }

    [Fact]
    public void FindConflicts_ShouldReturnEmpty_WhenNoProposedPins()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing: [new GpioPinAssignment(17, GpioPinOwnerKind.LinearMotor, 1)],
            proposedOwnerKind: GpioPinOwnerKind.TiltMeasuringUnit,
            excludedOwnerEntityId: null,
            proposedPins: []);

        Assert.Empty(result);
    }

    [Fact]
    public void FindConflicts_ShouldReturnSingleConflict_WhenOnePinOverlapsWithDifferentOwner()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing: [new GpioPinAssignment(17, GpioPinOwnerKind.TiltMeasuringUnit, 7)],
            proposedOwnerKind: GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId: null,
            proposedPins: [(17, "MoveUpGpioPin"), (18, "MoveDownGpioPin")]);

        GpioPinConflict conflict = Assert.Single(result);
        Assert.Equal(17, conflict.Pin);
        Assert.Equal("MoveUpGpioPin", conflict.PropertyName);
        Assert.Equal(GpioPinOwnerKind.TiltMeasuringUnit, conflict.ExistingOwnerKind);
        Assert.Equal(7, conflict.ExistingOwnerEntityId);
    }

    [Fact]
    public void FindConflicts_ShouldReportBothPins_WhenBothProposedPinsCollide()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing:
            [
                new GpioPinAssignment(17, GpioPinOwnerKind.TiltMeasuringUnit, 7),
                new GpioPinAssignment(18, GpioPinOwnerKind.CurrentMeasuringUnit, 5),
            ],
            proposedOwnerKind: GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId: null,
            proposedPins: [(17, "MoveUpGpioPin"), (18, "MoveDownGpioPin")]);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.Pin == 17 && c.PropertyName == "MoveUpGpioPin");
        Assert.Contains(result, c => c.Pin == 18 && c.PropertyName == "MoveDownGpioPin");
    }

    [Fact]
    public void FindConflicts_ShouldExcludeOwnPreviousAssignments_WhenUpdatingSameEntity()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing:
            [
                new GpioPinAssignment(17, GpioPinOwnerKind.LinearMotor, 23),
                new GpioPinAssignment(18, GpioPinOwnerKind.LinearMotor, 23),
            ],
            proposedOwnerKind: GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId: 23,
            proposedPins: [(17, "MoveUpGpioPin"), (18, "MoveDownGpioPin")]);

        Assert.Empty(result);
    }

    [Fact]
    public void FindConflicts_ShouldDetectConflict_AcrossDifferentLinearMotorsInSameSite()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing:
            [
                new GpioPinAssignment(17, GpioPinOwnerKind.LinearMotor, 1),
                new GpioPinAssignment(18, GpioPinOwnerKind.LinearMotor, 1),
            ],
            proposedOwnerKind: GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId: 2,
            proposedPins: [(17, "MoveUpGpioPin"), (19, "MoveDownGpioPin")]);

        GpioPinConflict conflict = Assert.Single(result);
        Assert.Equal(17, conflict.Pin);
        Assert.Equal(GpioPinOwnerKind.LinearMotor, conflict.ExistingOwnerKind);
        Assert.Equal(1, conflict.ExistingOwnerEntityId);
    }

    [Fact]
    public void FindConflicts_ShouldDetectConflict_BetweenTiltAndCurrentSensor()
    {
        IReadOnlyList<GpioPinConflict> result = GpioPinUniquenessChecker.FindConflicts(
            existing: [new GpioPinAssignment(12, GpioPinOwnerKind.TiltMeasuringUnit, 3)],
            proposedOwnerKind: GpioPinOwnerKind.CurrentMeasuringUnit,
            excludedOwnerEntityId: null,
            proposedPins: [(12, "GpioPin")]);

        GpioPinConflict conflict = Assert.Single(result);
        Assert.Equal(12, conflict.Pin);
        Assert.Equal("GpioPin", conflict.PropertyName);
        Assert.Equal(GpioPinOwnerKind.TiltMeasuringUnit, conflict.ExistingOwnerKind);
        Assert.Equal(3, conflict.ExistingOwnerEntityId);
    }
}
