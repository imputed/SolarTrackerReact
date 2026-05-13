using System.Device.Gpio;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Infrastructure.Errors;
using SolarTracker.SoCInterface.Infrastructure.Logging;
using GpioPin = SolarTracker.SoCInterface.Domain.Sensing.GpioPin;
using TiltMeasurement = SolarTracker.SoCInterface.Domain.Sensing.TiltMeasurement;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

/// <summary>
/// Real GPIO-backed tilt sensor. Reads three full PWM duty-cycle periods on
/// the configured pin, averages them, and clamps the result to the supported
/// tilt range. The timestamp comes from an injected <see cref="TimeProvider"/>.
/// </summary>
internal sealed class GpioTiltSensor(
    TimeProvider timeProvider,
    ILogger<GpioTiltSensor> logger) : ITiltSensor
{
    private const int SampleCount = 3;

    public async ValueTask<TiltMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken)
    {
        using var controller = new GpioController();
        OpenInputPin(controller, pin.Number);

        double dutyCycleSum = 0d;
        for (int i = 0; i < SampleCount; i++)
            dutyCycleSum += await ReadDutyCycleAsync(controller, pin.Number, cancellationToken).ConfigureAwait(false);

        double averagedDutyCycle = dutyCycleSum / SampleCount;
        double rawDegrees = averagedDutyCycle * TiltMeasurement.MaxDegrees;

        InfrastructureLog.GpioTiltRead(logger, rawDegrees, pin.Number);
        return TiltMeasurement.Clamp(rawDegrees, timeProvider.GetUtcNow().UtcDateTime);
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
