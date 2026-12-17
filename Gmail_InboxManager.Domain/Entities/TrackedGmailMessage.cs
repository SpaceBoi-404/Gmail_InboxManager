namespace Gmail_InboxManager.Domain.Entities
{
    public class TrackedGmailMessage
    {
        public Guid Id { get; set; }
        public Guid GmailAccountId { get; set; }
        public string GmailMessageId { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public DateTimeOffset ReceivedAtUtc { get; set; }
        public GmailAccount GmailAccount { get; set; } = null!;
    }
}
