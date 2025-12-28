using System;
using FluentAssertions;
using Life.Domain.Physiology;
using Life.Domain.Common;
using Xunit;

namespace Life.Domain.Tests.Unit.Physiology;

public class BiometricSnapshotTests
{
    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Arrange
        var recordedAt = DateTime.UtcNow;
        
        // Act
        var biometrics = new BiometricSnapshot(
            hrv: 50, 
            restingHeartRate: 60, 
            recordedAt: recordedAt,
            vo2Max: 42.5,
            bodyFatPercentage: 15.3);

        // Assert
        biometrics.Hrv.Should().Be(50);
        biometrics.RestingHeartRate.Should().Be(60);
        biometrics.Vo2Max.Should().Be(42.5);
        biometrics.BodyFatPercentage.Should().Be(15.3);
        biometrics.RecordedAt.Should().Be(recordedAt);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    public void Constructor_WithNegativeHrv_ThrowsDomainException(int invalidHrv)
    {
        // Act & Assert
        Action act = () => new BiometricSnapshot(
            hrv: invalidHrv, 
            restingHeartRate: 60, 
            recordedAt: DateTime.UtcNow);

        act.Should().Throw<DomainException>()
            .WithMessage("HRV cannot be negative.");
    }

    [Theory]
    [InlineData(29)]
    [InlineData(221)]
    public void Constructor_WithInvalidRestingHeartRate_ThrowsDomainException(int invalidHeartRate)
    {
        // Act & Assert
        Action act = () => new BiometricSnapshot(
            hrv: 50, 
            restingHeartRate: invalidHeartRate, 
            recordedAt: DateTime.UtcNow);

        act.Should().Throw<DomainException>()
            .WithMessage("Resting heart rate must be between 30 and 220 BPM.");
    }

    [Fact]
    public void Constructor_WithNegativeVo2Max_ThrowsDomainException()
    {
        // Act & Assert
        Action act = () => new BiometricSnapshot(
            hrv: 50, 
            restingHeartRate: 60, 
            recordedAt: DateTime.UtcNow,
            vo2Max: -1);

        act.Should().Throw<DomainException>()
            .WithMessage("VO2Max cannot be negative.");
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(100.1)]
    public void Constructor_WithInvalidBodyFatPercentage_ThrowsDomainException(double invalidPercentage)
    {
        // Act & Assert
        Action act = () => new BiometricSnapshot(
            hrv: 50, 
            restingHeartRate: 60, 
            recordedAt: DateTime.UtcNow,
            bodyFatPercentage: invalidPercentage);

        act.Should().Throw<DomainException>()
            .WithMessage("Body fat percentage must be between 0 and 100.");
    }

    [Fact]
    public void UpdateHrv_WithValidValue_UpdatesHrv()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow);
        
        // Act
        biometrics.UpdateHrv(60);
        
        // Assert
        biometrics.Hrv.Should().Be(60);
    }

    [Fact]
    public void UpdateHrv_WithNegativeValue_ThrowsDomainException()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow);
        
        // Act & Assert
        Action act = () => biometrics.UpdateHrv(-1);
        
        act.Should().Throw<DomainException>()
            .WithMessage("HRV cannot be negative.");
    }

    [Fact]
    public void UpdateRestingHeartRate_WithValidValue_UpdatesHeartRate()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow);
        
        // Act
        biometrics.UpdateRestingHeartRate(65);
        
        // Assert
        biometrics.RestingHeartRate.Should().Be(65);
    }

    [Theory]
    [InlineData(29)]
    [InlineData(221)]
    public void UpdateRestingHeartRate_WithInvalidValue_ThrowsDomainException(int invalidHeartRate)
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow);
        
        // Act & Assert
        Action act = () => biometrics.UpdateRestingHeartRate(invalidHeartRate);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Resting heart rate must be between 30 and 220 BPM.");
    }

    [Fact]
    public void UpdateVo2Max_WithValidValue_UpdatesVo2Max()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow, 42.5, 15.5);
        
        // Act
        biometrics.UpdateVo2Max(45.0);
        
        // Assert
        biometrics.Vo2Max.Should().Be(45.0);
    }

    [Fact]
    public void UpdateVo2Max_WithNegativeValue_ThrowsDomainException()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow, 42.5, 15.5);
        
        // Act & Assert
        Action act = () => biometrics.UpdateVo2Max(-1);
        
        act.Should().Throw<DomainException>()
            .WithMessage("VO2Max cannot be negative.");
    }

    [Fact]
    public void UpdateBodyFatPercentage_WithValidValue_UpdatesBodyFatPercentage()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow, 42.5, 15.5);
        
        // Act
        biometrics.UpdateBodyFatPercentage(18.0);
        
        // Assert
        biometrics.BodyFatPercentage.Should().Be(18.0);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(100.1)]
    public void UpdateBodyFatPercentage_WithInvalidValue_ThrowsDomainException(double invalidPercentage)
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow, 42.5, 15.5);
        
        // Act & Assert
        Action act = () => biometrics.UpdateBodyFatPercentage(invalidPercentage);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Body fat percentage must be between 0 and 100.");
    }

    [Fact]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange
        var recordedAt = DateTime.UtcNow;
        var biometric1 = new BiometricSnapshot(50, 65, recordedAt, 42.5, 15.5);
        var biometric2 = new BiometricSnapshot(50, 65, recordedAt, 42.5, 15.5);

        // Act & Assert
        biometric1.Should().Be(biometric2);
        (biometric1 == biometric2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValues_ReturnsFalse()
    {
        // Arrange
        var biometric1 = new BiometricSnapshot(50, 65, DateTime.UtcNow, 42.5, 15.5);
        var biometric2 = new BiometricSnapshot(51, 65, DateTime.UtcNow, 42.5, 15.5);

        // Act & Assert
        biometric1.Should().NotBe(biometric2);
        (biometric1 == biometric2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ReturnsSameHash()
    {
        // Arrange
        var recordedAt = DateTime.UtcNow;
        var biometric1 = new BiometricSnapshot(50, 65, recordedAt, 42.5, 15.5);
        var biometric2 = new BiometricSnapshot(50, 65, recordedAt, 42.5, 15.5);

        // Act & Assert
        biometric1.GetHashCode().Should().Be(biometric2.GetHashCode());
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        // Arrange
        var biometrics = new BiometricSnapshot(50, 60, DateTime.UtcNow, 42.5, 15.5);

        // Act
        var result = biometrics.ToString();

        // Assert
        result.Should().Contain("HRV: 50");
        result.Should().Contain("Resting HR: 60");
        result.Should().Contain("VO2Max: 42.5");
        result.Should().Contain("Body Fat: 15.5");
    }
}
