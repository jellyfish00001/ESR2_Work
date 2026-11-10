using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.Net.Http.Headers;

namespace ERS
{
    /// <summary>
    /// Validates DSP bearer tokens without employee lookup or an app ID allowlist.
    /// </summary>
    public class AuthorizationAttribute : AuthenticationHandler<JwtBearerOptions>
    {
        public AuthorizationAttribute(
            IOptionsMonitor<JwtBearerOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() != null)
            {
                return AuthenticateResult.NoResult();
            }

            var authHeader = Request.Headers[HeaderNames.Authorization].ToString();
            if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                Logger.LogWarning("[DSP Authorization] Missing or invalid Authorization header");
                return AuthenticateResult.Fail("Missing or invalid Authorization header.");
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
            {
                Logger.LogWarning("[DSP Authorization] Invalid token format");
                return AuthenticateResult.Fail("Invalid token.");
            }

            var configManager = Options.ConfigurationManager;
            if (configManager == null)
            {
                Logger.LogError("[DSP Authorization] OIDC configuration manager is not configured");
                throw new InvalidOperationException("DSP OIDC configuration manager is not configured.");
            }

            // Metadata and signing keys are cached by the scheme's configuration manager.
            OpenIdConnectConfiguration oidcConfig;
            try
            {
                oidcConfig = await configManager.GetConfigurationAsync(Context.RequestAborted);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is IOException || ex is InvalidOperationException)
            {
                Logger.LogError(ex, "[DSP Authorization] Unable to retrieve OIDC configuration");
                throw;
            }
            var validationParameters = Options.TokenValidationParameters.Clone();
            validationParameters.IssuerSigningKeys = oidcConfig.SigningKeys;

            try
            {
                var principal = handler.ValidateToken(token, validationParameters, out _);
                return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
            }
            catch (SecurityTokenSignatureKeyNotFoundException ex)
            {
                configManager.RequestRefresh();
                Logger.LogWarning(ex, "[DSP Authorization] Signing key not found; requested metadata refresh");
                return AuthenticateResult.Fail("Invalid token.");
            }
            catch (SecurityTokenException ex)
            {
                Logger.LogWarning(ex, "[DSP Authorization] Token validation failed");
                return AuthenticateResult.Fail("Invalid token.");
            }
            catch (ArgumentException ex)
            {
                Logger.LogWarning(ex, "[DSP Authorization] Malformed token");
                return AuthenticateResult.Fail("Invalid token.");
            }
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.Headers[HeaderNames.WWWAuthenticate] = JwtBearerDefaults.AuthenticationScheme;
            return Task.CompletedTask;
        }
    }
}
