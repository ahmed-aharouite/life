using FluentAssertions;
using Life.Domain.Psychology;
using Xunit;

namespace Life.Domain.Tests.Unit.Psychology
{
    public class EmotionalCoordinatesEdgeCasesTests
    {
        [Theory]
        [InlineData(-0.1, 0.5)] // Valence trop basse
        [InlineData(1.1, 0.5)]  // Valence trop haute
        [InlineData(0.5, -0.1)] // Arousal trop bas
        [InlineData(0.5, 1.1)]  // Arousal trop haut
        public void Constructor_WithInvalidValues_ThrowsDomainException(double valence, double arousal)
        {
            // Act & Assert
            Assert.Throws<DomainException>(() => new EmotionalCoordinates(valence, arousal));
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
        public void CalculateDistance_WithOppositeCoordinates_ReturnsSqrtTwo()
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
        public void GetQuadrant_ShouldReturnCorrectQuadrant()
        {
            // Arrange & Act & Assert
            new EmotionalCoordinates(0.7, 0.7).Quadrant.Should().Be(1); // Haut-droite
            new EmotionalCoordinates(-0.7, 0.7).Quadrant.Should().Be(2); // Haut-gauche
            new EmotionalCoordinates(-0.7, -0.7).Quadrant.Should().Be(3); // Bas-gauche
            new EmotionalCoordinates(0.7, -0.7).Quadrant.Should().Be(4); // Bas-droite
        }
    }
}
