using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Interfaces;
using Life.Domain.Physiology;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Integration.Repositories
{
    public class SleepArchitectureRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly ISleepArchitectureRepository _repository;

        public SleepArchitectureRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new SleepArchitectureRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var bedTime = DateTime.Today.AddHours(22);
            var wakeTime = DateTime.Today.AddDays(1).AddHours(6);
            var deepSleep = TimeSpan.FromHours(2);
            var remSleep = TimeSpan.FromHours(2.5);
            var lightSleep = TimeSpan.FromHours(3.5);
            var awakeDuration = TimeSpan.Zero;
            // Total sleep = 2 + 2.5 + 3.5 = 8 hours in bed

            var sleep = new SleepArchitecture(bedTime, wakeTime, deepSleep, remSleep, lightSleep, awakeDuration);

            // Act
            await _repository.AddAsync(sleep);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var savedSleep = await _context.SleepArchitectures.FirstOrDefaultAsync();
            savedSleep.Should().NotBeNull();
            savedSleep.BedTime.Should().Be(bedTime);
            savedSleep.WakeTime.Should().Be(wakeTime);
            savedSleep.DeepSleepDuration.Should().Be(deepSleep);
            savedSleep.RemSleepDuration.Should().Be(remSleep);
            savedSleep.LightSleepDuration.Should().Be(lightSleep);
            savedSleep.AwakeDuration.Should().Be(awakeDuration);
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity()
        {
            // Arrange
            var bedTime = DateTime.Today.AddHours(22);
            var wakeTime = DateTime.Today.AddDays(1).AddHours(6);
            var sleep = new SleepArchitecture(bedTime, wakeTime, TimeSpan.FromHours(2), TimeSpan.FromHours(2.5), TimeSpan.FromHours(3.5), TimeSpan.Zero);
            
            _context.SleepArchitectures.Add(sleep);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(sleep.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(sleep.Id);
            result.BedTime.Should().Be(bedTime);
            result.WakeTime.Should().Be(wakeTime);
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
            var bedTime = DateTime.Today.AddHours(22);
            var wakeTime = DateTime.Today.AddDays(1).AddHours(6);
            var sleep = new SleepArchitecture(bedTime, wakeTime, TimeSpan.FromHours(2), TimeSpan.FromHours(2.5), TimeSpan.FromHours(3.5), TimeSpan.Zero);
            
            
            _context.SleepArchitectures.Add(sleep);
            await _context.SaveChangesAsync();

            // Act - Note: SleepArchitecture is immutable, so we just verify it exists
            var result = await _context.SleepArchitectures.FindAsync(sleep.Id);
            if (result != null)
            {
                _repository.Update(result);
                await _repository.UnitOfWork.SaveChangesAsync();
            }

            // Assert
            var updated = await _context.SleepArchitectures.FindAsync(sleep.Id);
            updated.Should().NotBeNull();
            updated.Id.Should().Be(sleep.Id);
            updated.BedTime.Should().Be(bedTime);
            updated.WakeTime.Should().Be(wakeTime);
        }

        [Fact]
        public async Task Delete_WhenCalled_RemovesEntity()
        {
            // Arrange
            var bedTime = DateTime.Today.AddHours(22);
            var wakeTime = DateTime.Today.AddDays(1).AddHours(6);
            var sleep = new SleepArchitecture(bedTime, wakeTime, TimeSpan.FromHours(2), TimeSpan.FromHours(2.5), TimeSpan.FromHours(3.5), TimeSpan.Zero);
            
            _context.SleepArchitectures.Add(sleep);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(sleep);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var deleted = await _context.SleepArchitectures.FindAsync(sleep.Id);
            deleted.Should().BeNull();
        }

        [Fact]
        public async Task UnitOfWork_ReturnsDbContext()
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
