using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Domain.Physiology;
using Life.Domain.Interfaces;
using Mapster;

namespace Life.Application.Services
{
    public class SleepArchitectureService : ISleepArchitectureService
    {
        private readonly ISleepArchitectureRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public SleepArchitectureService(ISleepArchitectureRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult<SleepArchitectureDto>> CreateSleepAsync(CreateSleepArchitectureDto dto)
        {
            try
            {
                var sleep = new SleepArchitecture(
                    dto.BedTime,
                    dto.WakeTime,
                    dto.DeepSleep,
                    dto.REMSleep,
                    dto.LightSleep,
                    dto.AwakeDuration);

                await _repository.AddAsync(sleep);
                await _unitOfWork.SaveChangesAsync();

                var result = sleep.Adapt<SleepArchitectureDto>();
                return ServiceResult<SleepArchitectureDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<SleepArchitectureDto>.Fail($"Failed to create sleep architecture: {ex.Message}");
            }
        }

        public async Task<ServiceResult<SleepArchitectureDto>> GetSleepAsync(Guid id)
        {
            try
            {
                var sleep = await _repository.GetByIdAsync(id);
                if (sleep == null)
                    return ServiceResult<SleepArchitectureDto>.Fail("Sleep architecture not found");

                var result = sleep.Adapt<SleepArchitectureDto>();
                return ServiceResult<SleepArchitectureDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<SleepArchitectureDto>.Fail($"Failed to retrieve sleep architecture: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<SleepArchitectureDto>>> GetSleepByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sleeps = await _repository.GetByDateRangeAsync(startDate, endDate);
                var result = sleeps.Adapt<IEnumerable<SleepArchitectureDto>>();
                return ServiceResult<IEnumerable<SleepArchitectureDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<SleepArchitectureDto>>.Fail($"Failed to retrieve sleep records: {ex.Message}");
            }
        }

        public async Task<ServiceResult<SleepArchitectureDto>> UpdateSleepAsync(Guid id, UpdateSleepArchitectureDto dto)
        {
            try
            {
                var sleep = await _repository.GetByIdAsync(id);
                if (sleep == null)
                    return ServiceResult<SleepArchitectureDto>.Fail("Sleep architecture not found");

                // Since SleepArchitecture is immutable, we cannot update it
                // This is a limitation of the domain model
                // For now, return a failure message
                return ServiceResult<SleepArchitectureDto>.Fail("Sleep records cannot be updated after creation");
            }
            catch (Exception ex)
            {
                return ServiceResult<SleepArchitectureDto>.Fail($"Failed to update sleep architecture: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteSleepAsync(Guid id)
        {
            try
            {
                var sleep = await _repository.GetByIdAsync(id);
                if (sleep == null)
                    return ServiceResult.Fail("Sleep architecture not found");

                _repository.Delete(sleep);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Ok("Sleep architecture deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Failed to delete sleep architecture: {ex.Message}");
            }
        }

        public async Task<ServiceResult<SleepArchitectureDto>> GetLatestSleepAsync()
        {
            try
            {
                var sleep = await _repository.GetLatestAsync();
                if (sleep == null)
                    return ServiceResult<SleepArchitectureDto>.Fail("No sleep records found");

                var result = sleep.Adapt<SleepArchitectureDto>();
                return ServiceResult<SleepArchitectureDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<SleepArchitectureDto>.Fail($"Failed to retrieve latest sleep: {ex.Message}");
            }
        }

        public async Task<ServiceResult<SleepAnalyticsDto>> GetSleepAnalyticsAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sleeps = await _repository.GetByDateRangeAsync(startDate, endDate);
                
                if (!sleeps.Any())
                    return ServiceResult<SleepAnalyticsDto>.Fail("No sleep records found in the specified range");

                var totalSleepRecords = sleeps.Count();
                var averageTotalSleep = TimeSpan.FromTicks((long)sleeps.Average(s => s.TotalSleep.Ticks));
                var averageTimeInBed = TimeSpan.FromTicks((long)sleeps.Average(s => s.TimeInBed.Ticks));
                var averageRecoveryScore = sleeps.Average(s => s.CalculateRecoveryScore());

                var recoveryScoreTrend = sleeps
                    .OrderBy(s => s.BedTime)
                    .Select((s, index) => new { Day = index + 1, RecoveryScore = s.CalculateRecoveryScore() })
                    .ToDictionary(x => $"Day {x.Day}", x => x.RecoveryScore);

                var bestSleepDuration = sleeps.Max(s => s.TotalSleep);
                var worstSleepDuration = sleeps.Min(s => s.TotalSleep);
                var highestRecoveryScore = sleeps.Max(s => s.CalculateRecoveryScore());
                var lowestRecoveryScore = sleeps.Min(s => s.CalculateRecoveryScore());

                var analytics = new SleepAnalyticsDto
                {
                    TotalSleepRecords = totalSleepRecords,
                    AverageTotalSleep = averageTotalSleep,
                    AverageTimeInBed = averageTimeInBed,
                    AverageSleepEfficiency = 0,
                    AverageRecoveryScore = averageRecoveryScore,
                    AverageDeepSleepPercentage = 0,
                    AverageREMSleepPercentage = 0,
                    AverageSleepByDayOfWeek = new Dictionary<string, double>(),
                    RecoveryScoreTrend = recoveryScoreTrend,
                    BestSleepDuration = bestSleepDuration,
                    WorstSleepDuration = worstSleepDuration,
                    HighestRecoveryScore = highestRecoveryScore,
                    LowestRecoveryScore = lowestRecoveryScore
                };

                return ServiceResult<SleepAnalyticsDto>.Ok(analytics);
            }
            catch (Exception ex)
            {
                return ServiceResult<SleepAnalyticsDto>.Fail($"Failed to generate sleep analytics: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<SleepArchitectureDto>>> GetBestRecoverySleepsAsync(int count = 10)
        {
            try
            {
                var sleeps = await _repository.GetBestRecoverySleepsAsync(count);
                var result = sleeps.Adapt<IEnumerable<SleepArchitectureDto>>();
                return ServiceResult<IEnumerable<SleepArchitectureDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<SleepArchitectureDto>>.Fail($"Failed to retrieve best recovery sleeps: {ex.Message}");
            }
        }

        public async Task<ServiceResult<double>> GetAverageSleepEfficiencyAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sleeps = await _repository.GetByDateRangeAsync(startDate, endDate);
                
                if (!sleeps.Any())
                    return ServiceResult<double>.Fail("No sleep records found in the specified range");

                var averageEfficiency = sleeps.Average(s => s.CalculateRecoveryScore());
                return ServiceResult<double>.Ok(averageEfficiency);
            }
            catch (Exception ex)
            {
                return ServiceResult<double>.Fail($"Failed to calculate average sleep efficiency: {ex.Message}");
            }
        }
    }
}
