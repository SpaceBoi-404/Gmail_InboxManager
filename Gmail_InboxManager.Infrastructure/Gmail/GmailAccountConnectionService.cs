using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Application.Models;
using Gmail_InboxManager.Domain.Entities;
using Gmail_InboxManager.Infrastructure.Persistence;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure.Gmail;

public sealed class GmailAccountConnectionService : IGmailAccountConnectionService
{
    private const string UserInfoEndpoint = "https://openidconnect.googleapis.com/v1/userinfo";
    private readonly GmailOAuthFlow _oauth;
    private readonly AppDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;

    public GmailAccountConnectionService(
        GmailOAuthFlow oauth,
        AppDbContext dbContext,
        IHttpClientFactory httpClientFactory)
    {
        _oauth = oauth;
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
    }

    public string CreateAuthorizationUrl(string state)
    {
        var request = _oauth.Flow.CreateAuthorizationCodeRequest(_oauth.RedirectUri);
        request.State = state;
        return request.Build().ToString();
    }

    public async Task<GmailAccountConnectionResult?> GetConnectedAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        var account = await _dbContext.GmailAccounts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == accountId, cancellationToken);
        if (account is null)
        {
            return null;
        }

        var tokenStoreKey = GetTokenStoreKey(accountId);
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(tokenStoreKey);
        if (token is null)
        {
            return null;
        }

        return new GmailAccountConnectionResult(account.Id, account.GmailAddress);
    }

    public Task DisconnectAsync(Guid accountId)
    {
        return _oauth.Flow.DataStore.DeleteAsync<TokenResponse>(GetTokenStoreKey(accountId));
    }

    public async Task<GmailAccountConnectionResult> CompleteAuthorizationAsync(
        string code,
        string state,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);

        try
        {
            var token = await _oauth.Flow.ExchangeCodeForTokenAsync(
                state,
                code,
                _oauth.RedirectUri,
                cancellationToken);

            var credential = new UserCredential(_oauth.Flow, state, token);
            var accessToken = await credential.GetAccessTokenForRequestAsync(
                cancellationToken: cancellationToken);
            var googleAccount = await GetGoogleAccountAsync(accessToken, cancellationToken);
            var account = await _dbContext.GmailAccounts
                .SingleOrDefaultAsync(
                    item => item.GoogleSubjectId == googleAccount.Subject,
                    cancellationToken);

            if (account is null)
            {
                account = new GmailAccount
                {
                    Id = Guid.NewGuid(),
                    GoogleSubjectId = googleAccount.Subject,
                    GmailAddress = googleAccount.Email
                };

                _dbContext.GmailAccounts.Add(account);
            }
            else
            {
                account.GmailAddress = googleAccount.Email;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var accountTokenKey = GetTokenStoreKey(account.Id);
            var refreshedToken = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(state)
                ?? token;
            var existingToken = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(accountTokenKey);
            if (string.IsNullOrWhiteSpace(refreshedToken.RefreshToken))
            {
                refreshedToken.RefreshToken = existingToken?.RefreshToken;
            }

            await _oauth.Flow.DataStore.StoreAsync(accountTokenKey, refreshedToken);

            return new GmailAccountConnectionResult(account.Id, account.GmailAddress);
        }
        finally
        {
            await _oauth.Flow.DataStore.DeleteAsync<TokenResponse>(state);
        }
    }

    private static string GetTokenStoreKey(Guid accountId) => accountId.ToString("N");

    private async Task<GoogleAccountInfo> GetGoogleAccountAsync(
        string accessToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, UserInfoEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var client = _httpClientFactory.CreateClient();
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var userInfo = await response.Content.ReadFromJsonAsync<GoogleUserInfo>(
            cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(userInfo?.Subject))
        {
            throw new InvalidOperationException("Google UserInfo did not include a subject.");
        }

        if (string.IsNullOrWhiteSpace(userInfo.Email))
        {
            throw new InvalidOperationException("Google UserInfo did not include an email address.");
        }

        return new GoogleAccountInfo(userInfo.Subject, userInfo.Email);
    }

    private sealed record GoogleAccountInfo(string Subject, string Email);

    private sealed class GoogleUserInfo
    {
        [JsonPropertyName("sub")]
        public string? Subject { get; init; }

        [JsonPropertyName("email")]
        public string? Email { get; init; }
    }
}
