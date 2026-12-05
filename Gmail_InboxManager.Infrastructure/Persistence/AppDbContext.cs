using Gmail_InboxManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<GmailAccount> GmailAccounts => Set<GmailAccount>();
        public DbSet<MessageEngagement> MessageEngagements => Set<MessageEngagement>();
        public DbSet<MessageClassification> MessageClassifications => Set<MessageClassification>();
        public DbSet<ScheduledCleanup> ScheduledCleanups => Set<ScheduledCleanup>();
        public DbSet<SenderEngagementDaily> SenderEngagementDailies => Set<SenderEngagementDaily>();
        public DbSet<SenderRule> SenderRules => Set<SenderRule>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GmailAccount>(entity =>
            {
                entity.HasIndex(account => account.GoogleSubjectId).IsUnique();
                entity.Property(account => account.GoogleSubjectId)
                    .HasMaxLength(255)
                    .IsRequired();
                entity.Property(account => account.GmailAddress)
                    .HasMaxLength(320)
                    .IsRequired();
            });
            modelBuilder.Entity<MessageEngagement>(entity =>
            {
                entity.HasKey(m => new { m.GmailAccountId, m.GmailMessageId });
                entity.HasOne(m => m.GmailAccount)
                    .WithMany()
                    .HasForeignKey(m => m.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<MessageClassification>(entity =>
            {
                entity.HasKey(m => new { m.GmailAccountId, m.GmailMessageId });
                entity.HasOne(m => m.GmailAccount)
                    .WithMany()
                    .HasForeignKey(m => m.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(m => m.Confidence).HasPrecision(4, 3);
                entity.Property(m => m.ReasonCode).HasMaxLength(64);

                entity.ToTable(table => table.HasCheckConstraint(
                    "CK_MessageClassification_Confidence",
                    "\"Confidence\" >= 0 AND \"Confidence\" <= 1"));
            });
            modelBuilder.Entity<ScheduledCleanup>(entity =>
            {
                entity.HasKey(s => new { s.GmailAccountId, s.GmailMessageId });
                entity.HasOne(s => s.GmailAccount)
                    .WithMany()
                    .HasForeignKey(s => s.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<SenderEngagementDaily>(entity =>
            {
                entity.HasKey(s => new { s.GmailAccountId, s.SenderEmailAddress, s.ReceivedDay });
                entity.HasOne(s => s.GmailAccount)
                    .WithMany()
                    .HasForeignKey(s => s.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable(table => table.HasCheckConstraint(
                    "CK_SenderEngagementDaily_Counts",
                    "\"EvaluatedMessagesCount\" >= 0 AND " +
                    "\"MessagesIgnoredCount\" >= 0 AND " +
                    "\"MessagesIgnoredCount\" <= \"EvaluatedMessagesCount\""));

                entity.HasIndex(s => new { s.GmailAccountId, s.ReceivedDay });
            });
            modelBuilder.Entity<SenderRule>(entity =>
            {
                entity.HasOne(s => s.GmailAccount)
                    .WithMany()
                    .HasForeignKey(s => s.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
