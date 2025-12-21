using System;
using Life.Domain.Common;

namespace Life.Domain.Physiology
{
    public class BiometricSnapshot : Entity
    {
        // HRV (rMSSD) in milliseconds
        public int Hrv { get; private set; }
        
        // Resting Heart Rate in BPM
        public int RestingHeartRate { get; private set; }
        
        // VO2Max in ml/kg/min
        public double? Vo2Max { get; private set; }
        
        // Body fat percentage (0-100)
        public double? BodyFatPercentage { get; private set; }
        
        // Timestamp of when the biometrics were taken
        public DateTime RecordedAt { get; private set; }

        private BiometricSnapshot() { }

        public BiometricSnapshot(int hrv, int restingHeartRate, DateTime recordedAt, 
            double? vo2Max = null, double? bodyFatPercentage = null)
        {
            if (hrv < 0)
                throw new DomainException("HRV cannot be negative.");
                
            if (restingHeartRate < 30 || restingHeartRate > 220)
                throw new DomainException("Resting heart rate must be between 30 and 220 BPM.");
                
            if (vo2Max.HasValue && vo2Max < 0)
                throw new DomainException("VO2Max cannot be negative.");
                
            if (bodyFatPercentage.HasValue && (bodyFatPercentage < 0 || bodyFatPercentage > 100))
                throw new DomainException("Body fat percentage must be between 0 and 100.");

            Hrv = hrv;
            RestingHeartRate = restingHeartRate;
            Vo2Max = vo2Max;
            BodyFatPercentage = bodyFatPercentage;
            RecordedAt = recordedAt;
        }

        public void UpdateHrv(int newHrv)
        {
            if (newHrv < 0)
                throw new DomainException("HRV cannot be negative.");
                
            Hrv = newHrv;
            UpdateTimestamp();
        }

        public void UpdateRestingHeartRate(int newHeartRate)
        {
            if (newHeartRate < 30 || newHeartRate > 220)
                throw new DomainException("Resting heart rate must be between 30 and 220 BPM.");
                
            RestingHeartRate = newHeartRate;
            UpdateTimestamp();
        }

        public void UpdateVo2Max(double? newVo2Max)
        {
            if (newVo2Max.HasValue && newVo2Max < 0)
                throw new DomainException("VO2Max cannot be negative.");
                
            Vo2Max = newVo2Max;
            UpdateTimestamp();
        }

        public void UpdateBodyFatPercentage(double? newBodyFatPercentage)
        {
            if (newBodyFatPercentage.HasValue && (newBodyFatPercentage < 0 || newBodyFatPercentage > 100))
                throw new DomainException("Body fat percentage must be between 0 and 100.");
                
            BodyFatPercentage = newBodyFatPercentage;
            UpdateTimestamp();
        }
    }
}
