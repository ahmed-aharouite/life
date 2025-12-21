using System;
using Life.Domain.Common;

namespace Life.Domain.Professional
{
    public class DeepWorkSession : Entity
    {
        // Challenge level from 1 to 10
        public int ChallengeLevel { get; private set; }
        
        // Skill level from 1 to 10
        public int SkillLevel { get; private set; }
        
        // Start and end times of the session
        public DateTime StartTime { get; private set; }
        public DateTime? EndTime { get; private set; }
        
        // Description of the deep work activity
        public string Description { get; private set; }
        
        // Calculated properties
        public TimeSpan? Duration => EndTime.HasValue ? EndTime.Value - StartTime : null;
        public bool IsInProgress => !EndTime.HasValue;
        public int FlowPotential => Math.Abs(ChallengeLevel - SkillLevel);

        private DeepWorkSession() { }

        public DeepWorkSession(int challengeLevel, int skillLevel, string description)
        {
            if (challengeLevel < 1 || challengeLevel > 10)
                throw new DomainException("Challenge level must be between 1 and 10");
                
            if (skillLevel < 1 || skillLevel > 10)
                throw new DomainException("Skill level must be between 1 and 10");
                
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("Description cannot be empty");

            ChallengeLevel = challengeLevel;
            SkillLevel = skillLevel;
            Description = description.Trim();
            StartTime = DateTime.UtcNow;
        }

        public void EndSession()
        {
            if (EndTime.HasValue)
                throw new DomainException("This session has already ended");
                
            EndTime = DateTime.UtcNow;
            UpdateTimestamp();
        }

        public bool WasFlowLikely()
        {
            // Flow is likely when challenge and skill levels are balanced
            // within 1 point of each other
            return Math.Abs(ChallengeLevel - SkillLevel) <= 1;
        }

        public void UpdateChallengeLevel(int newChallengeLevel)
        {
            if (newChallengeLevel < 1 || newChallengeLevel > 10)
                throw new DomainException("Challenge level must be between 1 and 10");
                
            ChallengeLevel = newChallengeLevel;
            UpdateTimestamp();
        }

        public void UpdateSkillLevel(int newSkillLevel)
        {
            if (newSkillLevel < 1 || newSkillLevel > 10)
                throw new DomainException("Skill level must be between 1 and 10");
                
            SkillLevel = newSkillLevel;
            UpdateTimestamp();
        }

        public void UpdateDescription(string newDescription)
        {
            if (string.IsNullOrWhiteSpace(newDescription))
                throw new DomainException("Description cannot be empty");
                
            Description = newDescription.Trim();
            UpdateTimestamp();
        }
    }
}
