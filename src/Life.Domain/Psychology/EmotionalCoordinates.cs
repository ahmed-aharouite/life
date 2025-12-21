using System;
using System.Collections.Generic;
using Life.Domain.Common;

namespace Life.Domain.Psychology
{
    public class EmotionalCoordinates : ValueObject
    {
        // Valence ranges from -1 (very negative) to 1 (very positive)
        public double Valence { get; private set; }
        
        // Arousal ranges from 0 (very low energy) to 1 (very high energy)
        public double Arousal { get; private set; }

        public EmotionalQuadrant Quadrant => DeriveQuadrant();

        private EmotionalCoordinates() { }

        public EmotionalCoordinates(double valence, double arousal)
        {
            if (valence < -1.0 || valence > 1.0)
                throw new DomainException("Valence must be between -1.0 and 1.0");
                
            if (arousal < 0.0 || arousal > 1.0)
                throw new DomainException("Arousal must be between 0.0 and 1.0");

            Valence = valence;
            Arousal = arousal;
        }

        public EmotionalQuadrant DeriveQuadrant()
        {
            if (Valence >= 0 && Arousal >= 0.5) return EmotionalQuadrant.Excited;
            if (Valence >= 0 && Arousal < 0.5) return EmotionalQuadrant.Calm;
            if (Valence < 0 && Arousal >= 0.5) return EmotionalQuadrant.Stressed;
            return EmotionalQuadrant.Depressed;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Valence;
            yield return Arousal;
        }
    }

    public enum EmotionalQuadrant
    {
        Excited,    // High Valence, High Arousal
        Calm,       // High Valence, Low Arousal
        Stressed,   // Low Valence, High Arousal
        Depressed   // Low Valence, Low Arousal
    }
}
