using System;
using System.ComponentModel.DataAnnotations;
using Life.Domain.Common;

namespace Life.Domain.Psychology
{
    public class CbtJournalEntry : Entity
    {
        // The situation or event that triggered the thought
        [Required, MaxLength(1000)]
        public string Trigger { get; private set; }
        
        // The automatic thought that arose
        [Required, MaxLength(1000)]
        public string AutomaticThought { get; private set; }
        
        // The cognitive distortion identified
        public CognitiveDistortion Distortion { get; private set; }
        
        // The rational response to the automatic thought
        [Required, MaxLength(1000)]
        public string RationalResponse { get; private set; }
        
        // Mood before and after the exercise
        public EmotionalCoordinates MoodBefore { get; private set; }
        public EmotionalCoordinates? MoodAfter { get; private set; }
        
        // When the entry was created
        public DateTime CreatedAt { get; private set; }
        
        // When the entry was last updated
        public DateTime? UpdatedAt { get; private set; }

        private CbtJournalEntry() { }

        public CbtJournalEntry(
            string trigger, 
            string automaticThought, 
            CognitiveDistortion distortion, 
            string rationalResponse, 
            EmotionalCoordinates moodBefore)
        {
            if (string.IsNullOrWhiteSpace(trigger))
                throw new DomainException("Trigger cannot be empty");
                
            if (string.IsNullOrWhiteSpace(automaticThought))
                throw new DomainException("Automatic thought cannot be empty");
                
            if (string.IsNullOrWhiteSpace(rationalResponse))
                throw new DomainException("Rational response cannot be empty");
                
            if (moodBefore == null)
                throw new DomainException("Mood before cannot be null");

            Trigger = trigger.Trim();
            AutomaticThought = automaticThought.Trim();
            Distortion = distortion;
            RationalResponse = rationalResponse.Trim();
            MoodBefore = moodBefore;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateMoodAfter(EmotionalCoordinates moodAfter)
        {
            MoodAfter = moodAfter ?? throw new DomainException("Mood after cannot be null");
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateEntry(
            string? trigger = null,
            string? automaticThought = null,
            CognitiveDistortion? distortion = null,
            string? rationalResponse = null,
            EmotionalCoordinates? moodBefore = null)
        {
            if (trigger != null) 
                Trigger = trigger.Trim();
                
            if (automaticThought != null) 
                AutomaticThought = automaticThought.Trim();
                
            if (distortion.HasValue) 
                Distortion = distortion.Value;
                
            if (rationalResponse != null) 
                RationalResponse = rationalResponse.Trim();
                
            if (moodBefore != null) 
                MoodBefore = moodBefore;
                
            UpdatedAt = DateTime.UtcNow;
        }

        public bool ShowsImprovement()
        {
            if (!MoodAfter.HasValue) return false;
            
            // Consider it an improvement if valence increased (moved toward positive)
            // or if arousal moved toward the middle (0.5) from either extreme
            var valenceImproved = MoodAfter.Value.Valence > MoodBefore.Valence;
            var arousalImproved = Math.Abs(MoodAfter.Value.Arousal - 0.5) < Math.Abs(MoodBefore.Arousal - 0.5);
            
            return valenceImproved || arousalImproved;
        }
    }
}
