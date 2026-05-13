using Microsoft.Extensions.Logging.Abstractions;
using SolarTracker.SoCInterface.Infrastructure.Authentication;

namespace SolarTracker.SoCInterface.Tests.Infrastructure.Authentication;

public sealed class FileDeviceTokenStoreUnitTests : IDisposable
{
    private readonly string tempDirectory;
    private readonly string tokenPath;

    public FileDeviceTokenStoreUnitTests()
    {
        tempDirectory = Path.Combine(Path.GetTempPath(), "soc-token-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDirectory);
        tokenPath = Path.Combine(tempDirectory, "device-token");
    }

    [Fact]
    public async Task TryLoadAsync_ReturnsNull_WhenFileMissing()
    {
        FileDeviceTokenStore store = new(tokenPath, NullLogger<FileDeviceTokenStore>.Instance);

        string? loaded = await store.TryLoadAsync(CancellationToken.None);

        Assert.Null(loaded);
    }

    [Fact]
    public async Task SaveAsync_PersistsTokenAndCreatesMissingDirectories()
    {
        string nestedPath = Path.Combine(tempDirectory, "nested", "device-token");
        FileDeviceTokenStore store = new(nestedPath, NullLogger<FileDeviceTokenStore>.Instance);

        await store.SaveAsync("token-abc", CancellationToken.None);

        Assert.True(File.Exists(nestedPath));
        Assert.Equal("token-abc", await File.ReadAllTextAsync(nestedPath));
    }

    [Fact]
    public async Task TryLoadAsync_ReturnsToken_WhenFileExists()
    {
        FileDeviceTokenStore store = new(tokenPath, NullLogger<FileDeviceTokenStore>.Instance);
        await store.SaveAsync("token-abc", CancellationToken.None);

        string? loaded = await store.TryLoadAsync(CancellationToken.None);

        Assert.Equal("token-abc", loaded);
    }

    [Fact]
    public async Task TryLoadAsync_ReturnsNull_WhenFileIsEmpty()
    {
        await File.WriteAllTextAsync(tokenPath, "   \n");
        FileDeviceTokenStore store = new(tokenPath, NullLogger<FileDeviceTokenStore>.Instance);

        string? loaded = await store.TryLoadAsync(CancellationToken.None);

        Assert.Null(loaded);
    }

    [Fact]
    public async Task TryLoadAsync_TrimsTrailingWhitespace_WhenFileContainsToken()
    {
        await File.WriteAllTextAsync(tokenPath, "token-with-newline\n");
        FileDeviceTokenStore store = new(tokenPath, NullLogger<FileDeviceTokenStore>.Instance);

        string? loaded = await store.TryLoadAsync(CancellationToken.None);

        Assert.Equal("token-with-newline", loaded);
    }

    [Fact]
    public async Task SaveAsync_OverwritesExistingToken()
    {
        FileDeviceTokenStore store = new(tokenPath, NullLogger<FileDeviceTokenStore>.Instance);
        await store.SaveAsync("first", CancellationToken.None);

        await store.SaveAsync("second", CancellationToken.None);

        Assert.Equal("second", await File.ReadAllTextAsync(tokenPath));
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(tempDirectory))
                Directory.Delete(tempDirectory, recursive: true);
        }
        catch
        {
        }
    }
}
