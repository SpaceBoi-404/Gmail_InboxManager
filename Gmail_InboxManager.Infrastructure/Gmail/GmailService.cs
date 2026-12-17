using System.Text;
using System.Globalization;
using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Application.Models;
using Gmail_InboxManager.Infrastructure.Configuration;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Options;
using Google;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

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
        messageRequest.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
        var message = await messageRequest.ExecuteAsync(cancellationToken);
        var subject = GetHeaderValue(message, "Subject") ?? "(Brak tematu)";
        var body = DecodeBody(message);

        return new GmailMessage(messageId, subject, body);
    }

    public async Task<string> GetMessageContentAsync(
        Guid accountId,
        string gmailMessageId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gmailMessageId);

        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var service = CreateGmailClient(tokenStoreKey, token);
        var messageRequest = service.Users.Messages.Get("me", gmailMessageId);
        messageRequest.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;

        var message = await messageRequest.ExecuteAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(message.Id))
            throw new InvalidDataException("Gmail zwrócił wiadomość bez ID.");

        var subject = GetHeaderValue(message, "Subject") ?? "(Brak tematu)";
        var body = DecodeBody(message);

        return $"Subject: {subject}{Environment.NewLine}{Environment.NewLine}{body}";
    }

    public async Task<GmailHistoryBatch> GetChangesSinceAsync(Guid accountId, string startHistoryId, CancellationToken cancellationToken = default)
    {
        // Dokumentacja: https://developers.google.com/workspace/gmail/api/reference/rest/v1/users.history/list?hl=pl

        if (!ulong.TryParse(startHistoryId, NumberStyles.None, 
            CultureInfo.InvariantCulture, out var parsedHistoryId))
        {
            throw new ArgumentException("Nieprawidłowy startHistoryId", nameof(startHistoryId));
        }

        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var client = CreateGmailClient(tokenStoreKey,token);

        var historyRequest = client.Users.History.List("me");
        historyRequest.StartHistoryId = parsedHistoryId;

        var changes = new List<GmailMessageChange>();
        void AddChange(string? messageId, GmailMessageChangeType type, IEnumerable<string>? labelIds = null)
        {
            if (string.IsNullOrWhiteSpace(messageId))
                throw new InvalidOperationException("Gmail history change is missing a message ID.");

            changes.Add(new GmailMessageChange(
                messageId, type, labelIds?.ToArray() ?? Array.Empty<string>()));
        }

        var latestHistoryId = parsedHistoryId;
        string? nextPageToken = null;
        do
        {
            historyRequest.PageToken = nextPageToken;
            var response = await historyRequest.ExecuteAsync(cancellationToken);

            if (response.History is not null)
            {
                foreach (History history in response.History)
                {
                    if (history.MessagesAdded is not null)
                    {
                        foreach (var item in history.MessagesAdded)
                            AddChange(item.Message?.Id, GmailMessageChangeType.Added);
                    }
                    if (history.MessagesDeleted is not null)
                    {
                        foreach (var item in history.MessagesDeleted)
                            AddChange(item.Message?.Id, GmailMessageChangeType.Deleted);
                    }
                    if (history.LabelsAdded is not null)
                    {
                        foreach (var item in history.LabelsAdded)
                            AddChange(item.Message?.Id, GmailMessageChangeType.LabelsAdded, item.LabelIds);
                    }
                    if (history.LabelsRemoved is not null)
                    {
                        foreach (var item in history.LabelsRemoved)
                            AddChange(item.Message?.Id, GmailMessageChangeType.LabelsRemoved, item.LabelIds);
                    }
                }
            }

            if (response.HistoryId.HasValue)
                latestHistoryId = response.HistoryId.Value;

            nextPageToken = response.NextPageToken;
        }
        while (nextPageToken is not null);

        return new GmailHistoryBatch(latestHistoryId.ToString(CultureInfo.InvariantCulture), changes);
    }
    public async Task<GmailMessageMetadata> GetOneMessageMetadataAsync(Guid accountId, string messageId, CancellationToken cancellationToken = default)
    {
        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var service = CreateGmailClient(tokenStoreKey, token);

        return await GetMessageMetadataAsync(service, messageId, cancellationToken);
    }

    public async Task<GmailMessageMetadataBatch> GetMessagesMetadataAsync(
        Guid accountId, IReadOnlyCollection<string> messageIds, CancellationToken cancellationToken = default)
    {
        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var service = CreateGmailClient(tokenStoreKey, token);

        var messages = new List<GmailMessageMetadata>();
        var unavailableMessageIds = new HashSet<string>();

        foreach (var messageId in messageIds)
        {
            try
            {
                messages.Add(await GetMessageMetadataAsync(service, messageId, cancellationToken));
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
            {
                unavailableMessageIds.Add(messageId);
            }
        }
        return new GmailMessageMetadataBatch(messages, unavailableMessageIds);
    }
    public async Task<GmailInitialSnapshot> GetInitialInboxSnapshotAsync(
        Guid accountId, int maxMessages, int lookbackDays, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxMessages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lookbackDays);

        var tokenStoreKey = accountId.ToString("N");
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey)
            ?? throw new InvalidOperationException("Użytkownik nie jest autoryzowany.");

        var service = CreateGmailClient(tokenStoreKey, token);
        var startHistoryId = await GetStartHistoryIdAsync(service, cancellationToken);

        var request = service.Users.Messages.List("me");
        request.Q = $"in:inbox newer_than:{lookbackDays}d"; 

        var messages = new List<GmailMessageMetadata>();
        int scanned = 0;
        string? nextPageToken = null;
        while (scanned < maxMessages)
        {
            request.MaxResults = Math.Min(100, maxMessages - scanned);
            request.PageToken = nextPageToken;

            var response = await request.ExecuteAsync(cancellationToken);
            var ids = response.Messages?
                .Where(m => !string.IsNullOrWhiteSpace(m.Id))
                .Select(m => m.Id)
                .ToArray() ?? Array.Empty<string>();

            scanned += ids.Length;

            foreach (var id in ids)
            {
                try
                {
                    messages.Add(await GetMessageMetadataAsync(service, id, cancellationToken));
                }
                catch (GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // The message disappeared after list() returned it; skip it.
                }
            }
            nextPageToken = response.NextPageToken;
            if (nextPageToken is null) break;
        }
        return new GmailInitialSnapshot(startHistoryId, messages);
    }

    private async Task<string> GetStartHistoryIdAsync(
        Google.Apis.Gmail.v1.GmailService service,
        CancellationToken cancellationToken)
    {
        var profile = await service.Users.GetProfile("me").ExecuteAsync(cancellationToken);

        if (profile.HistoryId is null)
            throw new InvalidDataException("Gmail nie zwrócił HistoryId.");

        return profile.HistoryId.Value.ToString(CultureInfo.InvariantCulture);
    }
    private async Task<GmailMessageMetadata> GetMessageMetadataAsync(
        Google.Apis.Gmail.v1.GmailService service, string messageId, CancellationToken cancellationToken)
    {
        var messageRequest = service.Users.Messages.Get("me", messageId);
        messageRequest.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Metadata;

        var message = await messageRequest.ExecuteAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(message.Id))
            throw new InvalidDataException("Gmail zwrócił wiadomość bez ID.");


        var fromHeader = GetHeaderValue(message, "From");
        if (string.IsNullOrWhiteSpace(fromHeader))
            throw new InvalidDataException("Gmail zwrócił wiadomość bez nagłówka From.");

        string senderAddress;
        try
        {
            senderAddress = new System.Net.Mail.MailAddress(fromHeader)
                .Address
                .Trim()
                .ToLowerInvariant();
        }
        catch (FormatException ex)
        {
            throw new InvalidDataException($"Gmail zwrócił wiadomość z nieprawidłowym nagłówkiem From.", ex);
        }

        if (message.InternalDate is not long internalDate)
        {
            throw new InvalidDataException("Gmail zwrócił wiadomość bez prawidłowej daty otrzymania.");
        }

        return new GmailMessageMetadata(
            message.Id,
            senderAddress,
            DateTimeOffset.FromUnixTimeMilliseconds(internalDate),
            message.LabelIds?.ToArray() ?? Array.Empty<string>());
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
