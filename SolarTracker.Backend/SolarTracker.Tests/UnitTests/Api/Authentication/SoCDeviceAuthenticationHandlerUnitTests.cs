using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.Api.Authentication;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Api.Authentication;

public sealed class SoCDeviceAuthenticationHandlerUnitTests
{
    [Fact]
    public async Task HandleAuthenticateAsync_ShouldReturnNoResult_WhenNoTokenIsProvided()
    {
        // Arrange
        Mock<ISoCDeviceRepository> repository = new();
        SoCDeviceAuthenticationHandler handler = await CreateHandlerAsync(repository.Object, new DefaultHttpContext());

        // Act
        AuthenticateResult result = await handler.AuthenticateAsync();

        // Assert
        Assert.False(result.Succeeded);
        Assert.True(result.None);
        repository.Verify(
            x => x.FindByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAuthenticateAsync_ShouldFail_WhenBearerTokenDoesNotMatchAnyDevice()
    {
        // Arrange
        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.FindByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<SoCDevice?>((SoCDevice?)null));

        DefaultHttpContext httpContext = new();
        httpContext.Request.Headers.Authorization = $"Bearer some-unknown-token";

        SoCDeviceAuthenticationHandler handler = await CreateHandlerAsync(repository.Object, httpContext);

        // Act
        AuthenticateResult result = await handler.AuthenticateAsync();

        // Assert
        Assert.False(result.Succeeded);
        Assert.NotNull(result.Failure);
    }

    [Fact]
    public async Task HandleAuthenticateAsync_ShouldSucceedWithClaims_WhenBearerTokenMatchesActiveDevice()
    {
        // Arrange
        SoCDevice device = new()
        {
            Id = 42,
            InstallationSiteId = 7,
            Name = "rpi-roof",
            TokenHash = SoCDeviceToken.Hash("good-token"),
            CreatedAt = DateTimeOffset.UnixEpoch,
            IsActive = true,
        };

        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.FindByTokenHashAsync(SoCDeviceToken.Hash("good-token"), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<SoCDevice?>(device));

        DefaultHttpContext httpContext = new();
        httpContext.Request.Headers.Authorization = "Bearer good-token";

        SoCDeviceAuthenticationHandler handler = await CreateHandlerAsync(repository.Object, httpContext);

        // Act
        AuthenticateResult result = await handler.AuthenticateAsync();

        // Assert
        Assert.True(result.Succeeded);
        ClaimsPrincipal principal = result.Principal!;
        Assert.Equal("42", principal.FindFirstValue(SoCDeviceClaimTypes.DeviceId));
        Assert.Equal("7", principal.FindFirstValue(SoCDeviceClaimTypes.InstallationSiteId));
        Assert.Equal("rpi-roof", principal.FindFirstValue(ClaimTypes.Name));
        Assert.True(principal.TryGetSoCDeviceId(out int parsedDeviceId));
        Assert.Equal(42, parsedDeviceId);
        Assert.True(principal.TryGetInstallationSiteId(out int parsedSiteId));
        Assert.Equal(7, parsedSiteId);
    }

    [Fact]
    public async Task HandleAuthenticateAsync_ShouldSucceed_WhenTokenIsProvidedAsAccessTokenQueryParameter()
    {
        // Arrange
        SoCDevice device = new()
        {
            Id = 13,
            InstallationSiteId = 2,
            Name = "ws-pi",
            TokenHash = SoCDeviceToken.Hash("ws-token"),
            CreatedAt = DateTimeOffset.UnixEpoch,
            IsActive = true,
        };

        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.FindByTokenHashAsync(SoCDeviceToken.Hash("ws-token"), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<SoCDevice?>(device));

        DefaultHttpContext httpContext = new();
        httpContext.Request.QueryString = new QueryString("?access_token=ws-token");

        SoCDeviceAuthenticationHandler handler = await CreateHandlerAsync(repository.Object, httpContext);

        // Act
        AuthenticateResult result = await handler.AuthenticateAsync();

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal("13", result.Principal!.FindFirstValue(SoCDeviceClaimTypes.DeviceId));
    }

    private static async Task<SoCDeviceAuthenticationHandler> CreateHandlerAsync(
        ISoCDeviceRepository repository,
        HttpContext httpContext)
    {
        IOptionsMonitor<SoCDeviceAuthenticationOptions> optionsMonitor =
            new TestOptionsMonitor<SoCDeviceAuthenticationOptions>(new SoCDeviceAuthenticationOptions());
        SoCDeviceAuthenticationHandler handler = new(
            optionsMonitor,
            NullLoggerFactory.Instance,
            UrlEncoder.Default,
            repository);

        AuthenticationScheme scheme = new(
            SoCDeviceAuthenticationDefaults.AuthenticationScheme,
            displayName: null,
            handlerType: typeof(SoCDeviceAuthenticationHandler));
        await handler.InitializeAsync(scheme, httpContext);
        return handler;
    }

    private sealed class TestOptionsMonitor<TOptions>(TOptions value) : IOptionsMonitor<TOptions>
        where TOptions : class
    {
        public TOptions CurrentValue { get; } = value;

        public TOptions Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<TOptions, string?> listener) => null;
    }
}
