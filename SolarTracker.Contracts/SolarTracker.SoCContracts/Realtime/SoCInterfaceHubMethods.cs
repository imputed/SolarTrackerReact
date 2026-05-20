namespace SolarTracker.SoCContracts.Realtime;

public static class SoCInterfaceHubMethods
{
    public static class Client
    {
        public const string MoveUp = nameof(MoveUp);

        public const string MoveDown = nameof(MoveDown);

        public const string Stop = nameof(Stop);

        public const string ReadTilt = nameof(ReadTilt);

        public const string ReadPanelInstrumentation = nameof(ReadPanelInstrumentation);

        public const string MovePanelToTarget = nameof(MovePanelToTarget);

        public const string PairingRevoked = nameof(PairingRevoked);
    }
}
