using Microsoft.Extensions.Time.Testing;
using Microsoft.Extensions.Logging.Abstractions;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Console;

namespace SolarTracker.SoCInterface.Tests.Presentation.Console;

public sealed class ManualSteeringConsoleMenuUnitTests
{
    [Fact]
    public async Task RunAsync_AppliesTimedMoveAndPrintsFeedback_ForSelectedModule()
    {
        FakeTimeProvider timeProvider = new();
        ScriptedConsoleIO console = new(["1", "4", "2.5", "1", "6"]);
        CapturingLinearMotorActuator actuator = new();
        ApplySteeringUseCase applySteering = new(
            actuator,
            new TestGpioPinSetProvider(),
            NullLogger<ApplySteeringUseCase>.Instance);
        StopSteeringUseCase stopSteering = new(
            actuator,
            new TestGpioPinSetProvider(),
            NullLogger<StopSteeringUseCase>.Instance);
        ManualSteeringConsoleMenu sut = new(
            console,
            new TestGpioPinSetProvider(),
            applySteering,
            stopSteering,
            timeProvider);

        Task run = sut.RunAsync(CancellationToken.None);
        await DriveUntilCompletedAsync(run, timeProvider);

        Assert.Equal(
            [SteeringDirection.Up],
            actuator.Directions);
        Assert.Equal(2, actuator.StopCount);
        Assert.Contains("Module MoveUp executed for 2.5 seconds", console.Output);
        Assert.Contains(ConsoleMenuTextCatalog.MenuSeparator, console.Output);
    }

    private static async Task DriveUntilCompletedAsync(Task task, FakeTimeProvider timeProvider)
    {
        for (int i = 0; i < 50; i++)
        {
            if (task.IsCompleted)
                break;

            await Task.Yield();
            timeProvider.Advance(TimeSpan.FromSeconds(10));
        }

        await task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class TestGpioPinSetProvider : IGpioPinSetProvider
    {
        private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");
        private static readonly LinearMotorPinPair Pins = new(17, 27);

        public ConfiguredGpioPinSet GetRequired(Guid solarModuleGuid) =>
            new(
                solarModuleGuid,
                new I2cSensorEndpoint("MPU6050", 0, 104),
                new I2cSensorEndpoint("INA219", 1, 64),
                [Pins],
                [new LinearMotor(1, Pins)]);

        public IReadOnlyList<ConfiguredGpioPinSet> ListPinSets() =>
            [GetRequired(SolarModuleGuid)];
    }

    private sealed class CapturingLinearMotorActuator : ILinearMotorActuator
    {
        public List<SteeringDirection> Directions { get; } = [];

        public int StopCount { get; private set; }

        public ValueTask DriveAsync(
            LinearMotorPinPair pins,
            SteeringDirection direction,
            CancellationToken cancellationToken)
        {
            Directions.Add(direction);
            return ValueTask.CompletedTask;
        }

        public ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
        {
            StopCount++;
            return ValueTask.CompletedTask;
        }
    }
}
