using System.Text;
using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Application.Models;
using Gmail_InboxManager.Infrastructure.Configuration;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.Extensions.Options;

namespace Gmail_InboxManager.Infrastructure.Gmail;

public sealed class GmailService : IGmailService
{
    private readonly GmailOptions _options;
    private readonly GmailOAuthFlow _oauth;

    public GmailService(IOptions<GmailOptions> options, GmailOAuthFlow oauth)
    {
        _options = options.Value;
        _oauth = oauth;
    }

    public async Task<GmailMessage?> GetLatestMessageAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var service = CreateGmailClient(tokenStoreKey, token);
        var listRequest = service.Users.Messages.List("me");
        listRequest.MaxResults = 1;

        var response = await listRequest.ExecuteAsync(cancellationToken);
        var messageId = response.Messages?.FirstOrDefault()?.Id;
        if (string.IsNullOrEmpty(messageId))
        {
            return null;
        }

        var messageRequest = service.Users.Messages.Get("me", messageId);
        messageRequest.Format =
            Google.Apis.Gmail.v1.UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
        var message = await messageRequest.ExecuteAsync(cancellationToken);
        var subject = GetHeaderValue(message, "Subject") ?? "(Brak tematu)";
        var body = DecodeBody(message);

        return new GmailMessage(messageId, subject, body);
    }

    private Google.Apis.Gmail.v1.GmailService CreateGmailClient(
        string tokenStoreKey,
        TokenResponse token)
    {
        var credential = new UserCredential(
            _oauth.Flow,
            tokenStoreKey,
            token);

        return new Google.Apis.Gmail.v1.GmailService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = _options.ApplicationName
        });
    }

    private static string? GetHeaderValue(Message message, string headerName)
    {
        return message.Payload?.Headers?
            .FirstOrDefault(header =>
                string.Equals(header.Name, headerName, StringComparison.OrdinalIgnoreCase))
            ?.Value;
    }

    private static string DecodeBody(Message message)
    {
        var encodedBody = message.Payload?.Parts?
            .FirstOrDefault(part => part.MimeType == "text/plain")
            ?.Body?.Data
            ?? message.Payload?.Body?.Data;

        if (string.IsNullOrEmpty(encodedBody))
        {
            return string.Empty;
        }

        var base64 = encodedBody.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');

        return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
    }
}
