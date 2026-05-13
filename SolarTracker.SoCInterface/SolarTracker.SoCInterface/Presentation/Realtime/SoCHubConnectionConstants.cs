namespace SolarTracker.SoCInterface.Presentation.Realtime
{
    internal static class SoCHubConnectionConstants
    {
        public  static TimeSpan[] ReconnectDelays => Periods.Value;
        private readonly static Lazy<TimeSpan[]> Periods = new([TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30)]);
    }
}
