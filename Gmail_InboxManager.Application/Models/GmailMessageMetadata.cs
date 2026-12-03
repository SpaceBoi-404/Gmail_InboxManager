namespace Gmail_InboxManager.Application.Models
{
    public record GmailMessageMetadata(
        string Id,
        string SenderAddress,
        DateTimeOffset ReceivedAtUtc,
        IReadOnlyList<string> LabelIds);
}
