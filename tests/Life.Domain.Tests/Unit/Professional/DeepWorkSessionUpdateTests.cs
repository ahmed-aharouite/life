using FluentAssertions;
using Life.Domain.Common;
using Life.Domain.Professional;
using System;
using Xunit;

namespace Life.Domain.Tests.Unit.Professional
{
    public class DeepWorkSessionUpdateTests
    {
        private readonly DeepWorkSession _session;

        public DeepWorkSessionUpdateTests()
        {
            _session = new DeepWorkSession(
                challengeLevel: 7,
                skillLevel: 6,
                description: "Initial description");
        }

        [Theory]
        [InlineData(8, 6, 2)] // Challenge > Skill
        [InlineData(5, 6, 1)] // Challenge < Skill
        [InlineData(7, 7, 0)] // Challenge = Skill
        public void UpdateChallengeLevel_ShouldUpdateFlowPotential(int newChallenge, int skillLevel, int expectedFlowPotential)
        {
            // Arrange
            _session.UpdateSkillLevel(skillLevel);

            // Act
            _session.UpdateChallengeLevel(newChallenge);

            // Assert
            _session.FlowPotential.Should().Be(expectedFlowPotential);
        }

        [Fact]
        public void UpdateDescription_WithValidDescription_ShouldUpdate()
        {
            // Arrange
            var newDescription = "Updated description";

            // Act
            _session.UpdateDescription(newDescription);

            // Assert
            _session.Description.Should().Be(newDescription);
        }

        [Fact]
        public void UpdateDescription_WithNull_ShouldThrow()
        {
            // Act & Assert
            Assert.Throws<DomainException>(() => _session.UpdateDescription(null));
        }
    }
}
