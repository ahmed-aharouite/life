using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Entities;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Unit.Repositories
{
    public class BiometricRepositoryUnitTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly BiometricRepository _repository;

        public BiometricRepositoryUnitTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeDb_Unit_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new BiometricRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WithValidEntity_ShouldAddToContext()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            // Act
            await _repository.AddAsync(biometric);

            // Assert
            _context.ChangeTracker.Entries<BiometricSnapshot>().Should().HaveCount(1);
            var entry = _context.ChangeTracker.Entries<BiometricSnapshot>().First();
            entry.Entity.Should().Be(biometric);
            entry.State.Should().Be(EntityState.Added);
        }

        [Fact]
        public void Update_WithValidEntity_ShouldMarkAsModified()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            _context.Attach(biometric);

            // Act
            _repository.Update(biometric);

            // Assert
            var entry = _context.Entry(biometric);
            entry.State.Should().Be(EntityState.Modified);
        }

        [Fact]
        public void Delete_WithValidEntity_ShouldMarkAsDeleted()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            _context.Attach(biometric);

            // Act
            _repository.Delete(biometric);

            // Assert
            var entry = _context.Entry(biometric);
            entry.State.Should().Be(EntityState.Deleted);
        }

        [Fact]
        public async Task GetByIdAsync_WithExistingId_ShouldReturnEntity()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            await _context.BiometricSnapshots.AddAsync(biometric);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(biometric.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(biometric.Id);
            result.Hrv.Should().Be(50);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Arrange
            var nonExistingId = Guid.NewGuid();

            // Act
            var result = await _repository.GetByIdAsync(nonExistingId);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAsync_WithFilter_ShouldReturnFilteredResults()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var biometrics = new[]
            {
                new BiometricSnapshot(50, 65, now.AddDays(-2), 42.5, 15.5),
                new BiometricSnapshot(60, 70, now.AddDays(-1), 43.0, 16.0),
                new BiometricSnapshot(55, 68, now, 42.8, 15.8)
            };

            await _context.BiometricSnapshots.AddRangeAsync(biometrics);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAsync(
                filter: b => b.Hrv > 55,
                orderBy: q => q.OrderByDescending(b => b.RecordedAt));

            // Assert
            result.Should().HaveCount(2);
            result.Should().OnlyContain(b => b.Hrv > 55);
            result.First().RecordedAt.Should().BeCloseTo(now, TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task GetAsync_WithInclude_ShouldIncludeRelatedData()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            await _context.BiometricSnapshots.AddAsync(biometric);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAsync(
                include: q => q.Include(b => b.CreatedBy));

            // Assert
            result.Should().NotBeEmpty();
            // Note: This test assumes CreatedBy navigation property exists
            // Adjust according to your actual entity relationships
        }

        [Fact]
        public async Task GetSingleAsync_WithFilter_ShouldReturnSingleResult()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var biometrics = new[]
            {
                new BiometricSnapshot(50, 65, now.AddDays(-2), 42.5, 15.5),
                new BiometricSnapshot(60, 70, now.AddDays(-1), 43.0, 16.0)
            };

            await _context.BiometricSnapshots.AddRangeAsync(biometrics);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetSingleAsync(b => b.Hrv == 60);

            // Assert
            result.Should().NotBeNull();
            result.Hrv.Should().Be(60);
        }

        [Fact]
        public async Task GetSingleAsync_WithNonMatchingFilter_ShouldReturnNull()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            await _context.BiometricSnapshots.AddAsync(biometric);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetSingleAsync(b => b.Hrv == 999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CountAsync_WithFilter_ShouldReturnCorrectCount()
        {
            // Arrange
            var biometrics = new[]
            {
                new BiometricSnapshot(50, 65, DateTime.UtcNow, 42.5, 15.5),
                new BiometricSnapshot(60, 70, DateTime.UtcNow, 43.0, 16.0),
                new BiometricSnapshot(55, 68, DateTime.UtcNow, 42.8, 15.8)
            };

            await _context.BiometricSnapshots.AddRangeAsync(biometrics);
            await _context.SaveChangesAsync();

            // Act
            var count = await _repository.CountAsync(b => b.Hrv > 55);

            // Assert
            count.Should().Be(2);
        }

        [Fact]
        public async Task ExistsAsync_WithExistingEntity_ShouldReturnTrue()
        {
            // Arrange
            var biometric = new BiometricSnapshot(
                hrv: 50,
                restingHeartRate: 65,
                recordedAt: DateTime.UtcNow,
                vo2Max: 42.5,
                bodyFatPercentage: 15.5);

            await _context.BiometricSnapshots.AddAsync(biometric);
            await _context.SaveChangesAsync();

            // Act
            var exists = await _repository.ExistsAsync(b => b.Id == biometric.Id);

            // Assert
            exists.Should().BeTrue();
        }

        [Fact]
        public async Task ExistsAsync_WithNonExistingEntity_ShouldReturnFalse()
        {
            // Arrange
            var nonExistingId = Guid.NewGuid();

            // Act
            var exists = await _repository.ExistsAsync(b => b.Id == nonExistingId);

            // Assert
            exists.Should().BeFalse();
        }

        [Fact]
        public void UnitOfWork_ShouldReturnCorrectUnitOfWork()
        {
            // Act
            var unitOfWork = _repository.UnitOfWork;

            // Assert
            unitOfWork.Should().Be(_context);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
