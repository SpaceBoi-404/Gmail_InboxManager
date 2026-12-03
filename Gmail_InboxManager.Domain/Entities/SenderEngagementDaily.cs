namespace Gmail_InboxManager.Domain.Entities
{
    public class SenderEngagementDaily
    {
        public Guid GmailAccountId { get; set; }
        public string SenderEmailAddress { get; set; } = string.Empty;
        public DateOnly ReceivedDay { get; set; } // Date the messages were received, not the date they were evaluated.
        public int EvaluatedMessagesCount { get; set; } // Messages whose 10-day evaluation completed and that were still available.
        public int MessagesIgnoredCount { get; set; } // Messages still carrying Gmail's UNREAD label after the evaluation.
        public GmailAccount GmailAccount { get; set; } = null!;
    }
}
