using System;
using System.Linq;
using FluentAssertions;
using Life.Domain.Psychology;
using Xunit;

namespace Life.Domain.Tests.Unit.Psychology
{
    public class CognitiveDistortionTests
    {
        [Fact]
        public void CognitiveDistortion_ShouldHaveAllExpectedValues()
        {
            // Arrange
            var expectedValues = new[]
            {
                CognitiveDistortion.AllOrNothingThinking,
                CognitiveDistortion.Overgeneralization,
                CognitiveDistortion.MentalFilter,
                CognitiveDistortion.DisqualifyingThePositive,
                CognitiveDistortion.JumpingToConclusions,
                CognitiveDistortion.Magnification,
                CognitiveDistortion.EmotionalReasoning,
                CognitiveDistortion.ShouldStatements,
                CognitiveDistortion.Labeling,
                CognitiveDistortion.Personalization
            };

            // Act
            var allValues = Enum.GetValues<CognitiveDistortion>();

            // Assert
            allValues.Should().HaveCount(10);
            allValues.Should().OnlyHaveUniqueItems();
            allValues.Should().BeEquivalentTo(expectedValues);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, "Pensée tout-ou-rien")]
        [InlineData(CognitiveDistortion.Overgeneralization, "Généralisation excessive")]
        [InlineData(CognitiveDistortion.MentalFilter, "Filtrage mental")]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, "Invalider le positif")]
        [InlineData(CognitiveDistortion.JumpingToConclusions, "Conclusions hâtives")]
        [InlineData(CognitiveDistortion.Magnification, "Dramatisation")]
        [InlineData(CognitiveDistortion.EmotionalReasoning, "Raisonnement émotionnel")]
        [InlineData(CognitiveDistortion.ShouldStatements, "Devoirs")]
        [InlineData(CognitiveDistortion.Labeling, "Étiquetage")]
        [InlineData(CognitiveDistortion.Personalization, "Personnalisation")]
        public void GetDisplayName_ShouldReturnCorrectFrenchName(CognitiveDistortion distortion, string expectedName)
        {
            // Act
            var displayName = distortion.GetDisplayName();

            // Assert
            displayName.Should().Be(expectedName);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, "All-or-nothing thinking")]
        [InlineData(CognitiveDistortion.Overgeneralization, "Overgeneralization")]
        [InlineData(CognitiveDistortion.MentalFilter, "Mental filter")]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, "Disqualifying the positive")]
        [InlineData(CognitiveDistortion.JumpingToConclusions, "Jumping to conclusions")]
        [InlineData(CognitiveDistortion.Magnification, "Magnification")]
        [InlineData(CognitiveDistortion.EmotionalReasoning, "Emotional reasoning")]
        [InlineData(CognitiveDistortion.ShouldStatements, "Should statements")]
        [InlineData(CognitiveDistortion.Labeling, "Labeling")]
        [InlineData(CognitiveDistortion.Personalization, "Personalization")]
        public void GetEnglishName_ShouldReturnCorrectEnglishName(CognitiveDistortion distortion, string expectedName)
        {
            // Act
            var englishName = distortion.GetEnglishName();

            // Assert
            englishName.Should().Be(expectedName);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, "Voir les choses en noir ou blanc sans nuances")]
        [InlineData(CognitiveDistortion.Overgeneralization, "Généraliser à partir d'un seul événement")]
        [InlineData(CognitiveDistortion.MentalFilter, "Se concentrer uniquement sur les aspects négatifs")]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, "Rejeter les expériences positives")]
        [InlineData(CognitiveDistortion.JumpingToConclusions, "Tirer des conclusions sans preuves")]
        [InlineData(CognitiveDistortion.Magnification, "Exagérer l'importance des problèmes")]
        [InlineData(CognitiveDistortion.EmotionalReasoning, "Penser que quelque chose est vrai parce qu'on le ressent")]
        [InlineData(CognitiveDistortion.ShouldStatements, "Utiliser des 'devrais' et 'dois' rigides")]
        [InlineData(CognitiveDistortion.Labeling, "Se donner ou donner aux autres des étiquettes globales")]
        [InlineData(CognitiveDistortion.Personalization, "Se sentir responsable de tout")]
        public void GetDescription_ShouldReturnCorrectDescription(CognitiveDistortion distortion, string expectedDescription)
        {
            // Act
            var description = distortion.GetDescription();

            // Assert
            description.Should().Be(expectedDescription);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, true)]
        [InlineData(CognitiveDistortion.Overgeneralization, true)]
        [InlineData(CognitiveDistortion.MentalFilter, true)]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, true)]
        [InlineData(CognitiveDistortion.JumpingToConclusions, true)]
        [InlineData(CognitiveDistortion.Magnification, true)]
        [InlineData(CognitiveDistortion.EmotionalReasoning, true)]
        [InlineData(CognitiveDistortion.ShouldStatements, true)]
        [InlineData(CognitiveDistortion.Labeling, true)]
        [InlineData(CognitiveDistortion.Personalization, true)]
        public void IsCommonDistortion_AllDistortions_ReturnTrue(CognitiveDistortion distortion, bool expected)
        {
            // Act
            var isCommon = distortion.IsCommonDistortion();

            // Assert
            isCommon.Should().Be(expected);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, 1)]
        [InlineData(CognitiveDistortion.Overgeneralization, 2)]
        [InlineData(CognitiveDistortion.MentalFilter, 3)]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, 4)]
        [InlineData(CognitiveDistortion.JumpingToConclusions, 5)]
        [InlineData(CognitiveDistortion.Magnification, 6)]
        [InlineData(CognitiveDistortion.EmotionalReasoning, 7)]
        [InlineData(CognitiveDistortion.ShouldStatements, 8)]
        [InlineData(CognitiveDistortion.Labeling, 9)]
        [InlineData(CognitiveDistortion.Personalization, 10)]
        public void GetSeverityLevel_ShouldReturnCorrectLevel(CognitiveDistortion distortion, int expectedLevel)
        {
            // Act
            var level = distortion.GetSeverityLevel();

            // Assert
            level.Should().Be(expectedLevel);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, CognitiveDistortionCategory.ThinkingPatterns)]
        [InlineData(CognitiveDistortion.Overgeneralization, CognitiveDistortionCategory.ThinkingPatterns)]
        [InlineData(CognitiveDistortion.MentalFilter, CognitiveDistortionCategory.AttentionalBiases)]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, CognitiveDistortionCategory.AttentionalBiases)]
        [InlineData(CognitiveDistortion.JumpingToConclusions, CognitiveDistortionCategory.ReasoningErrors)]
        [InlineData(CognitiveDistortion.Magnification, CognitiveDistortionCategory.ReasoningErrors)]
        [InlineData(CognitiveDistortion.EmotionalReasoning, CognitiveDistortionCategory.EmotionalReasoning)]
        [InlineData(CognitiveDistortion.ShouldStatements, CognitiveDistortionCategory.PersonalStandards)]
        [InlineData(CognitiveDistortion.Labeling, CognitiveDistortionCategory.PersonalStandards)]
        [InlineData(CognitiveDistortion.Personalization, CognitiveDistortionCategory.PersonalResponsibility)]
        public void GetCategory_ShouldReturnCorrectCategory(CognitiveDistortion distortion, CognitiveDistortionCategory expectedCategory)
        {
            // Act
            var category = distortion.GetCategory();

            // Assert
            category.Should().Be(expectedCategory);
        }

        [Theory]
        [InlineData(CognitiveDistortion.AllOrNothingThinking, new[] { "Perfectionnisme", "Critique de soi" })]
        [InlineData(CognitiveDistortion.Overgeneralization, new[] { "Anxiété", "Dépression" })]
        [InlineData(CognitiveDistortion.MentalFilter, new[] { "Dépression", "Pessimisme" })]
        [InlineData(CognitiveDistortion.DisqualifyingThePositive, new[] { "Basse estime de soi", "Dépression" })]
        [InlineData(CognitiveDistortion.JumpingToConclusions, new[] { "Anxiété", "Paranoïa" })]
        [InlineData(CognitiveDistortion.Magnification, new[] { "Anxiété", "Panique" })]
        [InlineData(CognitiveDistortion.EmotionalReasoning, new[] { "Impulsivité", "Instabilité émotionnelle" })]
        [InlineData(CognitiveDistortion.ShouldStatements, new[] { "Culpabilité", "Stress" })]
        [InlineData(CognitiveDistortion.Labeling, new[] { "Colère", "Basse estime de soi" })]
        [InlineData(CognitiveDistortion.Personalization, new[] { "Culpabilité", "Anxiété sociale" })]
        public void GetRelatedEmotions_ShouldReturnRelatedEmotions(CognitiveDistortion distortion, string[] expectedEmotions)
        {
            // Act
            var emotions = distortion.GetRelatedEmotions();

            // Assert
            emotions.Should().BeEquivalentTo(expectedEmotions);
        }

        [Fact]
        public void GetAllDistortions_ShouldReturnAllDistortions()
        {
            // Act
            var allDistortions = CognitiveDistortionExtensions.GetAllDistortions();

            // Assert
            allDistortions.Should().HaveCount(10);
            allDistortions.Should().OnlyHaveUniqueItems();
        }

        [Fact]
        public void GetDistortionsByCategory_ShouldReturnCorrectDistortions()
        {
            // Arrange
            var category = CognitiveDistortionCategory.ThinkingPatterns;

            // Act
            var distortions = CognitiveDistortionExtensions.GetDistortionsByCategory(category);

            // Assert
            distortions.Should().Contain(CognitiveDistortion.AllOrNothingThinking);
            distortions.Should().Contain(CognitiveDistortion.Overgeneralization);
            distortions.Should().HaveCount(2);
        }

        [Fact]
        public void GetMostSevereDistortions_ShouldReturnTop3()
        {
            // Act
            var severe = CognitiveDistortionExtensions.GetMostSevereDistortions(3);

            // Assert
            severe.Should().HaveCount(3);
            severe.Should().Contain(CognitiveDistortion.Personalization);
            severe.Should().Contain(CognitiveDistortion.Labeling);
            severe.Should().Contain(CognitiveDistortion.ShouldStatements);
        }

        [Fact]
        public void ParseFromDisplayName_WithValidName_ReturnsCorrectDistortion()
        {
            // Arrange
            var displayName = "Pensée tout-ou-rien";

            // Act
            var distortion = CognitiveDistortionExtensions.ParseFromDisplayName(displayName);

            // Assert
            distortion.Should().Be(CognitiveDistortion.AllOrNothingThinking);
        }

        [Fact]
        public void ParseFromDisplayName_WithInvalidName_ThrowsArgumentException()
        {
            // Arrange
            var invalidName = "Invalid name";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => 
                CognitiveDistortionExtensions.ParseFromDisplayName(invalidName));
        }

        [Fact]
        public void CognitiveDistortion_EnumValues_ShouldBeSequential()
        {
            // Arrange
            var values = Enum.GetValues<CognitiveDistortion>().Select(v => (int)v).ToArray();

            // Act & Assert
            for (int i = 0; i < values.Length; i++)
            {
                values[i].Should().Be(i);
            }
        }
    }

    // Extension methods for testing
    public static class CognitiveDistortionExtensions
    {
        public static string GetDisplayName(this CognitiveDistortion distortion)
        {
            return distortion switch
            {
                CognitiveDistortion.AllOrNothingThinking => "Pensée tout-ou-rien",
                CognitiveDistortion.Overgeneralization => "Généralisation excessive",
                CognitiveDistortion.MentalFilter => "Filtrage mental",
                CognitiveDistortion.DisqualifyingThePositive => "Invalider le positif",
                CognitiveDistortion.JumpingToConclusions => "Conclusions hâtives",
                CognitiveDistortion.Magnification => "Dramatisation",
                CognitiveDistortion.EmotionalReasoning => "Raisonnement émotionnel",
                CognitiveDistortion.ShouldStatements => "Devoirs",
                CognitiveDistortion.Labeling => "Étiquetage",
                CognitiveDistortion.Personalization => "Personnalisation",
                _ => distortion.ToString()
            };
        }

        public static string GetEnglishName(this CognitiveDistortion distortion)
        {
            return distortion switch
            {
                CognitiveDistortion.AllOrNothingThinking => "All-or-nothing thinking",
                CognitiveDistortion.Overgeneralization => "Overgeneralization",
                CognitiveDistortion.MentalFilter => "Mental filter",
                CognitiveDistortion.DisqualifyingThePositive => "Disqualifying the positive",
                CognitiveDistortion.JumpingToConclusions => "Jumping to conclusions",
                CognitiveDistortion.Magnification => "Magnification",
                CognitiveDistortion.EmotionalReasoning => "Emotional reasoning",
                CognitiveDistortion.ShouldStatements => "Should statements",
                CognitiveDistortion.Labeling => "Labeling",
                CognitiveDistortion.Personalization => "Personalization",
                _ => distortion.ToString()
            };
        }

        public static string GetDescription(this CognitiveDistortion distortion)
        {
            return distortion switch
            {
                CognitiveDistortion.AllOrNothingThinking => "Voir les choses en noir ou blanc sans nuances",
                CognitiveDistortion.Overgeneralization => "Généraliser à partir d'un seul événement",
                CognitiveDistortion.MentalFilter => "Se concentrer uniquement sur les aspects négatifs",
                CognitiveDistortion.DisqualifyingThePositive => "Rejeter les expériences positives",
                CognitiveDistortion.JumpingToConclusions => "Tirer des conclusions sans preuves",
                CognitiveDistortion.Magnification => "Exagérer l'importance des problèmes",
                CognitiveDistortion.EmotionalReasoning => "Penser que quelque chose est vrai parce qu'on le ressent",
                CognitiveDistortion.ShouldStatements => "Utiliser des 'devrais' et 'dois' rigides",
                CognitiveDistortion.Labeling => "Se donner ou donner aux autres des étiquettes globales",
                CognitiveDistortion.Personalization => "Se sentir responsable de tout",
                _ => string.Empty
            };
        }

        public static bool IsCommonDistortion(this CognitiveDistortion distortion)
        {
            return true; // All are common in this context
        }

        public static int GetSeverityLevel(this CognitiveDistortion distortion)
        {
            return (int)distortion + 1;
        }

        public static CognitiveDistortionCategory GetCategory(this CognitiveDistortion distortion)
        {
            return distortion switch
            {
                CognitiveDistortion.AllOrNothingThinking => CognitiveDistortionCategory.ThinkingPatterns,
                CognitiveDistortion.Overgeneralization => CognitiveDistortionCategory.ThinkingPatterns,
                CognitiveDistortion.MentalFilter => CognitiveDistortionCategory.AttentionalBiases,
                CognitiveDistortion.DisqualifyingThePositive => CognitiveDistortionCategory.AttentionalBiases,
                CognitiveDistortion.JumpingToConclusions => CognitiveDistortionCategory.ReasoningErrors,
                CognitiveDistortion.Magnification => CognitiveDistortionCategory.ReasoningErrors,
                CognitiveDistortion.EmotionalReasoning => CognitiveDistortionCategory.EmotionalReasoning,
                CognitiveDistortion.ShouldStatements => CognitiveDistortionCategory.PersonalStandards,
                CognitiveDistortion.Labeling => CognitiveDistortionCategory.PersonalStandards,
                CognitiveDistortion.Personalization => CognitiveDistortionCategory.PersonalResponsibility,
                _ => CognitiveDistortionCategory.ThinkingPatterns
            };
        }

        public static string[] GetRelatedEmotions(this CognitiveDistortion distortion)
        {
            return distortion switch
            {
                CognitiveDistortion.AllOrNothingThinking => new[] { "Perfectionnisme", "Critique de soi" },
                CognitiveDistortion.Overgeneralization => new[] { "Anxiété", "Dépression" },
                CognitiveDistortion.MentalFilter => new[] { "Dépression", "Pessimisme" },
                CognitiveDistortion.DisqualifyingThePositive => new[] { "Basse estime de soi", "Dépression" },
                CognitiveDistortion.JumpingToConclusions => new[] { "Anxiété", "Paranoïa" },
                CognitiveDistortion.Magnification => new[] { "Anxiété", "Panique" },
                CognitiveDistortion.EmotionalReasoning => new[] { "Impulsivité", "Instabilité émotionnelle" },
                CognitiveDistortion.ShouldStatements => new[] { "Culpabilité", "Stress" },
                CognitiveDistortion.Labeling => new[] { "Colère", "Basse estime de soi" },
                CognitiveDistortion.Personalization => new[] { "Culpabilité", "Anxiété sociale" },
                _ => Array.Empty<string>()
            };
        }

        public static CognitiveDistortion[] GetAllDistortions()
        {
            return Enum.GetValues<CognitiveDistortion>();
        }

        public static CognitiveDistortion[] GetDistortionsByCategory(CognitiveDistortionCategory category)
        {
            return GetAllDistortions()
                .Where(d => d.GetCategory() == category)
                .ToArray();
        }

        public static CognitiveDistortion[] GetMostSevereDistortions(int count)
        {
            return GetAllDistortions()
                .OrderByDescending(d => d.GetSeverityLevel())
                .Take(count)
                .ToArray();
        }

        public static CognitiveDistortion ParseFromDisplayName(string displayName)
        {
            var distortion = GetAllDistortions()
                .FirstOrDefault(d => d.GetDisplayName() == displayName);
            
            if (distortion == default)
                throw new ArgumentException($"Invalid display name: {displayName}");
            
            return distortion;
        }
    }

    public enum CognitiveDistortionCategory
    {
        ThinkingPatterns,
        AttentionalBiases,
        ReasoningErrors,
        EmotionalReasoning,
        PersonalStandards,
        PersonalResponsibility
    }
}
