using Life.Domain.Interfaces;
using Life.Domain.Physiology;
using Life.Domain.Professional;
using Life.Domain.Psychology;
using Microsoft.EntityFrameworkCore;

namespace Life.Infrastructure.Data
{
    public class LifeDbContext : DbContext, IUnitOfWork
    {
        public LifeDbContext(DbContextOptions<LifeDbContext> options) : base(options)
        {
        }

        // Biometric data
        public DbSet<BiometricSnapshot> BiometricSnapshots { get; set; }
        
        // Sleep data
        public DbSet<SleepArchitecture> SleepArchitectures { get; set; }
        
        // Professional data
        public DbSet<DeepWorkSession> DeepWorkSessions { get; set; }
        
        // Psychology data
        public DbSet<CbtJournalEntry> CbtJournalEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure BiometricSnapshot
            modelBuilder.Entity<BiometricSnapshot>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Hrv).IsRequired();
                entity.Property(e => e.RestingHeartRate).IsRequired();
                entity.Property(e => e.Vo2Max).IsRequired();
                entity.Property(e => e.BodyFatPercentage).IsRequired();
                entity.Property(e => e.RecordedAt).IsRequired();
            });

            // Configure SleepArchitecture
            modelBuilder.Entity<SleepArchitecture>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BedTime).IsRequired();
                entity.Property(e => e.WakeTime).IsRequired();
                entity.Property(e => e.DeepSleepDuration).IsRequired();
                entity.Property(e => e.RemSleepDuration).IsRequired();
                entity.Property(e => e.LightSleepDuration).IsRequired();
                entity.Property(e => e.AwakeDuration).IsRequired();
            });

            // Configure DeepWorkSession
            modelBuilder.Entity<DeepWorkSession>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ChallengeLevel).IsRequired();
                entity.Property(e => e.SkillLevel).IsRequired();
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.StartTime).IsRequired();
                entity.Property(e => e.EndTime);
            });

            // Configure CbtJournalEntry
            modelBuilder.Entity<CbtJournalEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Trigger).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.AutomaticThought).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.RationalResponse).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt);
            });
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
    }
}
