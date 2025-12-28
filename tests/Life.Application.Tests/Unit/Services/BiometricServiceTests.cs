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
using Xunit.Abstractions;
using Microsoft.Extensions.Logging;

namespace Life.Application.Tests.Application.Services
{
    public class BiometricServiceTests
    {
        private readonly Mock<IBiometricRepository> _mockRepository;
        private readonly BiometricService _service;

        public BiometricServiceTests()
        {
            _mockRepository = new Mock<IBiometricRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockRepository.Setup(r => r.UnitOfWork).Returns(unitOfWork.Object);
            
            _service = new BiometricService(_mockRepository.Object);
        }

        [Fact]
        public async Task RecordBiometricAsync_WithValidData_ReturnsBiometricDto()
        {
            // Arrange
            var dto = new CreateBiometricDto
            {
                Hrv = 50,
                RestingHeartRate = 65,
                Vo2Max = 42.5,
                BodyFatPercentage = 15.5,
                RecordedAt = DateTime.UtcNow
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<BiometricSnapshot>()))
                .ReturnsAsync((BiometricSnapshot b) => b);

            // Act
            var result = await _service.RecordBiometricAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.Hrv.Should().Be(dto.Hrv);
            result.Data.RestingHeartRate.Should().Be(dto.RestingHeartRate);
            result.Data.Vo2Max.Should().Be(dto.Vo2Max);
            result.Data.BodyFatPercentage.Should().Be(dto.BodyFatPercentage);
            result.Data.RecordedAt.Should().Be(dto.RecordedAt);
            
            _mockRepository.Verify(r => r.AddAsync(It.Is<BiometricSnapshot>(b => 
                b.Hrv == dto.Hrv && 
                b.RestingHeartRate == dto.RestingHeartRate &&
                b.Vo2Max == dto.Vo2Max &&
                b.BodyFatPercentage == dto.BodyFatPercentage &&
                b.RecordedAt == dto.RecordedAt)), Times.Once);
            _mockRepository.Verify(r => r.UnitOfWork.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetBiometricAsync_WhenExists_ReturnsBiometricDto()
        {
            // Arrange
            var id = Guid.NewGuid();
            var biometric = new BiometricSnapshot(50, 65, DateTime.UtcNow, 42.5, 15.5);
            
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(biometric);

            // Act
            var result = await _service.GetBiometricAsync(id);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.Id.Should().Be(biometric.Id);
            result.Data.Hrv.Should().Be(biometric.Hrv);
            result.Data.RestingHeartRate.Should().Be(biometric.RestingHeartRate);
            
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetBiometricAsync_WhenNotExists_ReturnsNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((BiometricSnapshot)null);

            // Act
            var result = await _service.GetBiometricAsync(id);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Biometric record not found.");
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task UpdateBiometricAsync_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();
            var biometric = new BiometricSnapshot(50, 65, DateTime.UtcNow, 42.5, 15.5);
            
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(biometric);

            var dto = new UpdateBiometricDto
            {
                Id = id,
                Hrv = 55,
                RestingHeartRate = 70,
                Vo2Max = 43.0,
                BodyFatPercentage = 14.5
            };

            // Act
            var result = await _service.UpdateBiometricAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            
// Verify the snapshot was updated with new values
            _mockRepository.Verify(r => r.Update(It.Is<BiometricSnapshot>(b => 
                b.Hrv == 55 && 
                b.RestingHeartRate == 70 &&
                b.Vo2Max == 43.0 &&
                b.BodyFatPercentage == 14.5)), Times.Once);
            
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockRepository.Verify(r => r.Update(biometric), Times.Once);
            _mockRepository.Verify(r => r.UnitOfWork.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateBiometricAsync_WhenNotExists_ReturnsFailure()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((BiometricSnapshot)null);

            var dto = new UpdateBiometricDto { Id = id, Hrv = 55 };

            // Act
            var result = await _service.UpdateBiometricAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Biometric record not found.");
            
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockRepository.Verify(r => r.Update(It.IsAny<BiometricSnapshot>()), Times.Never);
            _mockRepository.Verify(r => r.UnitOfWork.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteBiometricAsync_WhenExists_ReturnsSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();
            var biometric = new BiometricSnapshot(50, 65, DateTime.UtcNow);
            
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(biometric);

            // Act
            var result = await _service.DeleteBiometricAsync(id);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Biometric record deleted successfully.");
            
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockRepository.Verify(r => r.Delete(biometric), Times.Once);
            _mockRepository.Verify(r => r.UnitOfWork.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteBiometricAsync_WhenNotExists_ReturnsFailure()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((BiometricSnapshot)null);

            // Act
            var result = await _service.DeleteBiometricAsync(id);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Biometric record not found.");
            
            _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockRepository.Verify(r => r.Delete(It.IsAny<BiometricSnapshot>()), Times.Never);
            _mockRepository.Verify(r => r.UnitOfWork.SaveChangesAsync(), Times.Never);
        }
    }
}
