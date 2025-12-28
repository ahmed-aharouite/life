using FluentAssertions;
using Life.Domain.Physiology;
using Life.Domain.Common;

namespace Life.Domain.Tests.Unit.Physiology;

public class SleepArchitectureTests
{
    private readonly DateTime _bedTime = DateTime.Parse("2025-01-01T22:00:00");
    private readonly DateTime _wakeTime = DateTime.Parse("2025-01-02T06:00:00");
    private readonly TimeSpan _deepSleep = TimeSpan.FromHours(1.5);
    private readonly TimeSpan _remSleep = TimeSpan.FromHours(1.8);
    private readonly TimeSpan _lightSleep = TimeSpan.FromHours(4.0);
    private readonly TimeSpan _awakeDuration = TimeSpan.FromMinutes(30);

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Act
        var sleep = CreateValidSleep();

        // Assert
        sleep.BedTime.Should().Be(_bedTime);
        sleep.WakeTime.Should().Be(_wakeTime);
        sleep.DeepSleepDuration.Should().Be(_deepSleep);
        sleep.RemSleepDuration.Should().Be(_remSleep);
        sleep.LightSleepDuration.Should().Be(_lightSleep);
        sleep.AwakeDuration.Should().Be(_awakeDuration);
        sleep.TimeInBed.Should().Be(_wakeTime - _bedTime);
        sleep.TotalSleep.Should().Be(_deepSleep + _remSleep + _lightSleep);
    }

    [Fact]
    public void Constructor_WithWakeTimeBeforeBedTime_ThrowsDomainException()
    {
        // Arrange
        var wakeTime = _bedTime.AddHours(-1);

        // Act & Assert
        Action act = () => new SleepArchitecture(
            _bedTime,
            wakeTime,
            _deepSleep,
            _remSleep,
            _lightSleep,
            _awakeDuration);

        act.Should().Throw<DomainException>()
            .WithMessage("Wake time must be after bed time.");
    }

    [Theory]
    [InlineData(-1, 0, 0, 0)]
    [InlineData(0, -1, 0, 0)]
    [InlineData(0, 0, -1, 0)]
    [InlineData(0, 0, 0, -1)]
    public void Constructor_WithNegativeDurations_ThrowsDomainException(
        int deepSleepMinutes, int remSleepMinutes, int lightSleepMinutes, int awakeMinutes)
    {
        // Act & Assert
        Action act = () => new SleepArchitecture(
            _bedTime,
            _wakeTime,
            TimeSpan.FromMinutes(deepSleepMinutes),
            TimeSpan.FromMinutes(remSleepMinutes),
            TimeSpan.FromMinutes(lightSleepMinutes),
            TimeSpan.FromMinutes(awakeMinutes));

        act.Should().Throw<DomainException>()
            .WithMessage("Durations cannot be negative.");
    }

    [Fact]
    public void Constructor_WithInconsistentDurations_ThrowsDomainException()
    {
        // Arrange - Total sleep + awake time > time in bed
        var timeInBed = _wakeTime - _bedTime;
        var excessiveSleep = timeInBed + TimeSpan.FromHours(2);
        
        // Act & Assert
        Action act = () => new SleepArchitecture(
            _bedTime,
            _wakeTime,
            excessiveSleep, // Too much sleep
            TimeSpan.Zero,
            TimeSpan.Zero,
            _awakeDuration);

        act.Should().Throw<DomainException>()
            .WithMessage("Total sleep time"); // Vérifie juste une partie du message
    }

    [Fact]
    public void CalculateRecoveryScore_WithValidSleep_ReturnsExpectedScore()
    {
        // Arrange
        var sleep = CreateValidSleep();
        var expectedScore = ((_deepSleep.TotalMinutes * 1.2) + (_remSleep.TotalMinutes * 1.0)) / 
                          (_deepSleep + _remSleep + _lightSleep).TotalMinutes * 100;

        // Act
        var score = sleep.CalculateRecoveryScore();

        // Assert
        score.Should().BeApproximately(expectedScore, 0.1);
        score.Should().BeInRange(0, 100);
    }

    [Fact]
    public void CalculateRecoveryScore_WithNoSleep_ReturnsZero()
    {
        // Arrange
        var sleep = new SleepArchitecture(
            _bedTime,
            _bedTime.AddHours(8), // 8 heures au lit
            TimeSpan.Zero, // Pas de sommeil profond
            TimeSpan.Zero, // Pas de sommeil REM
            TimeSpan.Zero, // Pas de sommeil léger
            TimeSpan.FromHours(8)); // 8 heures éveillé

        // Act
        var score = sleep.CalculateRecoveryScore();

        // Assert
        score.Should().Be(0);
    }

    private SleepArchitecture CreateValidSleep()
    {
        return new SleepArchitecture(
            _bedTime,
            _wakeTime,
            _deepSleep,
            _remSleep,
            _lightSleep,
            _awakeDuration);
    }
}
