using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Application.Models;
using Gmail_InboxManager.Domain.Entities;

namespace Gmail_InboxManager.Application.Services
{
    public class InboxSyncService : IInboxSyncService
    {
        private const int EngagementWindowDays = 10;
        private static readonly HashSet<string> RelevantLabelIds = new(StringComparer.Ordinal)
        {
            "INBOX",
            "UNREAD",
            "SPAM",
            //"TRASH",
            //"STARRED",
            //"IMPORTANT"
        };

        private readonly IGmailService _gmailService;
        private readonly IInboxSyncRepository _repository;
    
        public InboxSyncService(IGmailService gmailService, IInboxSyncRepository repository)
        {
            _gmailService = gmailService;
            _repository = repository;
        }

        public async Task InitializeAsync(
            Guid accountId, int maxMessages, int lookbackDays, CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxMessages);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lookbackDays);

            var account = await _repository.GetAccountAsync(accountId, cancellationToken)
                ?? throw new InvalidOperationException("Nie znaleziono konta Gmail");

            if (account.LastHistoryId is not null)
                throw new InvalidOperationException("Konto Gmail zostało już zainicjalizowane");

            if((await _repository.GetMessageEngagementsAsync(accountId, cancellationToken)).Any())
                throw new InvalidOperationException("Konto Gmail ma już przypisane rekordy zaangażowania");

            var (initialSnapshot, historyBatch, latestHistoryId) =
                await GetInitialSnapshotAndHistoryAsync(accountId, maxMessages, lookbackDays, cancellationToken);

            var mergedSnapshot = await MergeInitialSnapshotWithChangesAsync(accountId, initialSnapshot, historyBatch, cancellationToken);

            var now = DateTimeOffset.UtcNow;
            var oldestAllowedReceivedAtUtc = now.AddDays(-lookbackDays);

            var engagements = mergedSnapshot
                .Where(message =>
                    message.ReceivedAtUtc >= oldestAllowedReceivedAtUtc &&
                    message.LabelIds.Contains("INBOX", StringComparer.Ordinal) &&
                    !message.LabelIds.Contains("SPAM", StringComparer.Ordinal) &&
                    (message.LabelIds.Contains("UNREAD", StringComparer.Ordinal) ||
                     message.ReceivedAtUtc.AddDays(EngagementWindowDays) > now))
                .Select(message => CreateEngagement(accountId, message, now))
                .ToList();

            await _repository.CommitSyncAsync(
                accountId,
                null,
                newHistoryId: latestHistoryId,
                syncedAtUtc: now,
                messageEngagements: engagements,
                cancellationToken);
        }

        private async Task<(GmailInitialSnapshot snapshot, GmailHistoryBatch history, string latestHistoryId)> GetInitialSnapshotAndHistoryAsync(
            Guid accountId, int maxMessages, int lookbackDays, CancellationToken cancellationToken)
        {
            var initialSnapshot = await _gmailService.GetInitialInboxSnapshotAsync(
                accountId, maxMessages, lookbackDays, cancellationToken);

            var historyBatch = await _gmailService.GetChangesSinceAsync(
                accountId, initialSnapshot.StartHistoryId, cancellationToken);

            var latestHistoryId = historyBatch.LatestHistoryId
                ?? throw new InvalidDataException("Gmail nie zwrócił najnowszego history ID");

            return (initialSnapshot, historyBatch, latestHistoryId);
        }
        private async Task<IReadOnlyList<GmailMessageMetadata>> MergeInitialSnapshotWithChangesAsync(
            Guid accountId, GmailInitialSnapshot initialSnapshot, GmailHistoryBatch historyBatch, CancellationToken cancellationToken)
        {
            var initialMessages = initialSnapshot.Messages.ToDictionary(m => m.Id, StringComparer.Ordinal);

            var addedMessageIds = historyBatch.Changes
                .Where(c => c.Type == GmailMessageChangeType.Added)
                .Select(c => c.MessageId)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            
            var deletedMessageIds = historyBatch.Changes
                .Where(c => c.Type == GmailMessageChangeType.Deleted)
                .Select(c => c.MessageId)
                .ToHashSet(StringComparer.Ordinal);

            var labelModifiedMessageIds = historyBatch.Changes
                .Where(c =>
                     (c.Type == GmailMessageChangeType.LabelsAdded || c.Type == GmailMessageChangeType.LabelsRemoved) &&
                     c.LabelIds.Any(RelevantLabelIds.Contains))
                .Select(c => c.MessageId)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            // Remove messages that were deleted from initial snapshot.
            foreach (var id in deletedMessageIds) initialMessages.Remove(id);

            // Define a set of message IDs that are required to be updated.
            var idsToUpdate = addedMessageIds
                .Concat(labelModifiedMessageIds)
                .Where(id => !deletedMessageIds.Contains(id))
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            // Fetch the updated metadata for the messages that need to be updated.
            var updated = idsToUpdate.Length == 0
                ? new GmailMessageMetadataBatch(Array.Empty<GmailMessageMetadata>(), new HashSet<string>())
                : await _gmailService.GetMessagesMetadataAsync(accountId, idsToUpdate, cancellationToken);


            // Add the updated messages to the initial snapshot, replacing any existing entries.
            foreach (var message in updated.Messages)
                initialMessages[message.Id] = message; // Replace existing entry

            // Create a set of IDs for messages that are either deleted or unavailable.
            var unavailableIds = updated.UnavailableMessageIds
                .ToHashSet(StringComparer.Ordinal);

            // Remove unavailable messages from the initial snapshot.
            foreach (var id in unavailableIds) initialMessages.Remove(id);

            // Return the merged snapshot as a read-only list.
            return initialMessages.Values.ToArray();
        }
        private static MessageEngagement CreateEngagement(
            Guid accountId,
            GmailMessageMetadata message,
            DateTimeOffset observedAtUtc)
        {
            var isUnread = message.LabelIds.Contains("UNREAD", StringComparer.Ordinal);
            var evaluateAfterUtc = message.ReceivedAtUtc.AddDays(EngagementWindowDays);

            var state = !isUnread
                ? MessageEngagementState.Read
                : observedAtUtc >= evaluateAfterUtc
                    ? MessageEngagementState.Ignored
                    : MessageEngagementState.Pending;

            var trackedMessage = new TrackedGmailMessage
            {
                GmailAccountId = accountId,
                GmailMessageId = message.Id,
                SenderAddress = message.SenderAddress,
                ReceivedAtUtc = message.ReceivedAtUtc
            };

            return new MessageEngagement
            {
                EvaluatedAtUtc = state == MessageEngagementState.Pending ? null : observedAtUtc,
                State = state,
                TrackedGmailMessage = trackedMessage
            };
        }
    }
}
