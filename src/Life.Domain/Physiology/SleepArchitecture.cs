using System;
using System.Collections.Generic;
using Life.Domain.Common;

namespace Life.Domain.Physiology
{
    public class SleepArchitecture : ValueObject
    {
        public DateTime BedTime { get; private set; }
        public DateTime WakeTime { get; private set; }
        public TimeSpan DeepSleepDuration { get; private set; }
        public TimeSpan RemSleepDuration { get; private set; }
        public TimeSpan LightSleepDuration { get; private set; }
        public TimeSpan AwakeDuration { get; private set; }

        public TimeSpan TotalSleep => DeepSleepDuration + RemSleepDuration + LightSleepDuration;
        public TimeSpan TimeInBed => WakeTime - BedTime;

        private SleepArchitecture() { }

        public SleepArchitecture(DateTime bedTime, DateTime wakeTime, 
            TimeSpan deepSleep, TimeSpan remSleep, TimeSpan lightSleep, TimeSpan awakeDuration)
        {
            if (wakeTime <= bedTime)
                throw new DomainException("Wake time must be after bed time.");

            if (deepSleep.TotalMinutes < 0 || remSleep.TotalMinutes < 0 || 
                lightSleep.TotalMinutes < 0 || awakeDuration.TotalMinutes < 0)
                throw new DomainException("Durations cannot be negative.");

            BedTime = bedTime;
            WakeTime = wakeTime;
            DeepSleepDuration = deepSleep;
            RemSleepDuration = remSleep;
            LightSleepDuration = lightSleep;
            AwakeDuration = awakeDuration;

            ValidateSleepArchitecture();
        }

        private void ValidateSleepArchitecture()
        {
            var calculatedTotalSleep = DeepSleepDuration + RemSleepDuration + LightSleepDuration;
            var timeInBed = TimeInBed;
            
            // Allow 5-minute tolerance for floating point arithmetic
            var tolerance = TimeSpan.FromMinutes(5);
            var minAllowed = timeInBed - tolerance;
            var maxAllowed = timeInBed + tolerance;

            if (calculatedTotalSleep < minAllowed || calculatedTotalSleep > maxAllowed)
            {
                throw new DomainException(
                    $"Total sleep time ({calculatedTotalSleep.TotalHours:F2}h) " +
                    $"does not match time in bed ({timeInBed.TotalHours:F2}h) within 5-minute tolerance.");
            }
        }

        public double CalculateRecoveryScore()
        {
            var totalSleepMinutes = TotalSleep.TotalMinutes;
            if (totalSleepMinutes <= 0) return 0;

            var recoveryScore = ((DeepSleepDuration.TotalMinutes * 1.2) + 
                               (RemSleepDuration.TotalMinutes * 1.0)) / 
                               totalSleepMinutes * 100;

            // Clamp between 0 and 100
            return Math.Max(0, Math.Min(100, recoveryScore));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return BedTime;
            yield return WakeTime;
            yield return DeepSleepDuration;
            yield return RemSleepDuration;
            yield return LightSleepDuration;
            yield return AwakeDuration;
        }
    }
}
