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
            // Ensure collections are initialized
            ChangeTracker.LazyLoadingEnabled = false;
        }

        // Biometric data
        public DbSet<BiometricSnapshot> BiometricSnapshots { get; set; } = null!;
        
        // Sleep data
        public DbSet<SleepArchitecture> SleepArchitectures { get; set; } = null!;
        
        // Professional data
        public DbSet<DeepWorkSession> DeepWorkSessions { get; set; } = null!;
        
        // Psychology data
        public DbSet<CbtJournalEntry> CbtJournalEntries { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure BiometricSnapshot
            modelBuilder.Entity<BiometricSnapshot>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Hrv).IsRequired();
                entity.Property(e => e.RestingHeartRate).IsRequired();
                entity.Property(e => e.Vo2Max);
                entity.Property(e => e.BodyFatPercentage);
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
                entity.Property(e => e.Distortion).IsRequired();
                entity.Property(e => e.RationalResponse).IsRequired().HasMaxLength(1000);
                
                // Configure MoodBefore as an owned entity (Value Object)
                entity.OwnsOne(e => e.MoodBefore, owned =>
                {
                    owned.Property(c => c.Valence).HasColumnName("MoodBefore_Valence");
                    owned.Property(c => c.Arousal).HasColumnName("MoodBefore_Arousal");
                });
                
                // Configure MoodAfter as an owned entity (Value Object)
                entity.OwnsOne(e => e.MoodAfter, owned =>
                {
                    owned.Property(c => c.Valence).HasColumnName("MoodAfter_Valence");
                    owned.Property(c => c.Arousal).HasColumnName("MoodAfter_Arousal");
                });
                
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
