using System;
using FluentAssertions;
using Life.Domain.Psychology;
using Life.Domain.Common;
using Xunit;

namespace Life.Domain.Tests.Unit.Psychology;

public class EmotionalCoordinatesTests
{
    [Theory]
    [InlineData(0.7, 0.8, EmotionalQuadrant.Excited)]   // High Valence, High Arousal
    [InlineData(0.7, 0.3, EmotionalQuadrant.Calm)]       // High Valence, Low Arousal
    [InlineData(-0.7, 0.8, EmotionalQuadrant.Stressed)]  // Low Valence, High Arousal
    [InlineData(-0.7, 0.3, EmotionalQuadrant.Depressed)] // Low Valence, Low Arousal
    [InlineData(0.0, 0.5, EmotionalQuadrant.Excited)]    // Edge case: exactly on boundary
    public void DeriveQuadrant_WithDifferentCoordinates_ReturnsCorrectQuadrant(
        double valence, double arousal, EmotionalQuadrant expectedQuadrant)
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(valence, arousal);
        
        // Act
        var quadrant = coordinates.Quadrant;
        
        // Assert
        quadrant.Should().Be(expectedQuadrant);
    }

    [Theory]
    [InlineData(-1.1, 0.5)] // Valence too low
    [InlineData(1.1, 0.5)]  // Valence too high
    [InlineData(0.5, -0.1)] // Arousal too low
    [InlineData(0.5, 1.1)]  // Arousal too high
    public void Constructor_WithInvalidValues_ThrowsDomainException(
        double invalidValence, double invalidArousal)
    {
        // Act & Assert
        Action act = () => new EmotionalCoordinates(invalidValence, invalidArousal);
        
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange
        var coords1 = new EmotionalCoordinates(0.5, 0.5);
        var coords2 = new EmotionalCoordinates(0.5, 0.5);
        
        // Act & Assert
        coords1.Should().Be(coords2);
        (coords1 == coords2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValues_ReturnsFalse()
    {
        // Arrange
        var coords1 = new EmotionalCoordinates(0.5, 0.5);
        var coords2 = new EmotionalCoordinates(0.6, 0.4);
        
        // Act & Assert
        coords1.Should().NotBe(coords2);
        (coords1 != coords2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_ForSameValues_ReturnsSameHashCode()
    {
        // Arrange
        var coords1 = new EmotionalCoordinates(0.3, 0.7);
        var coords2 = new EmotionalCoordinates(0.3, 0.7);
        
        // Act & Assert
        coords1.GetHashCode().Should().Be(coords2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ForDifferentValues_ReturnsDifferentHashCodes()
    {
        // Arrange
        var coords1 = new EmotionalCoordinates(0.3, 0.7);
        var coords2 = new EmotionalCoordinates(0.4, 0.7);
        
        // Act & Assert
        coords1.GetHashCode().Should().NotBe(coords2.GetHashCode());
    }

    [Fact]
    public void CalculateDistance_WithSameCoordinates_ReturnsZero()
    {
        // Arrange
        var coord1 = new EmotionalCoordinates(0.5, 0.5);
        var coord2 = new EmotionalCoordinates(0.5, 0.5);

        // Act
        var distance = coord1.CalculateDistance(coord2);

        // Assert
        distance.Should().Be(0);
    }

    [Fact]
    public void CalculateDistance_WithDifferentCoordinates_ReturnsCorrectDistance()
    {
        // Arrange
        var coord1 = new EmotionalCoordinates(0, 0);
        var coord2 = new EmotionalCoordinates(1, 1);

        // Act
        var distance = coord1.CalculateDistance(coord2);

        // Assert
        distance.Should().BeApproximately(1.4142, 0.0001);
    }

    [Fact]
    public void CalculateDistance_WithOppositeCoordinates_ReturnsMaxDistance()
    {
        // Arrange
        var coord1 = new EmotionalCoordinates(-1, -1);
        var coord2 = new EmotionalCoordinates(1, 1);

        // Act
        var distance = coord1.CalculateDistance(coord2);

        // Assert
        distance.Should().BeApproximately(2.8284, 0.0001);
    }

    [Theory]
    [InlineData(0.7, 0.7, 1)] // Haut-droite
    [InlineData(-0.7, 0.7, 2)] // Haut-gauche
    [InlineData(-0.7, -0.7, 3)] // Bas-gauche
    [InlineData(0.7, -0.7, 4)] // Bas-droite
    public void Quadrant_ReturnsCorrectQuadrant(double valence, double arousal, int expectedQuadrant)
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(valence, arousal);

        // Act
        var quadrant = coordinates.Quadrant;

        // Assert
        quadrant.Should().Be(expectedQuadrant);
    }

    [Theory]
    [InlineData(0, 0, 0)] // Centre
    [InlineData(0.5, 0, 0)] // Axe valence positif
    [InlineData(-0.5, 0, 0)] // Axe valence négatif
    [InlineData(0, 0.5, 0)] // Axe arousal positif
    [InlineData(0, -0.5, 0)] // Axe arousal négatif
    public void Quadrant_OnAxes_ReturnsZero(double valence, double arousal, int expectedQuadrant)
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(valence, arousal);

        // Act
        var quadrant = coordinates.Quadrant;

        // Assert
        quadrant.Should().Be(expectedQuadrant);
    }

    [Fact]
    public void IsPositive_WithPositiveValence_ReturnsTrue()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.5, 0.5);

        // Act
        var result = coordinates.IsPositive;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsPositive_WithNegativeValence_ReturnsFalse()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(-0.5, 0.5);

        // Act
        var result = coordinates.IsPositive;

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPositive_WithZeroValence_ReturnsFalse()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0, 0.5);

        // Act
        var result = coordinates.IsPositive;

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsHighArousal_WithHighArousal_ReturnsTrue()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.5, 0.5);

        // Act
        var result = coordinates.IsHighArousal;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsHighArousal_WithLowArousal_ReturnsFalse()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.5, -0.5);

        // Act
        var result = coordinates.IsHighArousal;

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsHighArousal_WithZeroArousal_ReturnsFalse()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.5, 0);

        // Act
        var result = coordinates.IsHighArousal;

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void GetEmotionalState_WithPositiveHighArousal_ReturnsExcited()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.7, 0.7);

        // Act
        var state = coordinates.GetEmotionalState();

        // Assert
        state.Should().Be("Excité");
    }

    [Fact]
    public void GetEmotionalState_WithPositiveLowArousal_ReturnsCalm()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.7, -0.7);

        // Act
        var state = coordinates.GetEmotionalState();

        // Assert
        state.Should().Be("Calme");
    }

    [Fact]
    public void GetEmotionalState_WithNegativeHighArousal_ReturnsAnxious()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(-0.7, 0.7);

        // Act
        var state = coordinates.GetEmotionalState();

        // Assert
        state.Should().Be("Anxieux");
    }

    [Fact]
    public void GetEmotionalState_WithNegativeLowArousal_ReturnsSad()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(-0.7, -0.7);

        // Act
        var state = coordinates.GetEmotionalState();

        // Assert
        state.Should().Be("Triste");
    }

    [Fact]
    public void GetEmotionalState_WithNeutralCoordinates_ReturnsNeutral()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0, 0);

        // Act
        var state = coordinates.GetEmotionalState();

        // Assert
        state.Should().Be("Neutre");
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        // Arrange
        var coordinates = new EmotionalCoordinates(0.5, -0.3);

        // Act
        var result = coordinates.ToString();

        // Assert
        result.Should().Be("Valence: 0.5, Arousal: -0.3");
    }
}
