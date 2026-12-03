namespace Gmail_InboxManager.Application.Models
{
    public record GmailInitialSnapshot(
        string StartHistoryId,
        IReadOnlyList<GmailMessageMetadata> Messages);
}
