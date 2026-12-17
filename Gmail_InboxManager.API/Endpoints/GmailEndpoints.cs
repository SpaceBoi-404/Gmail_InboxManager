using System.Security.Claims;
using System.Security.Cryptography;
using Gmail_InboxManager.Application.Abstractions;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;

namespace Gmail_InboxManager.API.Endpoints;

public static class GmailEndpoints
{
    private const string OAuthStateCookieName = "__Host-GmailInboxManager.OAuthState";

    public static IEndpointRouteBuilder MapGmailEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/login", async (
            HttpContext context,
            IGmailAccountConnectionService accountConnectionService) =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            var state = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            context.Response.Cookies.Append(
                OAuthStateCookieName,
                state,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/",
                    MaxAge = TimeSpan.FromMinutes(10)
                });

            return Results.Redirect(accountConnectionService.CreateAuthorizationUrl(state));
        });

        endpoints.MapPost("/api/logout", async (
            HttpContext context,
            IGmailAccountConnectionService accountConnectionService) =>
        {
            if (!string.Equals(
                context.Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.Ordinal))
            {
                return Results.Forbid();
            }

            if (!TryGetAccountId(context.User, out var accountId))
            {
                return Results.Unauthorized();
            }

            await accountConnectionService.DisconnectAsync(accountId);
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.NoContent();
        }).RequireAuthorization();

        endpoints.MapGet("/callback", async (
            string? code,
            string? error,
            string? state,
            HttpContext context,
            IGmailAccountConnectionService accountConnectionService,
            IConfiguration configuration,
            CancellationToken cancellationToken) =>
        {
            if (!ValidateAndClearOAuthState(context, state))
            {
                return RedirectToFrontend(configuration, "error", "invalid_state");
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                var reason = error == "access_denied"
                    ? "access_denied"
                    : "authorization_failed";

                return RedirectToFrontend(configuration, "error", reason);
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                return RedirectToFrontend(configuration, "error", "authorization_failed");
            }

            try
            {
                var account = await accountConnectionService.CompleteAuthorizationAsync(
                    code,
                    state!,
                    cancellationToken);

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, account.AccountId.ToString("D")),
                    new Claim(ClaimTypes.Name, account.GmailAddress),
                    new Claim(ClaimTypes.Email, account.GmailAddress)
                };
                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                await context.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                return RedirectToFrontend(configuration, "success");
            }
            catch (Exception exception) when (
                exception is TokenResponseException or HttpRequestException)
            {
                return RedirectToFrontend(configuration, "error", "authorization_failed");
            }
        });

        endpoints.MapGet("/api/test-gmail", async (
            HttpContext context,
            IGmailService gmailService,
            IGmailAccountConnectionService accountConnectionService,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetAccountId(context.User, out var accountId))
            {
                return Results.Unauthorized();
            }

            var account = await accountConnectionService.GetConnectedAccountAsync(
                accountId,
                cancellationToken);
            if (account is null)
            {
                return Results.Unauthorized();
            }

            var message = await gmailService.GetLatestMessageAsync(
                account.AccountId,
                cancellationToken);
            return Results.Ok(new
            {
                status = "Sukces!",
                gmailAddress = account.GmailAddress,
                id = message?.Id,
                temat = message?.Subject,
                tresc = message?.Body
            });
        }).RequireAuthorization();

        return endpoints;
    }

    public static IEndpointRouteBuilder MapInboxSyncTestEndpoint(
        this IEndpointRouteBuilder endpoints)
    {
        //fetch("https://localhost:7202/api/dev/inbox-sync/initialize?maxMessages=100&lookbackDays=30", {
        //method: "POST",
        //    credentials: "include",
        //    headers: { "X-Requested-With": "XMLHttpRequest" }
        //}).then(r => r.text()).then(console.log);

        endpoints.MapPost("/api/dev/inbox-sync/initialize", async (
            HttpContext context,
            IInboxSyncService inboxSyncService,
            int? maxMessages,
            int? lookbackDays,
            CancellationToken cancellationToken) =>
        {
            if (!string.Equals(
                context.Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.Ordinal))
            {
                return Results.Forbid();
            }

            if (!TryGetAccountId(context.User, out var accountId))
            {
                return Results.Unauthorized();
            }

            var messageLimit = maxMessages ?? 100;
            var daysToLookBack = lookbackDays ?? 30;
            if (messageLimit <= 0 || daysToLookBack <= 0)
            {
                return Results.BadRequest("maxMessages and lookbackDays must be greater than zero.");
            }

            await inboxSyncService.InitializeAsync(
                accountId,
                messageLimit,
                daysToLookBack,
                cancellationToken);

            return Results.Ok(new
            {
                status = "initialized",
                maxMessages = messageLimit,
                lookbackDays = daysToLookBack
            });
        }).RequireAuthorization();

        return endpoints;
    }

    private static bool ValidateAndClearOAuthState(HttpContext context, string? state)
    {
        var cookieExists = context.Request.Cookies.TryGetValue(
            OAuthStateCookieName,
            out var expectedState);
        context.Response.Cookies.Delete(
            OAuthStateCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

        if (!cookieExists || string.IsNullOrWhiteSpace(state) || expectedState is null)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(expectedState),
            System.Text.Encoding.UTF8.GetBytes(state));
    }

    private static bool TryGetAccountId(ClaimsPrincipal user, out Guid accountId)
    {
        return Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out accountId);
    }

    private static IResult RedirectToFrontend(
        IConfiguration configuration,
        string status,
        string? reason = null)
    {
        var frontendRedirectUri = configuration["Frontend:RedirectUri"]
            ?? throw new InvalidOperationException("Konfiguracja Frontend:RedirectUri jest wymagana.");
        var query = new Dictionary<string, string?>
        {
            ["oauth"] = status
        };

        if (reason is not null)
        {
            query["reason"] = reason;
        }

        return Results.Redirect(QueryHelpers.AddQueryString(frontendRedirectUri, query));
    }
}
