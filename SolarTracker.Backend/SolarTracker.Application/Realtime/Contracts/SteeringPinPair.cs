namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Pair of GPIO pin numbers that drive a single linear motor on the SoC.
/// Used as the wire-level payload for <see cref="SoCInterfaceHubMethods.Client.MoveUp"/>,
/// <see cref="SoCInterfaceHubMethods.Client.MoveDown"/> and
/// <see cref="SoCInterfaceHubMethods.Client.Stop"/>.
/// </summary>
public readonly record struct SteeringPinPair(int MoveUpPin, int MoveDownPin);
