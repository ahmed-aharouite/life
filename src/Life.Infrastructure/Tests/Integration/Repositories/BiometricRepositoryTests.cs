using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Physiology;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Integration.Repositories
{
    public class BiometricRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly BiometricRepository _repository;

        public BiometricRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new BiometricRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var snapshot = new BiometricSnapshot(50, 65, DateTime.UtcNow, 42.5, 15.5);

            // Act
            await _repository.AddAsync(snapshot);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var savedSnapshot = await _context.BiometricSnapshots.FirstOrDefaultAsync();
            savedSnapshot.Should().NotBeNull();
            savedSnapshot.Hrv.Should().Be(50);
            savedSnapshot.RestingHeartRate.Should().Be(65);
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity()
        {
            // Arrange
            var snapshot = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            _context.BiometricSnapshots.Add(snapshot);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(snapshot.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(snapshot.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityNotExists_ReturnsNull()
        {
            // Act
            var result = await _repository.GetByIdAsync(Guid.NewGuid());

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Update_WhenCalled_UpdatesEntity()
        {
            // Arrange
            var snapshot = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            _context.BiometricSnapshots.Add(snapshot);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            snapshot.UpdateHrv(60);
            _repository.Update(snapshot);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var updated = await _context.BiometricSnapshots.FindAsync(snapshot.Id);
            updated?.Hrv.Should().Be(60);
        }

        [Fact]
        public async Task Delete_WhenCalled_RemovesEntity()
        {
            // Arrange
            var snapshot = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            _context.BiometricSnapshots.Add(snapshot);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(snapshot);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var deleted = await _context.BiometricSnapshots.FindAsync(snapshot.Id);
            deleted.Should().BeNull();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
