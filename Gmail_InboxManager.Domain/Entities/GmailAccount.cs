namespace Gmail_InboxManager.Domain.Entities
{
    public class GmailAccount
    {
        public Guid Id { get; set; }
        public string GoogleSubjectId { get; set; } = string.Empty;
        public string GmailAddress { get; set; } = string.Empty;
        public string? LastHistoryId { get; set; } // Used to track the last processed history ID for this account, allowing incremental sync of Gmail changes.
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LastSyncedAtUtc { get; set; }
    }
}
