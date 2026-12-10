using Gmail_InboxManager.Domain.Entities;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IInboxSyncRepository
{
    Task<GmailAccount?> GetAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MessageEngagement>> GetMessageEngagementsAsync(
        Guid accountId,
        IReadOnlyCollection<string> messageIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MessageEngagement>> GetMessageEngagementsAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task CommitSyncAsync(
        Guid accountId,
        string? expectedHistoryId,
        string newHistoryId,
        DateTimeOffset syncedAtUtc,
        IReadOnlyCollection<MessageEngagement> messageEngagements,
        CancellationToken cancellationToken = default);
}
