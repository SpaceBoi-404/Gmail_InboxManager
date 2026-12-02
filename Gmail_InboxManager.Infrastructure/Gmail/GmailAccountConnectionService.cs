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

    public string CreateAuthorizationUrl()
    {
        var request = _oauth.Flow.CreateAuthorizationCodeRequest(_oauth.RedirectUri);
        return request.Build().ToString();
    }

    public async Task<bool> IsAuthorizedAsync(CancellationToken cancellationToken = default)
    {
        return await GetConnectedAccountAsync(cancellationToken) is not null;
    }

    public async Task<GmailAccountConnectionResult?> GetConnectedAccountAsync(
        CancellationToken cancellationToken = default)
    {
        var token = await _oauth.Flow.DataStore.GetAsync<TokenResponse>(GmailOAuthFlow.UserId);
        if (token is null)
        {
            return null;
        }

        var credential = new UserCredential(_oauth.Flow, GmailOAuthFlow.UserId, token);
        var accessToken = await credential.GetAccessTokenForRequestAsync(
            cancellationToken: cancellationToken);
        var googleAccount = await GetGoogleAccountAsync(accessToken, cancellationToken);
        var account = await _dbContext.GmailAccounts
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.GoogleSubjectId == googleAccount.Subject,
                cancellationToken);

        return account is null
            ? null
            : new GmailAccountConnectionResult(account.Id, googleAccount.Email);
    }

    public Task DisconnectAsync()
    {
        return _oauth.Flow.DataStore.DeleteAsync<TokenResponse>(GmailOAuthFlow.UserId);
    }

    public async Task<GmailAccountConnectionResult> CompleteAuthorizationAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        var token = await _oauth.Flow.ExchangeCodeForTokenAsync(
            GmailOAuthFlow.UserId,
            code,
            _oauth.RedirectUri,
            cancellationToken);

        var googleAccount = await GetGoogleAccountAsync(token.AccessToken, cancellationToken);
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

        return new GmailAccountConnectionResult(account.Id, account.GmailAddress);
    }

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
