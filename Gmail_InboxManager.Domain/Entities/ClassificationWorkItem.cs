namespace Gmail_InboxManager.Domain.Entities
{
    public enum ClassificationWorkStatus
    {
        Pending,
        Completed,
        Skipped, // no longer in Inbox, deleted, etc.
        Failed   // terminal failure after retries
    }
    public class ClassificationWorkItem
    {
        public Guid TrackedGmailMessageId { get; set; } // PK and FK
        public ClassificationWorkStatus Status { get; set; } = ClassificationWorkStatus.Pending;
        public int AttemptCount { get; set; }
        public DateTimeOffset NextAttemptAtUtc { get; set; }
        public DateTimeOffset? FinishedAtUtc { get; set; }
        public string? LastErrorCode { get; set; }

        public TrackedGmailMessage TrackedGmailMessage { get; set; } = null!;
    }
}
