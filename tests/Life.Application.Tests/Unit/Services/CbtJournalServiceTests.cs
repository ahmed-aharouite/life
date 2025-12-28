using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Application.Services;
using Life.Domain.Entities;
using Life.Domain.Interfaces;
using Moq;
using Xunit;

namespace Life.Application.Tests.Unit.Services
{
    public class CbtJournalServiceTests
    {
        private readonly Mock<ICbtJournalEntryRepository> _mockRepository;
        private readonly CbtJournalService _service;

        public CbtJournalServiceTests()
        {
            _mockRepository = new Mock<ICbtJournalEntryRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            _mockRepository.Setup(r => r.UnitOfWork).Returns(unitOfWork.Object);
            _service = new CbtJournalService(_mockRepository.Object);
        }

        [Fact]
        public async Task CreateEntryAsync_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var dto = new CreateCbtJournalEntryDto
            {
                Trigger = "Test trigger",
                AutomaticThought = "Test thought",
                Distortion = CognitiveDistortion.AllOrNothingThinking,
                RationalResponse = "Test response",
                MoodBeforeValence = 0.5,
                MoodBeforeArousal = 0.5
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<CbtJournalEntry>()))
                .ReturnsAsync((CbtJournalEntry e) => e);

            // Act
            var result = await _service.CreateEntryAsync(dto);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.Trigger.Should().Be("Test trigger");
        }

        [Fact]
        public async Task GetEntryAsync_WhenNotFound_ReturnsError()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((CbtJournalEntry)null);

            // Act
            var result = await _service.GetEntryAsync(id);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Contain("not found");
        }
    }
}
