namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class PassThroughLoggerProvider(ILoggerFactory loggerFactory) : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName) => loggerFactory.CreateLogger(categoryName);

    public void Dispose()
    {
    }
}
