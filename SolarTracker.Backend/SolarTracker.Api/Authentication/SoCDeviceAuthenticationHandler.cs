using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using SolarTracker.Api.Logging;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Api.Authentication;

internal sealed class SoCDeviceAuthenticationHandler(
    IOptionsMonitor<SoCDeviceAuthenticationOptions> options,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    ISoCDeviceRepository repository)
    : AuthenticationHandler<SoCDeviceAuthenticationOptions>(options, loggerFactory, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!TryExtractToken(out string token))
            return AuthenticateResult.NoResult();

        string tokenHash = SoCDeviceToken.Hash(token);
        SoCDevice? device = await repository
            .FindByTokenHashAsync(tokenHash, Context.RequestAborted)
            .ConfigureAwait(false);

        if (device is null)
        {
            ApiLog.SoCDeviceAuthenticationFailed(Logger, SoCDeviceAuthenticationTextCatalog.UnknownTokenReason());
            return AuthenticateResult.Fail(SoCDeviceAuthenticationTextCatalog.InvalidTokenFailureMessage());
        }

        Claim[] claims =
        [
            new Claim(SoCDeviceClaimTypes.DeviceId, device.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(SoCDeviceClaimTypes.InstallationSiteId, device.InstallationSiteId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.NameIdentifier, string.Create(CultureInfo.InvariantCulture, $"soc-{device.Id}")),
            new Claim(ClaimTypes.Name, device.Name),
        ];
        ClaimsIdentity identity = new(claims, Scheme.Name, ClaimTypes.Name, ClaimTypes.Role);
        ClaimsPrincipal principal = new(identity);

        ApiLog.SoCDeviceAuthenticated(Logger, device.Id);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    private bool TryExtractToken(out string token)
    {
        if (Request.Headers.TryGetValue(SoCDeviceAuthenticationDefaults.AuthorizationHeaderName(), out StringValues header))
        {
            string bearerPrefix = SoCDeviceAuthenticationDefaults.BearerPrefix();
            string? headerValue = header.ToString();
            if (!string.IsNullOrWhiteSpace(headerValue) &&
                headerValue.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string candidate = headerValue[bearerPrefix.Length..].Trim();
                if (candidate.Length > 0)
                {
                    token = candidate;
                    return true;
                }
            }
        }

        if (Request.Query.TryGetValue(SoCDeviceAuthenticationDefaults.AccessTokenQueryParameter(), out StringValues queryToken))
        {
            string queryValue = queryToken.ToString();
            if (!string.IsNullOrWhiteSpace(queryValue))
            {
                token = queryValue;
                return true;
            }
        }

        token = string.Empty;
        return false;
    }
}
