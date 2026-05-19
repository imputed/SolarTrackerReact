using System.Text;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Console;

namespace SolarTracker.SoCInterface.Tests.Presentation.Console;

internal sealed class ScriptedConsoleIO(IEnumerable<string> inputs) : IConsoleIO
{
    private readonly Queue<string> inputs = new(inputs);
    private readonly StringBuilder output = new();

    internal string Output => output.ToString();

    public void Write(string value) => output.Append(value);

    public void WriteLine(string value) => output.AppendLine(value);

    public string? ReadLine() => inputs.Count == 0 ? null : inputs.Dequeue();
}
