using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;

namespace Life.Application.Interfaces
{
    public interface ISleepArchitectureService
    {
        Task<ServiceResult<SleepArchitectureDto>> CreateSleepAsync(CreateSleepArchitectureDto dto);
        Task<ServiceResult<SleepArchitectureDto>> GetSleepAsync(Guid id);
        Task<ServiceResult<IEnumerable<SleepArchitectureDto>>> GetSleepByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<SleepArchitectureDto>> UpdateSleepAsync(Guid id, UpdateSleepArchitectureDto dto);
        Task<ServiceResult> DeleteSleepAsync(Guid id);
        Task<ServiceResult<SleepArchitectureDto>> GetLatestSleepAsync();
        Task<ServiceResult<SleepAnalyticsDto>> GetSleepAnalyticsAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<IEnumerable<SleepArchitectureDto>>> GetBestRecoverySleepsAsync(int count = 10);
        Task<ServiceResult<double>> GetAverageSleepEfficiencyAsync(DateTime startDate, DateTime endDate);
    }
}
