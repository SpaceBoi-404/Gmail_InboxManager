namespace Gmail_InboxManager.Application.Abstractions;

public interface IInboxSyncService
{
    Task InitializeAsync(
        Guid accountId,
        int maxMessages,
        int lookbackDays,
        CancellationToken cancellationToken = default);
}
