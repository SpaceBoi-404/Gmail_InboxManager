using System.Security.Cryptography.X509Certificates;

namespace Gmail_InboxManager.Domain.Entities
{
    public enum ScheduledCleanupStatus
    {
        Pending,
        MovedToTrash,
        AlreadyGone,
        Failed,
        Cancelled
    }
    public class ScheduledCleanup
    {
        public Guid GmailAccountId { get; set; }
        public string GmailMessageId { get; set; } = string.Empty;
        public DateTimeOffset ScheduledAtUtc { get; set; }
        public DateTimeOffset ExecuteAfterUtc { get; set; }
        public DateTimeOffset? CompletedAtUtc { get; set; }
        public ScheduledCleanupStatus Status { get; set; } = ScheduledCleanupStatus.Pending;
        public GmailAccount GmailAccount { get; set; } = null!;
    }
}
