using Gmail_InboxManager.Application.Models;

namespace Gmail_InboxManager.Application.Abstractions;

public interface IGmailService
{
    Task<GmailMessage?> GetLatestMessageAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<string> GetMessageContentAsync(
        Guid accountId, string gmailMessageId, CancellationToken cancellationToken = default);
    Task<GmailHistoryBatch> GetChangesSinceAsync(
        Guid accountId, string startHistoryId, CancellationToken cancellationToken = default);
    Task<GmailMessageMetadata> GetOneMessageMetadataAsync(
        Guid accountId, string messageId, CancellationToken cancellationToken = default);
    Task<GmailMessageMetadataBatch> GetMessagesMetadataAsync(
        Guid accountId, IReadOnlyCollection<string> messageIds, CancellationToken cancellationToken = default);
    Task<GmailInitialSnapshot> GetInitialInboxSnapshotAsync(
        Guid accountId, int maxMessages, int lookbackDays, CancellationToken cancellationToken = default);
}
