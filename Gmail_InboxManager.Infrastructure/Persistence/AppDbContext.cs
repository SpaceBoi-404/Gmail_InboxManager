using Gmail_InboxManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<GmailAccount> GmailAccounts => Set<GmailAccount>();
        public DbSet<TrackedGmailMessage> TrackedGmailMessages => Set<TrackedGmailMessage>();
        public DbSet<MessageEngagement> MessageEngagements => Set<MessageEngagement>();
        public DbSet<MessageClassification> MessageClassifications => Set<MessageClassification>();
        public DbSet<ClassificationWorkItem> ClassificationWorkItems => Set<ClassificationWorkItem>();
        public DbSet<ScheduledCleanup> ScheduledCleanups => Set<ScheduledCleanup>();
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

            modelBuilder.Entity<TrackedGmailMessage>(entity =>
            {
                entity.HasKey(message => message.Id);
                entity.HasIndex(message => new { message.GmailAccountId, message.GmailMessageId })
                    .IsUnique();
                entity.Property(message => message.GmailMessageId)
                    .IsRequired();
                entity.Property(message => message.SenderAddress)
                    .HasMaxLength(320)
                    .IsRequired();
                entity.HasOne(m => m.GmailAccount)
                    .WithMany()
                    .HasForeignKey(m => m.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MessageEngagement>(entity =>
            {
                entity.HasKey(m => m.TrackedGmailMessageId);
                entity.HasOne(m => m.TrackedGmailMessage)
                    .WithOne()
                    .HasForeignKey<MessageEngagement>(m => m.TrackedGmailMessageId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<ClassificationWorkItem>(entity =>
            {
                entity.HasKey(c => c.TrackedGmailMessageId);
                entity.HasOne(c => c.TrackedGmailMessage)
                    .WithOne()
                    .HasForeignKey<ClassificationWorkItem>(c => c.TrackedGmailMessageId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(c => new { c.Status, c.NextAttemptAtUtc });
            });
            modelBuilder.Entity<MessageClassification>(entity =>
            {
                entity.HasKey(m => m.TrackedGmailMessageId);
                entity.HasOne(m => m.TrackedGmailMessage)
                    .WithOne()
                    .HasForeignKey<MessageClassification>(m => m.TrackedGmailMessageId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(m => m.Confidence).HasPrecision(4, 3);

                entity.ToTable(table => table.HasCheckConstraint(
                    "CK_MessageClassification_Confidence",
                    "\"Confidence\" >= 0 AND \"Confidence\" <= 1"));
            });
            modelBuilder.Entity<ScheduledCleanup>(entity =>
            {
                entity.HasKey(s => s.TrackedGmailMessageId);
                entity.HasOne(s => s.TrackedGmailMessage)
                    .WithOne()
                    .HasForeignKey<ScheduledCleanup>(s => s.TrackedGmailMessageId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<SenderRule>(entity =>
            {
                entity.Property(rule => rule.SenderEmailAddress)
                    .HasMaxLength(320)
                    .IsRequired();
                entity.HasOne(s => s.GmailAccount)
                    .WithMany()
                    .HasForeignKey(s => s.GmailAccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
