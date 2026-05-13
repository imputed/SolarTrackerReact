namespace SolarTracker.Application.Interfaces.Services;

public interface IPanelInstrumentationCaptureService
{
    ValueTask CaptureAsync(int solarPanelId, CancellationToken cancellationToken);
}
