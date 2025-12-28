using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Entities;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Integration.Repositories
{
    public class BiometricRepositoryIntegrationTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly BiometricRepository _repository;

        public BiometricRepositoryIntegrationTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeDb_Integration_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new BiometricRepository(_context);
            
            _context.Database.EnsureCreated();
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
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
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.BiometricSnapshots.FindAsync(biometric.Id);
            result.Should().NotBeNull();
            result.Hrv.Should().Be(50);
        }

        [Fact]
        public async Task GetWithFilter_ShouldReturnFilteredResults()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var biometrics = new[]
            {
                new BiometricSnapshot(50, 65, now.AddDays(-1), 42.5, 15.5),
                new BiometricSnapshot(55, 70, now, 43.0, 16.0)
            };

            await _context.BiometricSnapshots.AddRangeAsync(biometrics);
            await _context.SaveChangesAsync();

            // Act
            var results = await _repository.GetAsync(
                filter: b => b.Hrv > 50,
                orderBy: q => q.OrderBy(b => b.RecordedAt));

            // Assert
            results.Should().HaveCount(1);
            results.First().Hrv.Should().Be(55);
        }

        [Fact]
        public async Task UpdateAsync_WhenCalled_UpdatesEntity()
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
            biometric.UpdateHrv(60);
            _repository.Update(biometric);
            await _context.SaveChangesAsync();

            // Assert
            var updated = await _context.BiometricSnapshots.FindAsync(biometric.Id);
            updated.Hrv.Should().Be(60);
        }

        [Fact]
        public async Task DeleteAsync_WhenCalled_RemovesEntity()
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
            _repository.Delete(biometric);
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.BiometricSnapshots.FindAsync(biometric.Id);
            result.Should().BeNull();
        }

        public void Dispose()
        {
            _context?.Database.EnsureDeleted();
            _context?.Dispose();
        }
    }
}
