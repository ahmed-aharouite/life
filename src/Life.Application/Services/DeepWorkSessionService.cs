using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Domain.Professional;
using Life.Domain.Interfaces;
using Mapster;

namespace Life.Application.Services
{
    public class DeepWorkSessionService : IDeepWorkSessionService
    {
        private readonly IDeepWorkSessionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeepWorkSessionService(IDeepWorkSessionRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult<DeepWorkSessionDto>> CreateSessionAsync(CreateDeepWorkSessionDto dto)
        {
            try
            {
                var session = new DeepWorkSession(
                    dto.ChallengeLevel,
                    dto.SkillLevel,
                    dto.Description);

                await _repository.AddAsync(session);
                await _unitOfWork.SaveChangesAsync();

                var result = session.Adapt<DeepWorkSessionDto>();
                return ServiceResult<DeepWorkSessionDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<DeepWorkSessionDto>.Fail($"Failed to create deep work session: {ex.Message}");
            }
        }

        public async Task<ServiceResult<DeepWorkSessionDto>> GetSessionAsync(Guid id)
        {
            try
            {
                var session = await _repository.GetByIdAsync(id);
                if (session == null)
                    return ServiceResult<DeepWorkSessionDto>.Fail("Deep work session not found");

                var result = session.Adapt<DeepWorkSessionDto>();
                return ServiceResult<DeepWorkSessionDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<DeepWorkSessionDto>.Fail($"Failed to retrieve deep work session: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sessions = await _repository.GetByDateRangeAsync(startDate, endDate);
                var result = sessions.Adapt<IEnumerable<DeepWorkSessionDto>>();
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Fail($"Failed to retrieve sessions: {ex.Message}");
            }
        }

        public async Task<ServiceResult<DeepWorkSessionDto>> UpdateSessionAsync(Guid id, UpdateDeepWorkSessionDto dto)
        {
            try
            {
                var session = await _repository.GetByIdAsync(id);
                if (session == null)
                    return ServiceResult<DeepWorkSessionDto>.Fail("Deep work session not found");

                if (dto.ChallengeLevel.HasValue)
                    session.UpdateChallengeLevel(dto.ChallengeLevel.Value);

                if (dto.SkillLevel.HasValue)
                    session.UpdateSkillLevel(dto.SkillLevel.Value);

                if (!string.IsNullOrEmpty(dto.Description))
                    session.UpdateDescription(dto.Description);

                await _unitOfWork.SaveChangesAsync();

                var result = session.Adapt<DeepWorkSessionDto>();
                return ServiceResult<DeepWorkSessionDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<DeepWorkSessionDto>.Fail($"Failed to update deep work session: {ex.Message}");
            }
        }

        public async Task<ServiceResult> EndSessionAsync(Guid id, EndSessionDto dto)
        {
            try
            {
                var session = await _repository.GetByIdAsync(id);
                if (session == null)
                    return ServiceResult.Fail("Deep work session not found");

                session.EndSession();
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Ok("Deep work session ended successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Failed to end deep work session: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteSessionAsync(Guid id)
        {
            try
            {
                var session = await _repository.GetByIdAsync(id);
                if (session == null)
                    return ServiceResult.Fail("Deep work session not found");

                _repository.Delete(session);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Ok("Deep work session deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Failed to delete deep work session: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetIncompleteSessionsAsync()
        {
            try
            {
                var sessions = await _repository.GetIncompleteSessionsAsync();
                var result = sessions.Adapt<IEnumerable<DeepWorkSessionDto>>();
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Fail($"Failed to retrieve incomplete sessions: {ex.Message}");
            }
        }

        public async Task<ServiceResult<DeepWorkSessionAnalyticsDto>> GetAnalyticsAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sessions = await _repository.GetByDateRangeAsync(startDate, endDate);
                
                var totalSessions = sessions.Count();
                var totalDuration = TimeSpan.FromTicks(sessions.Where(s => s.Duration.HasValue).Sum(s => s.Duration!.Value.Ticks));
                var averageDuration = totalSessions > 0 ? 
                    TimeSpan.FromTicks((long)(totalDuration.Ticks / totalSessions)) : TimeSpan.Zero;
                
                var averageFlowPotential = totalSessions > 0 ? 
                    sessions.Average(s => s.FlowPotential) : 0;
                
                var optimalFlowSessions = sessions.Count(s => s.WasFlowLikely());
                var optimalFlowPercentage = totalSessions > 0 ? 
                    (double)optimalFlowSessions / totalSessions * 100 : 0;

                var sessionsByDayOfWeek = sessions
                    .GroupBy(s => s.StartTime.DayOfWeek.ToString())
                    .ToDictionary(g => g.Key, g => g.Count());

                var averageFlowByHour = sessions
                    .GroupBy(s => s.StartTime.Hour)
                    .ToDictionary(g => g.Key.ToString(), g => g.Average(s => s.FlowPotential));

                var analytics = new DeepWorkSessionAnalyticsDto
                {
                    TotalSessions = totalSessions,
                    TotalDuration = totalDuration,
                    AverageDuration = averageDuration,
                    AverageFlowPotential = averageFlowPotential,
                    OptimalFlowSessions = optimalFlowSessions,
                    OptimalFlowPercentage = optimalFlowPercentage,
                    SessionsByDayOfWeek = sessionsByDayOfWeek,
                    AverageFlowByHour = averageFlowByHour
                };

                return ServiceResult<DeepWorkSessionAnalyticsDto>.Ok(analytics);
            }
            catch (Exception ex)
            {
                return ServiceResult<DeepWorkSessionAnalyticsDto>.Fail($"Failed to generate analytics: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<DeepWorkSessionDto>>> GetOptimalFlowSessionsAsync()
        {
            try
            {
                var sessions = await _repository.GetOptimalFlowSessionsAsync();
                var result = sessions.Adapt<IEnumerable<DeepWorkSessionDto>>();
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<DeepWorkSessionDto>>.Fail($"Failed to retrieve optimal flow sessions: {ex.Message}");
            }
        }
    }
}
