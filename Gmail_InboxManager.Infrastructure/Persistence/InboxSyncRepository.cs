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
                message.GmailAccountId == accountId &&
                messageIds.Contains(message.GmailMessageId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MessageEngagement>> GetMessageEngagementsAsync(
    Guid accountId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.MessageEngagements
            .AsNoTracking()
            .Where(message =>message.GmailAccountId == accountId).ToListAsync(cancellationToken);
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

        if (messageEngagements.Any(message => message.GmailAccountId != accountId))
        {
            throw new ArgumentException(
                "Nie wszystkie MessageEngagement należą do zsynchronizowanego konta.",
                nameof(messageEngagements));
        }

        if (messageEngagements
            .Select(message => message.GmailMessageId)
            .Distinct(StringComparer.Ordinal)
            .Count() != messageEngagements.Count)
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

        var messageIds = messageEngagements
            .Select(message => message.GmailMessageId)
            .ToArray();

        var existingMessages = messageIds.Length == 0
            ? new Dictionary<string, MessageEngagement>(StringComparer.Ordinal)
            : await _dbContext.MessageEngagements
                .Where(message =>
                    message.GmailAccountId == accountId &&
                    messageIds.Contains(message.GmailMessageId))
                .ToDictionaryAsync(
                    message => message.GmailMessageId,
                    StringComparer.Ordinal,
                    cancellationToken);

        foreach (var incoming in messageEngagements)
        {
            if (!existingMessages.TryGetValue(incoming.GmailMessageId, out var existing))
            {
                _dbContext.MessageEngagements.Add(incoming);
                continue;
            }

            existing.SenderAddress = incoming.SenderAddress;
            existing.ReceivedAtUtc = incoming.ReceivedAtUtc;
            existing.EvaluateAfterUtc = incoming.EvaluateAfterUtc;
            existing.ReadAtUtc = incoming.ReadAtUtc;
            existing.State = incoming.State;
            existing.EvaluatedAtUtc = incoming.EvaluatedAtUtc;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
