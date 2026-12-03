namespace Gmail_InboxManager.Application.Models
{
    public sealed record GmailMessageMetadataBatch(
        IReadOnlyList<GmailMessageMetadata> Messages,
        IReadOnlySet<string> UnavailableMessageIds);
}
