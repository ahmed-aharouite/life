using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Life.API.Controllers;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Life.API.Tests.Integration.Controllers
{
    public class BiometricControllerTests
    {
        private readonly Mock<IBiometricService> _mockService;
        private readonly BiometricController _controller;
        private readonly Mock<ILogger<BiometricController>> _mockLogger;

        public BiometricControllerTests()
        {
            _mockService = new Mock<IBiometricService>();
            _mockLogger = new Mock<ILogger<BiometricController>>();
            _controller = new BiometricController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetBiometric_WhenExists_ReturnsOkWithBiometric()
        {
            // Arrange
            var id = Guid.NewGuid();
            var expected = new BiometricDto 
            { 
                Id = id,
                Hrv = 50,
                RestingHeartRate = 65,
                RecordedAt = DateTime.UtcNow
            };

            _mockService.Setup(s => s.GetBiometricAsync(id))
                .ReturnsAsync(ServiceResult<BiometricDto>.Ok(expected));

            // Act
            var result = await _controller.GetBiometric(id);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            var returnValue = Assert.IsType<BiometricDto>(okResult!.Value);
            returnValue.Id.Should().Be(id);
            returnValue.Hrv.Should().Be(50);
        }

        [Fact]
        public async Task GetBiometric_WhenNotExists_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.GetBiometricAsync(id))
                .ReturnsAsync(ServiceResult<BiometricDto>.Fail("Not found"));

            // Act
            var result = await _controller.GetBiometric(id);

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateBiometric_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new CreateBiometricDto
            {
                Hrv = 50,
                RestingHeartRate = 65,
                RecordedAt = DateTime.UtcNow
            };

            var created = new BiometricDto 
            { 
                Id = Guid.NewGuid(),
                Hrv = dto.Hrv,
                RestingHeartRate = dto.RestingHeartRate,
                RecordedAt = dto.RecordedAt
            };

            _mockService.Setup(s => s.RecordBiometricAsync(It.IsAny<CreateBiometricDto>()))
                .ReturnsAsync(ServiceResult<BiometricDto>.Ok(created, "Created"));


            // Act
            var result = await _controller.CreateBiometric(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            createdResult.ActionName.Should().Be(nameof(BiometricController.GetBiometric));
            createdResult.RouteValues!["id"].Should().Be(created.Id);
            var returnValue = Assert.IsType<BiometricDto>(createdResult.Value);
            returnValue.Hrv.Should().Be(dto.Hrv);
        }

        [Fact]
        public async Task UpdateBiometric_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var dto = new UpdateBiometricDto
            {
                Id = id,
                Hrv = 55,
                RestingHeartRate = 70
            };

            _mockService.Setup(s => s.UpdateBiometricAsync(dto))
                .ReturnsAsync(ServiceResult.Ok());

            // Act
            var result = await _controller.UpdateBiometric(id, dto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateBiometric_WithMismatchedIds_ReturnsBadRequest()
        {
            // Arrange
            var dto = new UpdateBiometricDto { Id = Guid.NewGuid() };

            // Act
            var result = await _controller.UpdateBiometric(Guid.NewGuid(), dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task DeleteBiometric_WhenExists_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.DeleteBiometricAsync(id))
                .ReturnsAsync(ServiceResult.Ok());

            // Act
            var result = await _controller.DeleteBiometric(id);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteBiometric_WhenNotExists_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.DeleteBiometricAsync(id))
                .ReturnsAsync(ServiceResult.Fail("Not found"));

            // Act
            var result = await _controller.DeleteBiometric(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
