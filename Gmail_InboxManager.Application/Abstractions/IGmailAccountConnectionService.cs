using Gmail_InboxManager.Application.Models;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IGmailAccountConnectionService
{
    string CreateAuthorizationUrl(string state);

    Task<GmailAccountConnectionResult?> GetConnectedAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task DisconnectAsync(Guid accountId);

    Task<GmailAccountConnectionResult> CompleteAuthorizationAsync(
        string code,
        string state,
        CancellationToken cancellationToken = default);
}
