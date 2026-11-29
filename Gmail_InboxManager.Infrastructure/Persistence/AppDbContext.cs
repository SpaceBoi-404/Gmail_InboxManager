using Gmail_InboxManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<GmailAccount> GmailAccounts => Set<GmailAccount>();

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
        }
    }
}
