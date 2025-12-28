using System;
using System.Collections.Generic;
using Life.Domain.Psychology;

namespace Life.Application.DTOs
{
    public class CbtJournalEntryDto
    {
        public Guid Id { get; set; }
        public required string Trigger { get; set; }
        public required string AutomaticThought { get; set; }
        public CognitiveDistortion? Distortion { get; set; }
        public required string RationalResponse { get; set; }
        public required EmotionalCoordinatesDto MoodBefore { get; set; }
        public required EmotionalCoordinatesDto MoodAfter { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateCbtJournalEntryDto
    {
        public required string Trigger { get; set; }
        public required string AutomaticThought { get; set; }
        public CognitiveDistortion? Distortion { get; set; }
        public required string RationalResponse { get; set; }
        public required EmotionalCoordinatesDto MoodBefore { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class UpdateCbtJournalEntryDto
    {
        public Guid Id { get; set; }
        public required string Trigger { get; set; }
        public required string AutomaticThought { get; set; }
        public CognitiveDistortion? Distortion { get; set; }
        public required string RationalResponse { get; set; }
        public required EmotionalCoordinatesDto MoodAfter { get; set; }
    }

    public class EmotionalCoordinatesDto
    {
        public double Valence { get; set; }
        public double Arousal { get; set; }
    }

    public class CbtJournalEntrySummaryDto
    {
        public int TotalEntries { get; set; }
        public int EntriesThisWeek { get; set; }
        public int EntriesThisMonth { get; set; }
        public required Dictionary<CognitiveDistortion, int> DistortionFrequency { get; set; }
        public double AverageImprovementScore { get; set; }
    }
}
