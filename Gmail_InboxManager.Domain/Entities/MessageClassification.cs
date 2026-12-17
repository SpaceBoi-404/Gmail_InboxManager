namespace Gmail_InboxManager.Domain.Entities
{
    public enum MessageClassificationCategory
    {
        SPAM,
        PHISHING,
        ADVERTISEMENT,
        OTP
    }

    public enum MessageReviewStatus
    {
        Pending,    // User has not yet reviewed the classification
        Confirmed,  // User has confirmed the classification
        Dismissed   // User has dismissed the classification
    }

    // Record is not created for messages that do not require any additional attention
    public class MessageClassification
    {
        public Guid TrackedGmailMessageId { get; set; }

        public MessageClassificationCategory Category { get; set; }

        public decimal Confidence { get; set; }

        public DateTimeOffset ClassifiedAtUtc { get; set; } // When the message was classified

        public MessageReviewStatus ReviewStatus { get; set; } = MessageReviewStatus.Pending;

        public DateTimeOffset? ReviewedAtUtc { get; set; } // When the user reviewed the classification

        public TrackedGmailMessage TrackedGmailMessage { get; set; } = null!;
    }
}