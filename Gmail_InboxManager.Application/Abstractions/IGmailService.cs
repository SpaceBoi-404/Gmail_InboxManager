using Gmail_InboxManager.Application.Models;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IGmailService
{
    Task<GmailMessage?> GetLatestMessageAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<GmailHistoryBatch> GetChangesSinceAsync(Guid accountId, string startHistoryId, CancellationToken cancellationToken = default);
}
