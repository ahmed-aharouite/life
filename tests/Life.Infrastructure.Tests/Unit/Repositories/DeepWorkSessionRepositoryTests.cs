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
    public class DeepWorkSessionRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly DeepWorkSessionRepository _repository;

        public DeepWorkSessionRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new DeepWorkSessionRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var session = new DeepWorkSession(
                challengeLevel: 7,
                skillLevel: 6,
                description: "Test session");

            // Act
            await _repository.AddAsync(session);
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.DeepWorkSessions.FindAsync(session.Id);
            result.Should().NotBeNull();
            result.Description.Should().Be("Test session");
        }

        [Fact]
        public async Task GetIncompleteSessionsAsync_WhenCalled_ReturnsOnlyIncompleteSessions()
        {
            // Arrange
            var sessions = new[]
            {
                new DeepWorkSession(7, 6, "Complete") { EndTime = DateTime.UtcNow },
                new DeepWorkSession(8, 7, "Incomplete")
            };

            await _context.DeepWorkSessions.AddRangeAsync(sessions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetIncompleteSessionsAsync();

            // Assert
            result.Should().Contain(s => s.Description == "Incomplete");
            result.Should().NotContain(s => s.Description == "Complete");
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
