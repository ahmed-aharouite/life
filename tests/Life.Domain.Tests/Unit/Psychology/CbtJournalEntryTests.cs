using FluentAssertions;
using Life.Domain.Psychology;
using Life.Domain.Common;

namespace Life.Domain.Tests.Unit.Psychology;

public class CbtJournalEntryTests
{
    private readonly string _validTrigger = "Received criticism at work";
    private readonly string _validAutomaticThought = "I'm a failure and I'll never succeed";
    private readonly CognitiveDistortion _validDistortion = CognitiveDistortion.AllOrNothingThinking;
    private readonly string _validRationalResponse = "One criticism doesn't define my worth or future success";
    private readonly EmotionalCoordinates _validMoodBefore = new(0.7, 0.3); // 70% negative, 30% energy

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Act
        var entry = new CbtJournalEntry(
            _validTrigger,
            _validAutomaticThought,
            _validDistortion,
            _validRationalResponse,
            _validMoodBefore);

        // Assert
        entry.Trigger.Should().Be(_validTrigger);
        entry.AutomaticThought.Should().Be(_validAutomaticThought);
        entry.Distortion.Should().Be(_validDistortion);
        entry.RationalResponse.Should().Be(_validRationalResponse);
        entry.MoodBefore.Should().Be(_validMoodBefore);
        entry.MoodAfter.Should().BeNull();
        entry.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        entry.UpdatedAt.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyTrigger_ThrowsDomainException(string invalidTrigger)
    {
        // Act & Assert
        Action act = () => new CbtJournalEntry(
            invalidTrigger,
            _validAutomaticThought,
            _validDistortion,
            _validRationalResponse,
            _validMoodBefore);

        act.Should().Throw<DomainException>()
            .WithMessage("Trigger cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyAutomaticThought_ThrowsDomainException(string invalidThought)
    {
        // Act & Assert
        Action act = () => new CbtJournalEntry(
            _validTrigger,
            invalidThought,
            _validDistortion,
            _validRationalResponse,
            _validMoodBefore);

        act.Should().Throw<DomainException>()
            .WithMessage("Automatic thought cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyRationalResponse_ThrowsDomainException(string invalidResponse)
    {
        // Act & Assert
        Action act = () => new CbtJournalEntry(
            _validTrigger,
            _validAutomaticThought,
            _validDistortion,
            invalidResponse,
            _validMoodBefore);

        act.Should().Throw<DomainException>()
            .WithMessage("Rational response cannot be empty");
    }

    [Fact]
    public void Constructor_WithNullMoodBefore_ThrowsDomainException()
    {
        // Act & Assert
        Action act = () => new CbtJournalEntry(
            _validTrigger,
            _validAutomaticThought,
            _validDistortion,
            _validRationalResponse,
            null!);

        act.Should().Throw<DomainException>()
            .WithMessage("Mood before cannot be null");
    }

    [Fact]
    public void UpdateMoodAfter_WithValidMood_UpdatesMoodAfter()
    {
        // Arrange
        var entry = CreateValidJournalEntry();
        var newMoodAfter = new EmotionalCoordinates(0.3, 0.6); // Less negative, more energy

        // Act
        entry.UpdateMoodAfter(newMoodAfter);

        // Assert
        entry.MoodAfter.Should().Be(newMoodAfter);
        entry.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateMoodAfter_WithNullMood_ThrowsDomainException()
    {
        // Arrange
        var entry = CreateValidJournalEntry();

        // Act & Assert
        Action act = () => entry.UpdateMoodAfter(null!);
        
        act.Should().Throw<DomainException>()
            .WithMessage("Mood after cannot be null");
    }

    [Fact]
    public void UpdateEntry_WithValidParameters_UpdatesProperties()
    {
        // Arrange
        var entry = CreateValidJournalEntry();
        var newTrigger = "New trigger";
        var newThought = "New thought";
        var newDistortion = CognitiveDistortion.MindReading;
        var newResponse = "New response";
        var newMoodBefore = new EmotionalCoordinates(0.5, 0.5);

        // Act
        entry.UpdateEntry(
            trigger: newTrigger,
            automaticThought: newThought,
            distortion: newDistortion,
            rationalResponse: newResponse,
            moodBefore: newMoodBefore);

        // Assert
        entry.Trigger.Should().Be(newTrigger);
        entry.AutomaticThought.Should().Be(newThought);
        entry.Distortion.Should().Be(newDistortion);
        entry.RationalResponse.Should().Be(newResponse);
        entry.MoodBefore.Should().Be(newMoodBefore);
        entry.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateEntry_WithPartialUpdate_UpdatesOnlySpecifiedProperties()
    {
        // Arrange
        var entry = CreateValidJournalEntry();
        var originalTrigger = entry.Trigger;
        var originalThought = entry.AutomaticThought;
        var newDistortion = CognitiveDistortion.MindReading;
        var originalResponse = entry.RationalResponse;
        var originalMoodBefore = entry.MoodBefore;

        // Act - Only update distortion
        entry.UpdateEntry(distortion: newDistortion);

        // Assert
        entry.Trigger.Should().Be(originalTrigger);
        entry.AutomaticThought.Should().Be(originalThought);
        entry.Distortion.Should().Be(newDistortion);
        entry.RationalResponse.Should().Be(originalResponse);
        entry.MoodBefore.Should().Be(originalMoodBefore);
        entry.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ShowsImprovement_WhenMoodAfterIsNull_ReturnsFalse()
    {
        // Arrange
        var entry = CreateValidJournalEntry();
        
        // Act & Assert
        entry.ShowsImprovement().Should().BeFalse();
    }

    [Theory]
    [InlineData(0.8, 0.4, 0.5, 0.6, true)]  // Valence améliorée
    [InlineData(0.5, 0.2, 0.4, 0.3, true)]  // Arousal plus proche de 0.5
    [InlineData(0.5, 0.8, 0.4, 0.7, true)]  // Arousal plus proche de 0.5
    [InlineData(0.5, 0.5, 0.4, 0.5, false)] // Pas d'amélioration
    public void ShowsImprovement_WithDifferentMoods_ReturnsExpectedResult(
        double beforeValence, double beforeArousal,
        double afterValence, double afterArousal,
        bool expectedResult)
    {
        // Arrange
        var entry = new CbtJournalEntry(
            _validTrigger,
            _validAutomaticThought,
            _validDistortion,
            _validRationalResponse,
            new EmotionalCoordinates(beforeValence, beforeArousal));
            
        entry.UpdateMoodAfter(new EmotionalCoordinates(afterValence, afterArousal));

        // Act
        var result = entry.ShowsImprovement();

        // Assert
        result.Should().Be(expectedResult);
    }

    private CbtJournalEntry CreateValidJournalEntry()
    {
        return new CbtJournalEntry(
            _validTrigger,
            _validAutomaticThought,
            _validDistortion,
            _validRationalResponse,
            _validMoodBefore);
    }
}
