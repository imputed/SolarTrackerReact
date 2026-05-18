using System.Globalization;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Presentation.Console;

internal static class ConsoleMenuTextCatalog
{
    private const int StartupPairingOptionNumber = 1;
    private const int StartupManualSteeringOptionNumber = 2;
    private const int ManualMoveUpOptionNumber = 1;
    private const int ManualMoveDownOptionNumber = 2;
    private const int ManualStopOptionNumber = 3;
    private const int ManualSetExecutionPeriodOptionNumber = 4;
    private const int ManualSelectAnotherMotorOptionNumber = 5;
    private const int ManualExitOptionNumber = 6;

    private const string PairingOptionLabel = "Pairing";
    private const string ManualSteeringOptionLabel = "Manual Steering";
    private const string MoveUpOptionLabel = "Move Up";
    private const string MoveDownOptionLabel = "Move Down";
    private const string StopOptionLabel = "Stop";
    private const string SetExecutionPeriodOptionLabel = "Set execution period";
    private const string SelectAnotherMotorOptionLabel = "Select another linear motor";
    private const string ExitManualSteeringOptionLabel = "Exit manual steering";
    private const string SingleSecondUnit = "second";
    private const string MultipleSecondsUnit = "seconds";
    private const string MenuOptionTemplate = "({0}) {1}";
    private const string CurrentExecutionPeriodTemplate = "Current execution period: {0}";
    private const string MotorMoveExecutedTemplate = "Motor Move{0} executed for {1}";
    private const string PeriodTemplate = "{0:0.###} {1}";
    private const string LinearMotorOptionTemplate =
        "({0}) SolarModuleGuid {1}, LinearMotorId {2}, up pin {3}, down pin {4}";

    internal static readonly string PairingSelection =
        StartupPairingOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string ManualSteeringSelection =
        StartupManualSteeringOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string MoveUpSelection =
        ManualMoveUpOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string MoveDownSelection =
        ManualMoveDownOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string StopSelection =
        ManualStopOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string SetExecutionPeriodSelection =
        ManualSetExecutionPeriodOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string SelectAnotherMotorSelection =
        ManualSelectAnotherMotorOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal static readonly string ExitSelection =
        ManualExitOptionNumber.ToString(CultureInfo.InvariantCulture);

    internal const string MenuSeparator = "----------------------------------------";
    internal const string StartupTitle = "Select startup mode:";
    internal const string SelectionPrompt = "Selection: ";
    internal const string InvalidSelection = "Invalid selection.";
    internal const string ManualSteeringTitle = "Select linear motor:";
    internal const string ManualSteeringCommandsTitle = "Manual steering commands:";
    internal const string NoLinearMotorsConfigured = "No linear motors are configured.";
    internal const string ExecutionPeriodPrompt = "Execution period in seconds: ";
    internal const string InvalidExecutionPeriod = "Execution period must be greater than zero.";
    internal const string StopApplied = "Stop applied.";
    internal const string ExitingManualSteering = "Exiting manual steering.";

    internal static string PairingOption() =>
        MenuOption(StartupPairingOptionNumber, PairingOptionLabel);

    internal static string ManualSteeringOption() =>
        MenuOption(StartupManualSteeringOptionNumber, ManualSteeringOptionLabel);

    internal static string MoveUpOption() =>
        MenuOption(ManualMoveUpOptionNumber, MoveUpOptionLabel);

    internal static string MoveDownOption() =>
        MenuOption(ManualMoveDownOptionNumber, MoveDownOptionLabel);

    internal static string StopOption() =>
        MenuOption(ManualStopOptionNumber, StopOptionLabel);

    internal static string SetExecutionPeriodOption() =>
        MenuOption(ManualSetExecutionPeriodOptionNumber, SetExecutionPeriodOptionLabel);

    internal static string SelectAnotherMotorOption() =>
        MenuOption(ManualSelectAnotherMotorOptionNumber, SelectAnotherMotorOptionLabel);

    internal static string ExitOption() =>
        MenuOption(ManualExitOptionNumber, ExitManualSteeringOptionLabel);

    internal static string CurrentExecutionPeriod(TimeSpan period) =>
        string.Format(CultureInfo.InvariantCulture, CurrentExecutionPeriodTemplate, FormatPeriod(period));

    internal static string MotorMoveExecuted(SteeringDirection direction, TimeSpan period) =>
        string.Format(CultureInfo.InvariantCulture, MotorMoveExecutedTemplate, direction, FormatPeriod(period));

    internal static string LinearMotorOption(int optionNumber, ConfiguredLinearMotorPinSet motor) =>
        string.Format(
            CultureInfo.InvariantCulture,
            LinearMotorOptionTemplate,
            optionNumber,
            motor.SolarModuleGuid,
            motor.LinearMotorId,
            motor.Pins.MoveUpPin,
            motor.Pins.MoveDownPin);

    private static string MenuOption(int optionNumber, string label) =>
        string.Format(
            CultureInfo.InvariantCulture,
            MenuOptionTemplate,
            optionNumber,
            label);

    private static string FormatPeriod(TimeSpan period)
    {
        double seconds = period.TotalSeconds;
        string unit = seconds == 1 ? SingleSecondUnit : MultipleSecondsUnit;
        return string.Format(CultureInfo.InvariantCulture, PeriodTemplate, seconds, unit);
    }
}
