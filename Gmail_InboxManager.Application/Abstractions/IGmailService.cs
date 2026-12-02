using Gmail_InboxManager.Application.Models;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IGmailService
{
    Task<GmailMessage?> GetLatestMessageAsync(CancellationToken cancellationToken = default);
    Task<GmailHistoryBatch> GetChangesSinceAsync(string startHistoryId, CancellationToken cancellationToken = default);
}
