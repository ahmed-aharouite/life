using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Entities;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Unit.Repositories
{
    public class SleepArchitectureRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly SleepArchitectureRepository _repository;

        public SleepArchitectureRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new SleepArchitectureRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var sleep = new SleepArchitecture(
                bedTime: DateTime.UtcNow,
                wakeTime: DateTime.UtcNow.AddHours(8),
                deepSleep: TimeSpan.FromHours(2),
                remSleep: TimeSpan.FromHours(1.5),
                lightSleep: TimeSpan.FromHours(4),
                awakeDuration: TimeSpan.FromMinutes(30));

            // Act
            await _repository.AddAsync(sleep);
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.SleepArchitectures.FindAsync(sleep.Id);
            result.Should().NotBeNull();
            result.TotalSleep.Should().Be(TimeSpan.FromHours(7.5));
        }

        [Fact]
        public async Task GetByDateRangeAsync_WhenCalled_ReturnsFilteredResults()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var sleeps = new[]
            {
                new SleepArchitecture(now.AddDays(-2), now.AddDays(-1).AddHours(8), 
                    TimeSpan.FromHours(2), TimeSpan.FromHours(1.5), TimeSpan.FromHours(4), TimeSpan.FromMinutes(30)),
                new SleepArchitecture(now.AddDays(-1), now.AddHours(8), 
                    TimeSpan.FromHours(2.5), TimeSpan.FromHours(1.8), TimeSpan.FromHours(3.5), TimeSpan.FromMinutes(20))
            };

            await _context.SleepArchitectures.AddRangeAsync(sleeps);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByDateRangeAsync(now.AddDays(-1), now.AddDays(1));

            // Assert
            result.Should().HaveCount(1);
            result[0].BedTime.Should().BeAfter(now.AddDays(-1));
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
