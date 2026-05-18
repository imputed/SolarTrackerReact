using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Infrastructure.Errors;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Authentication;

public sealed class FileDeviceTokenStore(string path, ILogger<FileDeviceTokenStore> logger) : IDeviceTokenStore
{
    private const string TempSuffix = ".tmp";

    private readonly string path = string.IsNullOrWhiteSpace(path)
        ? throw new ArgumentException(InfrastructureTextCatalog.DeviceTokenStorePathMissing, nameof(path))
        : path;

    public async ValueTask<string?> TryLoadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            string content = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
            string trimmed = content.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
        catch (Exception ex)
        {
            SoCInterfaceLog.Infrastructure.DeviceTokenLoadFailed(logger, path, ex);
            return null;
        }
    }

    public async ValueTask SaveAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string tempPath = path + TempSuffix;
        await File.WriteAllTextAsync(tempPath, token, cancellationToken).ConfigureAwait(false);
        TryRestrictPermissions(tempPath);

        File.Move(tempPath, path, overwrite: true);
        TryRestrictPermissions(path);
        SoCInterfaceLog.Infrastructure.DeviceTokenPersisted(logger, path);
    }

    private void TryRestrictPermissions(string filePath)
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS() && !OperatingSystem.IsFreeBSD())
            return;

        try
        {
            File.SetUnixFileMode(filePath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
        catch (Exception ex)
        {
            SoCInterfaceLog.Infrastructure.DeviceTokenPermissionAdjustFailed(logger, filePath, ex);
        }
    }
}
