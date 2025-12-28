using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Domain.Interfaces;
using Life.Domain.Psychology;
using Life.Infrastructure.Data;
using Life.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Life.Infrastructure.Tests.Integration.Repositories
{
    public class CbtJournalEntryRepositoryTests : IDisposable
    {
        private readonly LifeDbContext _context;
        private readonly ICbtJournalEntryRepository _repository;

        public CbtJournalEntryRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<LifeDbContext>()
                .UseInMemoryDatabase(databaseName: $"LifeTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new LifeDbContext(options);
            _repository = new CbtJournalEntryRepository(_context);
        }

        [Fact]
        public async Task AddAsync_WhenCalled_AddsEntityToDatabase()
        {
            // Arrange
            var trigger = "Meeting with difficult client";
            var automaticThought = "I'm going to fail this presentation";
            var distortion = CognitiveDistortion.Catastrophizing;
            var rationalResponse = "I've prepared well and have handled similar meetings before";
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);

            var entry = new CbtJournalEntry(trigger, automaticThought, distortion, rationalResponse, moodBefore);

            // Act
            await _repository.AddAsync(entry);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var savedEntry = await _context.CbtJournalEntries.FirstOrDefaultAsync();
            savedEntry.Should().NotBeNull();
            savedEntry.Trigger.Should().Be(trigger);
            savedEntry.AutomaticThought.Should().Be(automaticThought);
            savedEntry.Distortion.Should().Be(distortion);
            savedEntry.RationalResponse.Should().Be(rationalResponse);
            savedEntry.MoodBefore.Should().Be(moodBefore);
            savedEntry.MoodAfter.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity()
        {
            // Arrange
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);
            var entry = new CbtJournalEntry("Trigger", "Thought", CognitiveDistortion.Catastrophizing, "Response", moodBefore);
            
            _context.CbtJournalEntries.Add(entry);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(entry.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(entry.Id);
            result.Trigger.Should().Be("Trigger");
            result.AutomaticThought.Should().Be("Thought");
            result.Distortion.Should().Be(CognitiveDistortion.Catastrophizing);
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
        public async Task GetAllAsync_WhenCalled_ReturnsAllEntities()
        {
            // Arrange
            var moodBefore1 = new EmotionalCoordinates(-0.5, 0.7);
            var moodBefore2 = new EmotionalCoordinates(0.3, 0.4);
            var moodBefore3 = new EmotionalCoordinates(-0.2, 0.8);

            var entry1 = new CbtJournalEntry("Trigger1", "Thought1", CognitiveDistortion.Catastrophizing, "Response1", moodBefore1);
            var entry2 = new CbtJournalEntry("Trigger2", "Thought2", CognitiveDistortion.AllOrNothingThinking, "Response2", moodBefore2);
            var entry3 = new CbtJournalEntry("Trigger3", "Thought3", CognitiveDistortion.Overgeneralization, "Response3", moodBefore3);

            _context.CbtJournalEntries.AddRange(entry1, entry2, entry3);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().HaveCount(3);
            result.Should().Contain(e => e.Trigger == "Trigger1");
            result.Should().Contain(e => e.Trigger == "Trigger2");
            result.Should().Contain(e => e.Trigger == "Trigger3");
        }

        [Fact]
        public async Task GetAllAsync_WhenNoEntities_ReturnsEmptyList()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task Update_WhenCalled_UpdatesEntity()
        {
            // Arrange
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);
            var entry = new CbtJournalEntry("Trigger", "Thought", CognitiveDistortion.Catastrophizing, "Response", moodBefore);
            
            _context.CbtJournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            entry.UpdateEntry(
                trigger: "Updated Trigger",
                automaticThought: "Updated Thought",
                distortion: CognitiveDistortion.AllOrNothingThinking,
                rationalResponse: "Updated Response"
            );
            
            _repository.Update(entry);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var updated = await _context.CbtJournalEntries.FindAsync(entry.Id);
            updated.Trigger.Should().Be("Updated Trigger");
            updated.AutomaticThought.Should().Be("Updated Thought");
            updated.Distortion.Should().Be(CognitiveDistortion.AllOrNothingThinking);
            updated.RationalResponse.Should().Be("Updated Response");
            updated.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task Delete_WhenCalled_RemovesEntity()
        {
            // Arrange
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);
            var entry = new CbtJournalEntry("Trigger", "Thought", CognitiveDistortion.Catastrophizing, "Response", moodBefore);
            
            _context.CbtJournalEntries.Add(entry);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(entry);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var deleted = await _context.CbtJournalEntries.FindAsync(entry.Id);
            deleted.Should().BeNull();
        }

        [Fact]
        public async Task Update_WithMoodAfter_UpdatesCorrectly()
        {
            // Arrange
            var moodBefore = new EmotionalCoordinates(-0.5, 0.7);
            var moodAfter = new EmotionalCoordinates(0.2, 0.4);
            var entry = new CbtJournalEntry("Trigger", "Thought", CognitiveDistortion.Catastrophizing, "Response", moodBefore);
            
            _context.CbtJournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            entry.UpdateMoodAfter(moodAfter);
            _repository.Update(entry);
            await _repository.UnitOfWork.SaveChangesAsync();

            // Assert
            var updated = await _context.CbtJournalEntries.FindAsync(entry.Id);
            updated.MoodAfter.Should().Be(moodAfter);
            updated.UpdatedAt.Should().NotBeNull();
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
        public async Task GetAllAsync_WithMoodAfter_ReturnsEntitiesWithMoodAfter()
        {
            // Arrange
            var moodBefore1 = new EmotionalCoordinates(-0.5, 0.7);
            var moodBefore2 = new EmotionalCoordinates(0.3, 0.4);
            var moodAfter1 = new EmotionalCoordinates(0.2, 0.4);
            var moodAfter2 = new EmotionalCoordinates(0.6, 0.3);

            var entry1 = new CbtJournalEntry("Trigger1", "Thought1", CognitiveDistortion.Catastrophizing, "Response1", moodBefore1);
            var entry2 = new CbtJournalEntry("Trigger2", "Thought2", CognitiveDistortion.AllOrNothingThinking, "Response2", moodBefore2);

            entry1.UpdateMoodAfter(moodAfter1);
            entry2.UpdateMoodAfter(moodAfter2);

            _context.CbtJournalEntries.AddRange(entry1, entry2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().AllSatisfy(e => e.MoodAfter.Should().NotBeNull());
            result.Should().Contain(e => e.MoodAfter.Valence == 0.2);
            result.Should().Contain(e => e.MoodAfter.Valence == 0.6);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
