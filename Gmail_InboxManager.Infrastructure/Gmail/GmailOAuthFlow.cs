using System.Text.Json;
using Gmail_InboxManager.Infrastructure.Configuration;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Util.Store;
using Microsoft.Extensions.Options;

namespace Gmail_InboxManager.Infrastructure.Gmail;

public sealed class GmailOAuthFlow
{
    internal const string UserId = "user";

    public GoogleAuthorizationCodeFlow Flow { get; }
    public string RedirectUri { get; }

    public GmailOAuthFlow(IOptions<GmailOptions> options)
    {
        var gmailOptions = options.Value;
        ValidateOptions(gmailOptions);
        RedirectUri = gmailOptions.RedirectUri;

        Flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = LoadClientSecrets(gmailOptions.CredentialsPath),
            Scopes = new[]
            {
                "openid",
                "email",
                Google.Apis.Gmail.v1.GmailService.Scope.GmailModify
            },
            DataStore = new FileDataStore(gmailOptions.TokenStorePath, fullPath: true)
        });
    }

    private static ClientSecrets LoadClientSecrets(string credentialsPath)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(credentialsPath));
        var webCredentials = document.RootElement.GetProperty("web");

        return new ClientSecrets
        {
            ClientId = webCredentials.GetProperty("client_id").GetString()
                ?? throw new InvalidOperationException("Brak client_id w pliku credentials.json."),
            ClientSecret = webCredentials.GetProperty("client_secret").GetString()
                ?? throw new InvalidOperationException("Brak client_secret w pliku credentials.json.")
        };
    }

    private static void ValidateOptions(GmailOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.RedirectUri))
        {
            throw new InvalidOperationException("Konfiguracja Gmail:RedirectUri jest wymagana.");
        }

        if (string.IsNullOrWhiteSpace(options.CredentialsPath))
        {
            throw new InvalidOperationException("Konfiguracja Gmail:CredentialsPath jest wymagana.");
        }
    }
}
