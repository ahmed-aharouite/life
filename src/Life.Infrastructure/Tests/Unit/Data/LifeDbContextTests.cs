using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Physiology;
using Life.Domain.Interfaces;
using Life.Domain.Professional;
using Life.Domain.Psychology;
using Life.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Unit.Data
{
    public class LifeDbContextTests : IDisposable
    {
        private readonly LifeDbContext _context;

        public LifeDbContextTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
        }

        [Fact]
        public void LifeDbContext_ImplementsIUnitOfWork()
        {
            // Act & Assert
            _context.Should().BeAssignableTo<IUnitOfWork>();
        }

        [Fact]
        public void LifeDbContext_HasBiometricSnapshotsDbSet()
        {
            // Act & Assert
            _context.BiometricSnapshots.Should().NotBeNull();
            _context.BiometricSnapshots.Should().BeAssignableTo<DbSet<BiometricSnapshot>>();
        }

        [Fact]
        public void LifeDbContext_HasSleepArchitecturesDbSet()
        {
            // Act & Assert
            _context.SleepArchitectures.Should().NotBeNull();
            _context.SleepArchitectures.Should().BeAssignableTo<DbSet<SleepArchitecture>>();
        }

        [Fact]
        public void LifeDbContext_HasDeepWorkSessionsDbSet()
        {
            // Act & Assert
            _context.DeepWorkSessions.Should().NotBeNull();
            _context.DeepWorkSessions.Should().BeAssignableTo<DbSet<DeepWorkSession>>();
        }

        [Fact]
        public void LifeDbContext_HasCbtJournalEntriesDbSet()
        {
            // Act & Assert
            _context.CbtJournalEntries.Should().NotBeNull();
            _context.CbtJournalEntries.Should().BeAssignableTo<DbSet<CbtJournalEntry>>();
        }

        [Fact]
        public async Task SaveChangesAsync_WhenCalled_SavesChanges()
        {
            // Arrange
            var biometric = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            _context.BiometricSnapshots.Add(biometric);

            // Act
            var result = await _context.SaveChangesAsync();

            // Assert
            result.Should().Be(1);
            
            // Verify the entity was saved
            var saved = await _context.BiometricSnapshots.FirstOrDefaultAsync();
            saved.Should().NotBeNull();
            saved.Hrv.Should().Be(50);
        }

        [Fact]
        public async Task SaveChangesAsync_WithNoChanges_ReturnsZero()
        {
            // Act
            var result = await _context.SaveChangesAsync();

            // Assert
            result.Should().Be(0);
        }

        [Fact]
        public async Task SaveChangesAsync_WithMultipleChanges_ReturnsCorrectCount()
        {
            // Arrange
            var biometric1 = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            var biometric2 = new BiometricSnapshot(55, 70, DateTime.UtcNow.AddMinutes(5));
            
            _context.BiometricSnapshots.AddRange(biometric1, biometric2);

            // Act
            var result = await _context.SaveChangesAsync();

            // Assert
            result.Should().Be(2);
            
            // Verify entities were saved
            var savedCount = await _context.BiometricSnapshots.CountAsync();
            savedCount.Should().Be(2);
        }

        [Fact]
        public async Task CanAddAndRetrieveBiometricSnapshot()
        {
            // Arrange
            var biometric = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            
            // Act
            _context.BiometricSnapshots.Add(biometric);
            await _context.SaveChangesAsync();
            
            var retrieved = await _context.BiometricSnapshots.FindAsync(biometric.Id);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.Id.Should().Be(biometric.Id);
            retrieved.Hrv.Should().Be(50);
            retrieved.RestingHeartRate.Should().Be(65);
            retrieved.Vo2Max.Should().BeNull();
            retrieved.BodyFatPercentage.Should().BeNull();
        }

        [Fact]
        public async Task CanAddAndRetrieveSleepArchitecture()
        {
            // Arrange
            var bedTime = DateTime.Today.AddHours(22);
            var wakeTime = DateTime.Today.AddDays(1).AddHours(6);
            // Total sleep duration must equal time in bed (8 hours)
            var sleep = new SleepArchitecture(bedTime, wakeTime, TimeSpan.FromHours(2), TimeSpan.FromHours(2.5), TimeSpan.FromHours(3.5), TimeSpan.Zero);
            
            // Act
            _context.SleepArchitectures.Add(sleep);
            await _context.SaveChangesAsync();
            
            var retrieved = await _context.SleepArchitectures.FindAsync(sleep.Id);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.Id.Should().Be(sleep.Id);
            retrieved.BedTime.Should().Be(bedTime);
            retrieved.WakeTime.Should().Be(wakeTime);
        }

        [Fact]
        public async Task CanAddAndRetrieveDeepWorkSession()
        {
            // Arrange
            var session = new DeepWorkSession(7, 6, "Working on complex algorithm");
            
            // Act
            _context.DeepWorkSessions.Add(session);
            await _context.SaveChangesAsync();
            
            var retrieved = await _context.DeepWorkSessions.FindAsync(session.Id);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.Id.Should().Be(session.Id);
            retrieved.ChallengeLevel.Should().Be(7);
            retrieved.SkillLevel.Should().Be(6);
            retrieved.Description.Should().Be("Working on complex algorithm");
        }

        [Fact]
        public async Task CanAddAndRetrieveCbtJournalEntry()
        {
            // Arrange
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);
            var entry = new CbtJournalEntry("Trigger", "Thought", CognitiveDistortion.Catastrophizing, "Response", moodBefore);
            
            // Act
            _context.CbtJournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            
            var retrieved = await _context.CbtJournalEntries.FindAsync(entry.Id);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.Id.Should().Be(entry.Id);
            retrieved.Trigger.Should().Be("Trigger");
            retrieved.AutomaticThought.Should().Be("Thought");
            retrieved.Distortion.Should().Be(CognitiveDistortion.Catastrophizing);
        }

        [Fact]
        public void LifeDbContext_CanBeDisposed()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;
            
            var context = new LifeDbContext(options);

            // Act & Assert
            Action disposeAction = () => context.Dispose();
            disposeAction.Should().NotThrow();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
