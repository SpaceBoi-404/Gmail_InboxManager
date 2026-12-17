using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure.Persistence;

public sealed class InboxSyncRepository : IInboxSyncRepository
{
    private readonly AppDbContext _dbContext;

    public InboxSyncRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GmailAccount?> GetAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.GmailAccounts
            .AsNoTracking()
            .SingleOrDefaultAsync(account => account.Id == accountId, cancellationToken);
    }

    public async Task<IReadOnlyList<MessageEngagement>> GetMessageEngagementsAsync(
        Guid accountId,
        IReadOnlyCollection<string> messageIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(messageIds);

        if (messageIds.Count == 0)
            return Array.Empty<MessageEngagement>();

        return await _dbContext.MessageEngagements
            .AsNoTracking()
            .Where(message =>
                message.TrackedGmailMessage.GmailAccountId == accountId &&
                messageIds.Contains(message.TrackedGmailMessage.GmailMessageId))
            .Include(message => message.TrackedGmailMessage)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MessageEngagement>> GetMessageEngagementsAsync(
    Guid accountId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.MessageEngagements
            .AsNoTracking()
            .Where(message => message.TrackedGmailMessage.GmailAccountId == accountId)
            .Include(message => message.TrackedGmailMessage)
            .ToListAsync(cancellationToken);
    }

    public async Task CommitSyncAsync(
        Guid accountId,
        string? expectedHistoryId,
        string newHistoryId,
        DateTimeOffset syncedAtUtc,
        IReadOnlyCollection<MessageEngagement> messageEngagements,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newHistoryId);
        ArgumentNullException.ThrowIfNull(messageEngagements);

        var incomingRecords = messageEngagements
            .Select(engagement => (
                Engagement: engagement,
                TrackedMessage: engagement.TrackedGmailMessage))
            .ToArray();

        if (incomingRecords.Any(record => record.TrackedMessage.GmailAccountId != accountId))
        {
            throw new ArgumentException(
                "Nie wszystkie MessageEngagement należą do zsynchronizowanego konta.",
                nameof(messageEngagements));
        }

        if (incomingRecords
            .Select(record => record.TrackedMessage.GmailMessageId)
            .Distinct(StringComparer.Ordinal)
            .Count() != incomingRecords.Length)
        {
            throw new ArgumentException(
                "Zsynchronizowana lista MessageEngagement zawiera zduplikowane identyfikatory wiadomości.",
                nameof(messageEngagements));
        }

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var updatedAccounts = await _dbContext.GmailAccounts
            .Where(account =>
                account.Id == accountId &&
                account.LastHistoryId == expectedHistoryId)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(account => account.LastHistoryId, newHistoryId)
                .SetProperty(account => account.LastSyncedAtUtc, syncedAtUtc),
                cancellationToken);

        if (updatedAccounts != 1)
        {
            throw new InvalidOperationException(
                "Konto nie zostało znalezione, lub jego wskaźnik historii zmienił się podczas synchronizacji.");
        }

        var gmailMessageIds = incomingRecords
            .Select(record => record.TrackedMessage.GmailMessageId)
            .ToArray();

        var existingTrackedMessages = gmailMessageIds.Length == 0
            ? new Dictionary<string, TrackedGmailMessage>(StringComparer.Ordinal)
            : await _dbContext.TrackedGmailMessages
                .Where(message =>
                    message.GmailAccountId == accountId &&
                    gmailMessageIds.Contains(message.GmailMessageId))
                .ToDictionaryAsync(
                    message => message.GmailMessageId,
                    StringComparer.Ordinal,
                    cancellationToken);

        var trackedMessageIds = existingTrackedMessages.Values
            .Select(message => message.Id)
            .ToArray();
        var existingEngagements = trackedMessageIds.Length == 0
            ? new Dictionary<Guid, MessageEngagement>()
            : await _dbContext.MessageEngagements
                .Where(message => trackedMessageIds.Contains(message.TrackedGmailMessageId))
                .ToDictionaryAsync(
                    message => message.TrackedGmailMessageId,
                    cancellationToken);

        foreach (var (incoming, incomingTrackedMessage) in incomingRecords)
        {
            if (!existingTrackedMessages.TryGetValue(
                    incomingTrackedMessage.GmailMessageId,
                    out var existingTrackedMessage))
            {
                _dbContext.MessageEngagements.Add(incoming);
                continue;
            }

            incoming.TrackedGmailMessage = existingTrackedMessage;

            if (!existingEngagements.TryGetValue(
                    existingTrackedMessage.Id,
                    out var existingEngagement))
            {
                _dbContext.MessageEngagements.Add(incoming);
                continue;
            }

            if (existingEngagement.State == MessageEngagementState.Pending)
            {
                existingEngagement.State = incoming.State;
                existingEngagement.EvaluatedAtUtc = incoming.EvaluatedAtUtc;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
