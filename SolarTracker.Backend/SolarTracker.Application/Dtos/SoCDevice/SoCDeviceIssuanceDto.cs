namespace SolarTracker.Application.Dtos.SoCDevice;

/// <summary>
/// Returned exactly once by <c>POST /api/v1/soc-devices</c>. Contains the
/// freshly generated, plaintext authentication token. The token cannot be
/// retrieved again afterwards; only its hash is persisted.
/// </summary>
public sealed record SoCDeviceIssuanceDto(
    int Id,
    int InstallationSiteId,
    string Name,
    DateTimeOffset CreatedAt,
    string Token);
