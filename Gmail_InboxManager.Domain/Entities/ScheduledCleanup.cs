using System.Security.Cryptography.X509Certificates;

namespace Gmail_InboxManager.Domain.Entities
{
    public enum ScheduledCleanupStatus
    {
        Pending,        // waiting for ExecuteAfterUtc or a retry
        MovedToTrash,   // the app moved it successfully
        AlreadyGone,    // Gmail says the message no longer exists
        Failed,         // retries were exhausted; keep it distinct from temporary errors
        Cancelled       // the user cancelled the scheduled action
    }
    public class ScheduledCleanup
    {
        public Guid TrackedGmailMessageId { get; set; }
        public DateTimeOffset ScheduledAtUtc { get; set; }
        public DateTimeOffset ExecuteAfterUtc { get; set; }
        public DateTimeOffset? CompletedAtUtc { get; set; }
        public ScheduledCleanupStatus Status { get; set; } = ScheduledCleanupStatus.Pending;
        public TrackedGmailMessage TrackedGmailMessage { get; set; } = null!;
    }
}
