namespace Gmail_InboxManager.Domain.Entities;

public enum MessageEngagementState
{
    Pending,    // Message is still within the 10-day evaluation period.
    Read,       // Message was read within the evaluation period.
    Ignored     // Message was still unread after the evaluation period.
}

public class MessageEngagement
{
    public Guid TrackedGmailMessageId { get; set; }

    public MessageEngagementState State { get; set; } = MessageEngagementState.Pending;

    public DateTimeOffset? EvaluatedAtUtc { get; set; }

    public TrackedGmailMessage TrackedGmailMessage { get; set; } = null!;
}
