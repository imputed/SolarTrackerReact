namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal interface ISoCHubConnectionFactory
{
    ISoCHubConnection Create();
}
