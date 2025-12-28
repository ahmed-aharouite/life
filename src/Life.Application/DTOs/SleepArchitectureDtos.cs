using System;
using System.Collections.Generic;

namespace Life.Application.DTOs
{
    public class SleepArchitectureDto
    {
        public Guid Id { get; set; }
        public TimeSpan DeepSleepDuration { get; set; }
        public TimeSpan RemSleepDuration { get; set; }
        public TimeSpan LightSleepDuration { get; set; }
        public TimeSpan AwakeDuration { get; set; }
        public TimeSpan TotalSleep { get; set; }
        public TimeSpan TimeInBed { get; set; }
        public DateTime BedTime { get; set; }
        public DateTime WakeTime { get; set; }
    }

    public class CreateSleepArchitectureDto
    {
        public TimeSpan DeepSleep { get; set; }
        public TimeSpan REMSleep { get; set; }
        public TimeSpan LightSleep { get; set; }
        public TimeSpan AwakeDuration { get; set; }
        public DateTime BedTime { get; set; }
        public DateTime WakeTime { get; set; }
    }

    public class UpdateSleepArchitectureDto
    {
        public Guid Id { get; set; }
        public TimeSpan? DeepSleep { get; set; }
        public TimeSpan? REMSleep { get; set; }
        public TimeSpan? LightSleep { get; set; }
        public TimeSpan? AwakeTime { get; set; }
        public DateTime? BedTime { get; set; }
        public DateTime? WakeTime { get; set; }
    }

    public class SleepAnalyticsDto
    {
        public int TotalSleepRecords { get; set; }
        public TimeSpan AverageTotalSleep { get; set; }
        public TimeSpan AverageTimeInBed { get; set; }
        public double AverageSleepEfficiency { get; set; }
        public double AverageRecoveryScore { get; set; }
        public double AverageDeepSleepPercentage { get; set; }
        public double AverageREMSleepPercentage { get; set; }
        public required Dictionary<string, double> AverageSleepByDayOfWeek { get; set; }
        public required Dictionary<string, double> RecoveryScoreTrend { get; set; }
        public TimeSpan BestSleepDuration { get; set; }
        public TimeSpan WorstSleepDuration { get; set; }
        public double HighestRecoveryScore { get; set; }
        public double LowestRecoveryScore { get; set; }
    }

    public class SleepSummaryDto
    {
        public int SleepRecordsThisWeek { get; set; }
        public TimeSpan AverageSleepThisWeek { get; set; }
        public double AverageRecoveryScoreThisWeek { get; set; }
        public DateTime LastSleepDate { get; set; }
        public double SleepConsistencyScore { get; set; }
        public bool IsSleepPatternImproving { get; set; }
    }
}
