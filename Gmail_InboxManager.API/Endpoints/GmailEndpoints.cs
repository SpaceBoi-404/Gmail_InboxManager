using Gmail_InboxManager.Application.Abstractions;

namespace Gmail_InboxManager.API.Endpoints;

public static class GmailEndpoints
{
    public static IEndpointRouteBuilder MapGmailEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/login", (IGmailAccountConnectionService accountConnectionService) =>
            Results.Redirect(accountConnectionService.CreateAuthorizationUrl()));

        endpoints.MapGet("/callback", async (
            string? code,
            IGmailAccountConnectionService accountConnectionService,
            IConfiguration configuration,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Results.BadRequest("Brak kodu autoryzacyjnego.");
            }

            await accountConnectionService.CompleteAuthorizationAsync(
                code,
                cancellationToken);

            var frontendRedirectUri = configuration["Frontend:RedirectUri"]
                ?? throw new InvalidOperationException("Konfiguracja Frontend:RedirectUri jest wymagana.");

            return Results.Redirect(frontendRedirectUri);
        });

        endpoints.MapGet("/api/test-gmail", async (
            IGmailService gmailService,
            IGmailAccountConnectionService accountConnectionService,
            CancellationToken cancellationToken) =>
        {
            if (!await accountConnectionService.IsAuthorizedAsync(cancellationToken))
            {
                return Results.Redirect("/login");
            }

            var message = await gmailService.GetLatestMessageAsync(cancellationToken);
            if (message is null)
            {
                return Results.Ok("Brak wiadomości.");
            }

            return Results.Ok(new
            {
                status = "Sukces!",
                id = message.Id,
                temat = message.Subject,
                tresc = message.Body
            });
        });

        return endpoints;
    }
}
