namespace Gmail_InboxManager.Application.Models
{
    public enum GmailMessageChangeType
    {
        Added,
        Deleted,
        LabelsAdded,
        LabelsRemoved
    }
    public sealed record GmailMessageChange(
        string MessageId,
        GmailMessageChangeType Type,
        IReadOnlyList<string> LabelIds);
}
