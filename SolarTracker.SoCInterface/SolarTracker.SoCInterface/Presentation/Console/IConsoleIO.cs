namespace SolarTracker.SoCInterface.Presentation.Console;

internal interface IConsoleIO
{
    void Write(string value);

    void WriteLine(string value);

    string? ReadLine();
}
