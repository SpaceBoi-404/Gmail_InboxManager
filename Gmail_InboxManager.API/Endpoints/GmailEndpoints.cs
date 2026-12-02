using Gmail_InboxManager.Application.Abstractions;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.WebUtilities;

namespace Gmail_InboxManager.API.Endpoints;

public static class GmailEndpoints
{
    public static IEndpointRouteBuilder MapGmailEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/login", (IGmailAccountConnectionService accountConnectionService) =>
            Results.Redirect(accountConnectionService.CreateAuthorizationUrl()));

        endpoints.MapPost("/api/logout", async (
            IGmailAccountConnectionService accountConnectionService) =>
        {
            await accountConnectionService.DisconnectAsync();
            return Results.NoContent();
        });

        endpoints.MapGet("/callback", async (
            string? code,
            string? error,
            IGmailAccountConnectionService accountConnectionService,
            IConfiguration configuration,
            CancellationToken cancellationToken) =>
        {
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
                await accountConnectionService.CompleteAuthorizationAsync(
                    code,
                    cancellationToken);

                return RedirectToFrontend(configuration, "success");
            }
            catch (TokenResponseException)
            {
                return RedirectToFrontend(configuration, "error", "authorization_failed");
            }
        });

        endpoints.MapGet("/api/test-gmail", async (
            IGmailService gmailService,
            IGmailAccountConnectionService accountConnectionService,
            CancellationToken cancellationToken) =>
        {
            var account = await accountConnectionService.GetConnectedAccountAsync(cancellationToken);
            if (account is null)
            {
                return Results.Redirect("/login");
            }

            var message = await gmailService.GetLatestMessageAsync(cancellationToken);
            return Results.Ok(new
            {
                status = "Sukces!",
                gmailAddress = account.GmailAddress,
                id = message?.Id,
                temat = message?.Subject,
                tresc = message?.Body
            });
        });

        return endpoints;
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
