namespace SolarTracker.Application.Realtime;

public static class SoCInterfaceHubMethods
{
    public const string HubPath = "/hubs/soc-interface";

    public static class Server
    {
    }

    public static class Client
    {

        public const string MoveUp = nameof(MoveUp);

        public const string MoveDown = nameof(MoveDown);

        public const string Stop = nameof(Stop);

        public const string ReadTilt = nameof(ReadTilt);

        public const string ReadPanelInstrumentation = nameof(ReadPanelInstrumentation);

        public const string MovePanelToTarget = nameof(MovePanelToTarget);
    }
}
