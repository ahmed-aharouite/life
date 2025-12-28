using System;
using System.Collections.Generic;

namespace Life.Application.DTOs
{
    public class DeepWorkSessionDto
    {
        public Guid Id { get; set; }
        public int ChallengeLevel { get; set; }
        public int SkillLevel { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public required string Description { get; set; }
        public bool IsActive { get; set; }
        public double FlowPotential { get; set; }
        public bool IsOptimalFlow { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateDeepWorkSessionDto
    {
        public int ChallengeLevel { get; set; }
        public int SkillLevel { get; set; }
        public required string Description { get; set; }
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
    }

    public class UpdateDeepWorkSessionDto
    {
        public Guid Id { get; set; }
        public int? ChallengeLevel { get; set; }
        public int? SkillLevel { get; set; }
        public string? Description { get; set; }
    }

    public class EndSessionDto
    {
        public DateTime EndTime { get; set; } = DateTime.UtcNow;
    }

    public class DeepWorkSessionAnalyticsDto
    {
        public int TotalSessions { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public TimeSpan AverageDuration { get; set; }
        public double AverageFlowPotential { get; set; }
        public int OptimalFlowSessions { get; set; }
        public double OptimalFlowPercentage { get; set; }
        public required Dictionary<string, int> SessionsByDayOfWeek { get; set; }
        public required Dictionary<string, double> AverageFlowByHour { get; set; }
    }

    public class DeepWorkSessionSummaryDto
    {
        public int SessionsThisWeek { get; set; }
        public TimeSpan TotalTimeThisWeek { get; set; }
        public double AverageFlowPotentialThisWeek { get; set; }
        public int ActiveSessions { get; set; }
        public DateTime LastSessionDate { get; set; }
    }
}
