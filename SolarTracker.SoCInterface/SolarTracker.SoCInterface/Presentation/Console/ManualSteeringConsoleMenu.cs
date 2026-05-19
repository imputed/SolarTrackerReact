using System.Globalization;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Presentation.Console;

internal sealed class ManualSteeringConsoleMenu(
    IConsoleIO console,
    IGpioPinSetProvider pinSetProvider,
    ApplySteeringUseCase applySteering,
    StopSteeringUseCase stopSteering,
    TimeProvider timeProvider)
{
    private static readonly TimeSpan DefaultExecutionPeriod = TimeSpan.FromSeconds(1);

    internal async Task RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<ConfiguredGpioPinSet> pinSets = pinSetProvider.ListPinSets();
        if (pinSets.Count == 0)
        {
            console.WriteLine(ConsoleMenuTextCatalog.NoLinearMotorsConfigured);
            return;
        }

        ConfiguredGpioPinSet selectedPinSet = ReadPinSetSelection(pinSets);
        await RunCommandLoopAsync(selectedPinSet, pinSets, DefaultExecutionPeriod, cancellationToken).ConfigureAwait(false);
    }

    private async Task RunCommandLoopAsync(
        ConfiguredGpioPinSet selectedPinSet,
        IReadOnlyList<ConfiguredGpioPinSet> pinSets,
        TimeSpan executionPeriod,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.WriteLine(ConsoleMenuTextCatalog.ManualSteeringCommandsTitle);
            console.WriteLine(ConsoleMenuTextCatalog.CurrentExecutionPeriod(executionPeriod));
            console.WriteLine(ConsoleMenuTextCatalog.MoveUpOption());
            console.WriteLine(ConsoleMenuTextCatalog.MoveDownOption());
            console.WriteLine(ConsoleMenuTextCatalog.StopOption());
            console.WriteLine(ConsoleMenuTextCatalog.SetExecutionPeriodOption());
            console.WriteLine(ConsoleMenuTextCatalog.SelectAnotherMotorOption());
            console.WriteLine(ConsoleMenuTextCatalog.ExitOption());
            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.Write(ConsoleMenuTextCatalog.SelectionPrompt);

            string? input = console.ReadLine();
            if (input == ConsoleMenuTextCatalog.MoveUpSelection)
            {
                await ExecuteTimedMoveAsync(selectedPinSet, SteeringDirection.Up, executionPeriod, cancellationToken)
                    .ConfigureAwait(false);
                continue;
            }

            if (input == ConsoleMenuTextCatalog.MoveDownSelection)
            {
                await ExecuteTimedMoveAsync(selectedPinSet, SteeringDirection.Down, executionPeriod, cancellationToken)
                    .ConfigureAwait(false);
                continue;
            }

            if (input == ConsoleMenuTextCatalog.StopSelection)
            {
                await stopSteering
                    .ExecuteAsync(selectedPinSet.SolarModuleGuid, cancellationToken)
                    .ConfigureAwait(false);
                console.WriteLine(ConsoleMenuTextCatalog.StopApplied);
                continue;
            }

            if (input == ConsoleMenuTextCatalog.SetExecutionPeriodSelection)
            {
                executionPeriod = ReadExecutionPeriod();
                continue;
            }

            if (input == ConsoleMenuTextCatalog.SelectAnotherMotorSelection)
            {
                selectedPinSet = ReadPinSetSelection(pinSets);
                continue;
            }

            if (input == ConsoleMenuTextCatalog.ExitSelection)
            {
                await stopSteering
                    .ExecuteAsync(selectedPinSet.SolarModuleGuid, cancellationToken)
                    .ConfigureAwait(false);
                console.WriteLine(ConsoleMenuTextCatalog.ExitingManualSteering);
                return;
            }

            console.WriteLine(ConsoleMenuTextCatalog.InvalidSelection);
        }
    }

    private async Task ExecuteTimedMoveAsync(
        ConfiguredGpioPinSet selectedPinSet,
        SteeringDirection direction,
        TimeSpan executionPeriod,
        CancellationToken cancellationToken)
    {
        await applySteering
            .ExecuteAsync(selectedPinSet.SolarModuleGuid, direction, cancellationToken)
            .ConfigureAwait(false);
        await Task.Delay(executionPeriod, timeProvider, cancellationToken).ConfigureAwait(false);
        await stopSteering
            .ExecuteAsync(selectedPinSet.SolarModuleGuid, cancellationToken)
            .ConfigureAwait(false);
        console.WriteLine(ConsoleMenuTextCatalog.MotorMoveExecuted(direction, executionPeriod));
    }

    private TimeSpan ReadExecutionPeriod()
    {
        while (true)
        {
            console.Write(ConsoleMenuTextCatalog.ExecutionPeriodPrompt);
            string? input = console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds) && seconds > 0)
                return TimeSpan.FromSeconds(seconds);

            console.WriteLine(ConsoleMenuTextCatalog.InvalidExecutionPeriod);
        }
    }

    private ConfiguredGpioPinSet ReadPinSetSelection(IReadOnlyList<ConfiguredGpioPinSet> pinSets)
    {
        while (true)
        {
            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.WriteLine(ConsoleMenuTextCatalog.ManualSteeringTitle);
            for (int i = 0; i < pinSets.Count; i++)
            {
                ConfiguredGpioPinSet pinSet = pinSets[i];
                console.WriteLine(
                    ConsoleMenuTextCatalog.PinSetOption(i + 1, pinSet));
            }

            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.Write(ConsoleMenuTextCatalog.SelectionPrompt);
            string? input = console.ReadLine();
            if (int.TryParse(input, out int selectedIndex) && selectedIndex >= 1 && selectedIndex <= pinSets.Count)
                return pinSets[selectedIndex - 1];

            console.WriteLine(ConsoleMenuTextCatalog.InvalidSelection);
        }
    }
}
