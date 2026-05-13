using System.Device.Gpio;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Infrastructure.Errors;
using SolarTracker.SoCInterface.Infrastructure.Logging;
using GpioPin = SolarTracker.SoCInterface.Domain.Sensing.GpioPin;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class GpioCurrentSensor(
    TimeProvider timeProvider,
    ILogger<GpioCurrentSensor> logger) : ICurrentSensor
{
    private const int SampleCount = 3;
    private const double MaxScaledMilliamps = 50_000d;

    public async ValueTask<CurrentMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken)
    {
        using var controller = new GpioController();
        OpenInputPin(controller, pin.Number);

        double dutyCycleSum = 0d;
        for (int i = 0; i < SampleCount; i++)
            dutyCycleSum += await ReadDutyCycleAsync(controller, pin.Number, cancellationToken).ConfigureAwait(false);

        double averagedDutyCycle = dutyCycleSum / SampleCount;
        double rawMilliamps = averagedDutyCycle * MaxScaledMilliamps;

        InfrastructureLog.GpioCurrentRead(logger, rawMilliamps, pin.Number);
        return CurrentMeasurement.Clamp(rawMilliamps, timeProvider.GetUtcNow().UtcDateTime);
    }

    private static void OpenInputPin(GpioController controller, int pinNumber)
    {
        if (!controller.IsPinOpen(pinNumber))
            controller.OpenPin(pinNumber, PinMode.Input);
    }

    private static async ValueTask<double> ReadDutyCycleAsync(
        GpioController controller,
        int pinNumber,
        CancellationToken cancellationToken)
    {
        await WaitForEdgeAsync(controller, pinNumber, PinEventTypes.Rising, cancellationToken).ConfigureAwait(false);

        Stopwatch highStopwatch = Stopwatch.StartNew();
        await WaitForEdgeAsync(controller, pinNumber, PinEventTypes.Falling, cancellationToken).ConfigureAwait(false);
        highStopwatch.Stop();

        Stopwatch lowStopwatch = Stopwatch.StartNew();
        await WaitForEdgeAsync(controller, pinNumber, PinEventTypes.Rising, cancellationToken).ConfigureAwait(false);
        lowStopwatch.Stop();

        double periodMs = highStopwatch.Elapsed.TotalMilliseconds + lowStopwatch.Elapsed.TotalMilliseconds;
        if (periodMs <= 0d)
            throw new InvalidOperationException(InfrastructureTextCatalog.PwmPeriodMustBeGreaterThanZero);

        return highStopwatch.Elapsed.TotalMilliseconds / periodMs;
    }

    private static async ValueTask WaitForEdgeAsync(
        GpioController controller,
        int pinNumber,
        PinEventTypes edge,
        CancellationToken cancellationToken)
    {
        TaskCompletionSource taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        void Handler(object sender, PinValueChangedEventArgs args)
        {
            if ((args.ChangeType & edge) != 0)
                taskCompletionSource.TrySetResult();
        }

        controller.RegisterCallbackForPinValueChangedEvent(pinNumber, edge, Handler);

        try
        {
            using CancellationTokenRegistration registration =
                cancellationToken.Register(() => taskCompletionSource.TrySetCanceled(cancellationToken));
            await taskCompletionSource.Task.ConfigureAwait(false);
        }
        finally
        {
            controller.UnregisterCallbackForPinValueChangedEvent(pinNumber, Handler);
        }
    }
}
