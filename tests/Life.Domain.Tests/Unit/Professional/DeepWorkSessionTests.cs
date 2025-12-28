using FluentAssertions;
using Life.Domain.Professional;
using Life.Domain.Common;

namespace Life.Domain.Tests.Unit.Professional;

public class DeepWorkSessionTests
{
    private const string ValidDescription = "Implementing new feature X";
    private const int ValidChallengeLevel = 7;
    private const int ValidSkillLevel = 6;

    [Fact]
    public void Constructor_WithValidParameters_CreatesSessionInProgress()
    {
        // Act
        var session = new DeepWorkSession(
            ValidChallengeLevel,
            ValidSkillLevel,
            ValidDescription);

        // Assert
        session.ChallengeLevel.Should().Be(ValidChallengeLevel);
        session.SkillLevel.Should().Be(ValidSkillLevel);
        session.Description.Should().Be(ValidDescription);
        session.StartTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        session.EndTime.Should().BeNull();
        session.IsInProgress.Should().BeTrue();
        session.Duration.Should().BeNull();
        session.FlowPotential.Should().Be(Math.Abs(ValidChallengeLevel - ValidSkillLevel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Constructor_WithInvalidChallengeLevel_ThrowsDomainException(int invalidChallengeLevel)
    {
        // Act & Assert
        Action act = () => new DeepWorkSession(
            invalidChallengeLevel,
            ValidSkillLevel,
            ValidDescription);

        act.Should().Throw<DomainException>()
            .WithMessage("Challenge level must be between 1 and 10");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Constructor_WithInvalidSkillLevel_ThrowsDomainException(int invalidSkillLevel)
    {
        // Act & Assert
        Action act = () => new DeepWorkSession(
            ValidChallengeLevel,
            invalidSkillLevel,
            ValidDescription);

        act.Should().Throw<DomainException>()
            .WithMessage("Skill level must be between 1 and 10");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidDescription_ThrowsDomainException(string invalidDescription)
    {
        // Act & Assert
        Action act = () => new DeepWorkSession(
            ValidChallengeLevel,
            ValidSkillLevel,
            invalidDescription);

        act.Should().Throw<DomainException>()
            .WithMessage("Description cannot be empty");
    }

    [Fact]
    public void EndSession_WhenInProgress_EndsTheSession()
    {
        // Arrange
        var session = CreateInProgressSession();
        
        // Act
        session.EndSession();
        
        // Assert
        session.EndTime.Should().NotBeNull();
        session.EndTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        session.IsInProgress.Should().BeFalse();
        session.Duration.Should().NotBeNull();
        session.Duration.Should().BeGreaterThan(TimeSpan.Zero);
    }

    [Fact]
    public void EndSession_WhenAlreadyEnded_ThrowsDomainException()
    {
        // Arrange
        var session = CreateCompletedSession();
        
        // Act & Assert
        Action act = () => session.EndSession();
        
        act.Should().Throw<DomainException>()
            .WithMessage("This session has already ended");
    }

    [Fact]
    public void UpdateChallengeLevel_WithValidValue_UpdatesLevel()
    {
        // Arrange
        var session = CreateInProgressSession();
        var newChallengeLevel = 8;
        
        // Act
        session.UpdateChallengeLevel(newChallengeLevel);
        
        // Assert
        session.ChallengeLevel.Should().Be(newChallengeLevel);
        session.FlowPotential.Should().Be(Math.Abs(newChallengeLevel - session.SkillLevel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void UpdateChallengeLevel_WithInvalidValue_ThrowsDomainException(int invalidChallengeLevel)
    {
        // Arrange
        var session = CreateInProgressSession();
        
        // Act & Assert
        Action act = () => session.UpdateChallengeLevel(invalidChallengeLevel);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Challenge level must be between 1 and 10");
    }

    [Fact]
    public void UpdateSkillLevel_WithValidValue_UpdatesLevel()
    {
        // Arrange
        var session = CreateInProgressSession();
        var newSkillLevel = 7;
        
        // Act
        session.UpdateSkillLevel(newSkillLevel);
        
        // Assert
        session.SkillLevel.Should().Be(newSkillLevel);
        session.FlowPotential.Should().Be(Math.Abs(session.ChallengeLevel - newSkillLevel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void UpdateSkillLevel_WithInvalidValue_ThrowsDomainException(int invalidSkillLevel)
    {
        // Arrange
        var session = CreateInProgressSession();
        
        // Act & Assert
        Action act = () => session.UpdateSkillLevel(invalidSkillLevel);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Skill level must be between 1 and 10");
    }

    [Fact]
    public void UpdateDescription_WithValidValue_UpdatesDescription()
    {
        // Arrange
        var session = CreateInProgressSession();
        var newDescription = "Updated description";
        
        // Act
        session.UpdateDescription(newDescription);
        
        // Assert
        session.Description.Should().Be(newDescription);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void UpdateDescription_WithInvalidValue_ThrowsDomainException(string invalidDescription)
    {
        // Arrange
        var session = CreateInProgressSession();
        
        // Act & Assert
        Action act = () => session.UpdateDescription(invalidDescription);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Description cannot be empty");
    }

    private static DeepWorkSession CreateInProgressSession()
    {
        return new DeepWorkSession(ValidChallengeLevel, ValidSkillLevel, ValidDescription);
    }

    private static DeepWorkSession CreateCompletedSession()
    {
        var session = new DeepWorkSession(ValidChallengeLevel, ValidSkillLevel, ValidDescription);
        session.EndSession();
        return session;
    }
}
