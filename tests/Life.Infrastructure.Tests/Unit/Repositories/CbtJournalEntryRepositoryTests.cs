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
    public class CbtJournalEntryRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly CbtJournalEntryRepository _repository;

        public CbtJournalEntryRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new CbtJournalEntryRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var entry = new CbtJournalEntry(
                trigger: "Test trigger",
                automaticThought: "Test thought",
                distortion: CognitiveDistortion.AllOrNothingThinking,
                rationalResponse: "Test response",
                moodBefore: new EmotionalCoordinates(0.5, 0.5));

            // Act
            await _repository.AddAsync(entry);
            await _context.SaveChangesAsync();

            // Assert
            var result = await _context.CbtJournalEntries.FindAsync(entry.Id);
            result.Should().NotBeNull();
            result.Trigger.Should().Be("Test trigger");
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _repository.GetByIdAsync(Guid.NewGuid());

            // Assert
            result.Should().BeNull();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
