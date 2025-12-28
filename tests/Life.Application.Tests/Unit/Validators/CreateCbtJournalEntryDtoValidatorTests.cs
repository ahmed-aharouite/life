using FluentValidation.TestHelper;
using Life.Application.DTOs;
using Life.Application.Validators;
using Xunit;

namespace Life.Application.Tests.Unit.Validators
{
    public class CreateCbtJournalEntryDtoValidatorTests
    {
        private readonly CreateCbtJournalEntryDtoValidator _validator;

        public CreateCbtJournalEntryDtoValidatorTests()
        {
            _validator = new CreateCbtJournalEntryDtoValidator();
        }

        [Theory]
        [InlineData("")] // Empty
        [InlineData("   ")] // Whitespace
        [InlineData(null)] // Null
        public void Should_HaveError_When_TriggerIsInvalid(string trigger)
        {
            // Arrange
            var dto = new CreateCbtJournalEntryDto { Trigger = trigger };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Trigger);
        }

        [Fact]
        public void Should_HaveError_When_ValenceIsOutOfRange()
        {
            // Arrange
            var dto = new CreateCbtJournalEntryDto 
            { 
                MoodBeforeValence = 1.1,
                MoodBeforeArousal = 0.5
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.MoodBeforeValence);
        }

        [Fact]
        public void Should_NotHaveError_When_AllFieldsAreValid()
        {
            // Arrange
            var dto = new CreateCbtJournalEntryDto
            {
                Trigger = "Test trigger",
                AutomaticThought = "Test thought",
                Distortion = CognitiveDistortion.AllOrNothingThinking,
                RationalResponse = "Test response",
                MoodBeforeValence = 0.5,
                MoodBeforeArousal = 0.5
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
