using Gmail_InboxManager.Application.Models;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IGmailAccountConnectionService
{
    string CreateAuthorizationUrl();

    Task<bool> IsAuthorizedAsync(CancellationToken cancellationToken = default);

    Task<GmailAccountConnectionResult?> GetConnectedAccountAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync();

    Task<GmailAccountConnectionResult> CompleteAuthorizationAsync(string code, CancellationToken cancellationToken = default);
}
