namespace Gmail_InboxManager.Domain.Entities
{
    public class GmailAccount
    {
        public Guid Id { get; set; }
        public string GoogleSubjectId { get; set; } = string.Empty;
        public string GmailAddress { get; set; } = string.Empty;
        public string? LastHistoryId { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LastSyncedAtUtc { get; set; }
    }
}
