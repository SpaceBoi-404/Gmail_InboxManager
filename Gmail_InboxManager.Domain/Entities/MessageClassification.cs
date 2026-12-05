namespace Gmail_InboxManager.Domain.Entities
{
    public enum MessageClassificationCategory
    {
        Unspecified,
        Otp,        // One-Time Password
        Phishing,
        Scam
    }

    public enum MessageReviewStatus
    {
        NotRequired,
        Pending,    // User has not yet reviewed the classification
        Confirmed,  // User has confirmed the classification
        Dismissed   // User has dismissed the classification
    }

    // Record is not created for messages that do not require any additional attention
    public class MessageClassification
    {
        public Guid GmailAccountId { get; set; }

        public string GmailMessageId { get; set; } = string.Empty;

        public MessageClassificationCategory Category { get; set; }

        public decimal Confidence { get; set; }

        public string? ReasonCode { get; set; } // Why the message was classified in this category

        public DateTimeOffset ClassifiedAtUtc { get; set; } // When the message was classified

        public MessageReviewStatus ReviewStatus { get; set; } = MessageReviewStatus.Pending;

        public DateTimeOffset? ReviewedAtUtc { get; set; } // When the user reviewed the classification

        public GmailAccount GmailAccount { get; set; } = null!;
    }
}