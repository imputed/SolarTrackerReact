using SolarTracker.SoCInterface.Enums;

namespace SolarTracker.SoCInterface.Presentation.Console;

internal sealed class StartupConsoleMenu(IConsoleIO console)
{
    internal StartupMenuSelection ReadSelection()
    {
        while (true)
        {
            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.WriteLine(ConsoleMenuTextCatalog.StartupTitle);
            console.WriteLine(ConsoleMenuTextCatalog.PairingOption());
            console.WriteLine(ConsoleMenuTextCatalog.ManualSteeringOption());
            console.WriteLine(ConsoleMenuTextCatalog.MenuSeparator);
            console.Write(ConsoleMenuTextCatalog.SelectionPrompt);

            string? input = console.ReadLine();
            if (input == ConsoleMenuTextCatalog.PairingSelection)
                return StartupMenuSelection.Pairing;

            if (input == ConsoleMenuTextCatalog.ManualSteeringSelection)
                return StartupMenuSelection.ManualSteering;

            console.WriteLine(ConsoleMenuTextCatalog.InvalidSelection);
        }
    }
}
