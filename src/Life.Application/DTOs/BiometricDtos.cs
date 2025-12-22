using System;

namespace Life.Application.DTOs
{
    public class BiometricDto
    {
        public Guid Id { get; set; }
        public int Hrv { get; set; }
        public int RestingHeartRate { get; set; }
        public double? Vo2Max { get; set; }
        public double? BodyFatPercentage { get; set; }
        public DateTime RecordedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBiometricDto
    {
        public int Hrv { get; set; }
        public int RestingHeartRate { get; set; }
        public double? Vo2Max { get; set; }
        public double? BodyFatPercentage { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }

    public class UpdateBiometricDto
    {
        public Guid Id { get; set; }
        public int? Hrv { get; set; }
        public int? RestingHeartRate { get; set; }
        public double? Vo2Max { get; set; }
        public double? BodyFatPercentage { get; set; }
    }
}
