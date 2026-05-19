using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Console;

namespace SolarTracker.SoCInterface.Tests.Presentation.Console;

public sealed class StartupConsoleMenuUnitTests
{
    [Fact]
    public void ReadSelection_ReturnsPairing_WhenUserSelectsPairing()
    {
        ScriptedConsoleIO console = new(["1"]);
        StartupConsoleMenu sut = new(console);

        StartupMenuSelection selection = sut.ReadSelection();

        Assert.Equal(StartupMenuSelection.Pairing, selection);
        Assert.Contains(ConsoleMenuTextCatalog.MenuSeparator, console.Output);
    }

    [Fact]
    public void ReadSelection_ReturnsManualSteering_AfterInvalidInputThenManualSteering()
    {
        ScriptedConsoleIO console = new(["invalid", "2"]);
        StartupConsoleMenu sut = new(console);

        StartupMenuSelection selection = sut.ReadSelection();

        Assert.Equal(StartupMenuSelection.ManualSteering, selection);
        Assert.Contains(ConsoleMenuTextCatalog.InvalidSelection, console.Output);
    }
}
