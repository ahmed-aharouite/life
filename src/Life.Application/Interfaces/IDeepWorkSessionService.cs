using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;

namespace Life.Application.Interfaces
{
    public interface IDeepWorkSessionService
    {
        Task<ServiceResult<DeepWorkSessionDto>> CreateSessionAsync(CreateDeepWorkSessionDto dto);
        Task<ServiceResult<DeepWorkSessionDto>> GetSessionAsync(Guid id);
        Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<DeepWorkSessionDto>> UpdateSessionAsync(Guid id, UpdateDeepWorkSessionDto dto);
        Task<ServiceResult> EndSessionAsync(Guid id, EndSessionDto dto);
        Task<ServiceResult> DeleteSessionAsync(Guid id);
        Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetIncompleteSessionsAsync();
        Task<ServiceResult<DeepWorkSessionAnalyticsDto>> GetAnalyticsAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetOptimalFlowSessionsAsync();
    }
}
