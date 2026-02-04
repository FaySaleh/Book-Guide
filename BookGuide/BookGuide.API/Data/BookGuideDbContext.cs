using BookGuide.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookGuide.API.Data
{
    public class BookGuideDbContext : DbContext
    {
        public BookGuideDbContext(DbContextOptions<BookGuideDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserBook> UserBooks => Set<UserBook>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Notification>(e =>
            {
                e.Property(x => x.Title).HasMaxLength(240).IsRequired();
                e.Property(x => x.Message).HasMaxLength(600).IsRequired();
                e.Property(x => x.Type).HasMaxLength(100).IsRequired();
                e.Property(x => x.IsRead).HasDefaultValue(false);
                e.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasOne(x => x.User)
                 .WithMany()
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.UserBook)
                 .WithMany()
                 .HasForeignKey(x => x.UserBookId)
                 .OnDelete(DeleteBehavior.SetNull);
                e.HasIndex(x => new { x.UserId, x.IsRead });
                e.HasIndex(x => new { x.UserId, x.CreatedAt });
            });
        }
    }
}
