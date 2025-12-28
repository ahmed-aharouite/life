using System;
using System.Threading.Tasks;
using FluentAssertions;
using Life.API.Controllers;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Life.API.Tests.Unit.Controllers
{
    public class CbtJournalControllerTests
    {
        private readonly Mock<ICbtJournalService> _mockService;
        private readonly Mock<ILogger<CbtJournalController>> _mockLogger;
        private readonly CbtJournalController _controller;

        public CbtJournalControllerTests()
        {
            _mockService = new Mock<ICbtJournalService>();
            _mockLogger = new Mock<ILogger<CbtJournalController>>();
            _controller = new CbtJournalController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task CreateEntry_WithValidData_ReturnsCreated()
        {
            // Arrange
            var dto = new CreateCbtJournalEntryDto
            {
                Trigger = "Test trigger",
                AutomaticThought = "Test thought",
                Distortion = CognitiveDistortion.AllOrNothingThinking,
                RationalResponse = "Test response"
            };

            var expected = new CbtJournalEntryDto { Id = Guid.NewGuid() };
            _mockService.Setup(s => s.CreateEntryAsync(dto))
                .ReturnsAsync(ServiceResult<CbtJournalEntryDto>.Ok(expected));

            // Act
            var result = await _controller.CreateEntry(dto);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.Value.Should().BeEquivalentTo(expected);
            createdResult.ActionName.Should().Be(nameof(CbtJournalController.GetEntry));
        }

        [Fact]
        public async Task GetEntry_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.GetEntryAsync(id))
                .ReturnsAsync(ServiceResult<CbtJournalEntryDto>.Fail("Not found"));

            // Act
            var result = await _controller.GetEntry(id);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}
