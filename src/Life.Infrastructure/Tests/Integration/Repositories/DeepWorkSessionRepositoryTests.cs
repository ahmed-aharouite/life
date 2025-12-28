using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Interfaces;
using Life.Domain.Professional;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Integration.Repositories
{
    public class DeepWorkSessionRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly IDeepWorkSessionRepository _repository;

        public DeepWorkSessionRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new DeepWorkSessionRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var challengeLevel = 7;
            var skillLevel = 6;
            var description = "Working on complex algorithm";

            var session = new DeepWorkSession(challengeLevel, skillLevel, description);

            // Act
            await _repository.AddAsync(session);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var savedSession = await _context.DeepWorkSessions.FirstOrDefaultAsync();
            savedSession.Should().NotBeNull();
            savedSession!.ChallengeLevel.Should().Be(challengeLevel);
            savedSession.SkillLevel.Should().Be(skillLevel);
            savedSession.Description.Should().Be(description);
            savedSession.IsInProgress.Should().BeTrue();
            savedSession.EndTime.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity()
        {
            // Arrange
            var session = new DeepWorkSession(7, 6, "Working on complex algorithm");
            
            _context.DeepWorkSessions.Add(session);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(session.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(session.Id);
            result.ChallengeLevel.Should().Be(7);
            result.SkillLevel.Should().Be(6);
            result.Description.Should().Be("Working on complex algorithm");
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
            var session = new DeepWorkSession(7, 6, "Working on complex algorithm");
            
            _context.DeepWorkSessions.Add(session);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            session.UpdateChallengeLevel(8);
            session.UpdateSkillLevel(7);
            session.UpdateDescription("Refactoring legacy code");
            
            _repository.Update(session);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var updated = await _context.DeepWorkSessions.FindAsync(session.Id);
            updated!.ChallengeLevel.Should().Be(8);
            updated.SkillLevel.Should().Be(7);
            updated.Description.Should().Be("Refactoring legacy code");
        }

        [Fact]
        public async Task Delete_WhenCalled_RemovesEntity()
        {
            // Arrange
            var session = new DeepWorkSession(7, 6, "Working on complex algorithm");
            
            _context.DeepWorkSessions.Add(session);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(session);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var deleted = await _context.DeepWorkSessions.FindAsync(session.Id);
            deleted.Should().BeNull();
        }

        [Fact]
        public async Task Update_WithEndedSession_UpdatesCorrectly()
        {
            // Arrange
            var session = new DeepWorkSession(7, 6, "Working on complex algorithm");
            session.EndSession();
            
            _context.DeepWorkSessions.Add(session);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            session.UpdateChallengeLevel(9);
            _repository.Update(session);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var updated = await _context.DeepWorkSessions.FindAsync(session.Id);
            updated!.ChallengeLevel.Should().Be(9);
            updated.EndTime.Should().NotBeNull();
            updated.IsInProgress.Should().BeFalse();
        }

        [Fact]
        public async Task UnitOfWork_ReturnsDbContext()
        {
            // Act
            var unitOfWork = _repository.UnitOfWork;

            // Assert
            unitOfWork.Should().Be(_context);
        }

        [Fact]
        public async Task AddMultipleSessions_AllAddedToDatabase()
        {
            // Arrange
            var session1 = new DeepWorkSession(7, 6, "Working on algorithm");
            var session2 = new DeepWorkSession(5, 8, "Writing documentation");
            var session3 = new DeepWorkSession(9, 7, "Code review");

            // Act
            await _repository.AddAsync(session1);
            await _repository.AddAsync(session2);
            await _repository.AddAsync(session3);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var sessions = await _context.DeepWorkSessions.ToListAsync();
            sessions.Should().HaveCount(3);
            sessions.Should().Contain(s => s.Description == "Working on algorithm");
            sessions.Should().Contain(s => s.Description == "Writing documentation");
            sessions.Should().Contain(s => s.Description == "Code review");
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
