namespace Gmail_InboxManager.Domain.Entities
{
    public enum SenderRuleType
    {
        MoveToTrash,        // Move to trash
        ApplyLabel          // Assign a label to the message. Requires DestinationLabelId to be set.
    }
    public enum SenderRuleState
    {
        Suggested,          // Suggested by the system, but not yet accepted by the user.
        Dismissed,          // Dismissed by the user, but not yet deleted.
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
