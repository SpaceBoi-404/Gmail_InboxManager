namespace Gmail_InboxManager.Domain.Entities;

public enum MessageEngagementState
{
    Pending,    // Message is still within the 10-day evaluation period.
    Read,       // Message was read within the evaluation period.
    Ignored,    // Message was still unread after the evaluation period.
    Removed     // Message was removed from the inbox (e.g., moved to trash or deleted) before it could be evaluated.
}

public class MessageEngagement
{
    public Guid GmailAccountId { get; set; }

    public string GmailMessageId { get; set; } = string.Empty;

    public string SenderAddress { get; set; } = string.Empty;

    public DateTimeOffset ReceivedAtUtc { get; set; } // The received time reported by Gmail.

    public DateTimeOffset EvaluateAfterUtc { get; set; } // When is the evaluation period ending

    public DateTimeOffset? ReadAtUtc { get; set; } // When the sync first observes that Gmail’s UNREAD label is gone.

    public MessageEngagementState State { get; set; } = MessageEngagementState.Pending;

    public DateTimeOffset? EvaluatedAtUtc { get; set; } // When the message was actually Evaluated
    public GmailAccount GmailAccount { get; set; } = null!;
}
