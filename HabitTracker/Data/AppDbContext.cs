using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Habit> Habits { get; set; }
        public DbSet<CheckIn> CheckIns { get; set; }
        public DbSet<Reward> Rewards { get; set; }
        public DbSet<Redemption> Redemptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Category>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(40).IsRequired();
                e.Property(x => x.Color).HasMaxLength(7);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Habit>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.Property(x => x.Description).HasMaxLength(300);
                e.HasOne(x => x.Category).WithMany(c => c.Habits).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.User).WithMany(u => u.Habits).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CheckIn>(e =>
            {
                e.HasIndex(x => new { x.HabitId, x.Date }).IsUnique();
                e.HasOne(x => x.Habit).WithMany(h => h.CheckIns).HasForeignKey(x => x.HabitId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Reward>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.HasOne(x => x.User).WithMany(u => u.Rewards).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Redemption>(e =>
            {
                e.Property(x => x.RewardName).HasMaxLength(80);
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
