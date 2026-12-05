namespace Gmail_InboxManager.Application.Models
{
    public sealed record GmailHistoryBatch(
        string? LatestHistoryId,
        IReadOnlyList<GmailMessageChange> Changes);
}
