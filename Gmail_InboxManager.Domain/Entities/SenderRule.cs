namespace Gmail_InboxManager.Domain.Entities
{
    public enum SenderRuleType
    {
        Unspecified,
        MoveToTrash,        // Move to trash
        MarkAsRead,         // Mark as read when the message is received.
        ApplyLabel          // Assign a label to the message. Requires DestinationLabelId to be set.
    }
    public enum SenderRuleState
    {
        Suggested,          // Suggested by the system, but not yet accepted by the user.
        Accepted,           // Accepted by the user, but not yet applied to the user's mailbox.
        Dismissed,          // Dismissed by the user, but not yet deleted.
        Disabled,           // Disabled by the user.
        Applied             // Applied to user's mailbox.
    }

    public class SenderRule
    {
        public Guid Id { get; set; }
        public Guid GmailAccountId { get; set; }
        public string SenderEmailAddress { get; set; } = string.Empty;
        public string? GmailFilterId { get; set; } // Only applicable if rule uses gmail filter
        public SenderRuleType Type { get; set; }
        public string? DestinationLabelId { get; set; } // Only applicable for ApplyLabel type.
        public SenderRuleState State { get; set; }
        public GmailAccount GmailAccount { get; set; } = null!;
    }
}
