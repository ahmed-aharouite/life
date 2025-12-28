using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Domain.Psychology;
using Life.Domain.Interfaces;
using Mapster;

namespace Life.Application.Services
{
    public class CbtJournalService : ICbtJournalService
    {
        private readonly ICbtJournalEntryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CbtJournalService(ICbtJournalEntryRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult<CbtJournalEntryDto>> CreateEntryAsync(CreateCbtJournalEntryDto dto)
        {
            try
            {
                var moodBefore = new EmotionalCoordinates(dto.MoodBefore.Valence, dto.MoodBefore.Arousal);
                var entry = new CbtJournalEntry(
                    dto.Trigger,
                    dto.AutomaticThought,
                    dto.Distortion ?? CognitiveDistortion.Catastrophizing,
                    dto.RationalResponse,
                    moodBefore);

                await _repository.AddAsync(entry);
                await _unitOfWork.SaveChangesAsync();

                var result = entry.Adapt<CbtJournalEntryDto>();
                return ServiceResult<CbtJournalEntryDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<CbtJournalEntryDto>.Fail($"Failed to create CBT journal entry: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CbtJournalEntryDto>> GetEntryAsync(Guid id)
        {
            try
            {
                var entry = await _repository.GetByIdAsync(id);
                if (entry == null)
                    return ServiceResult<CbtJournalEntryDto>.Fail("CBT journal entry not found");

                var result = entry.Adapt<CbtJournalEntryDto>();
                return ServiceResult<CbtJournalEntryDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<CbtJournalEntryDto>.Fail($"Failed to retrieve CBT journal entry: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var entries = await _repository.GetByDateRangeAsync(startDate, endDate);
                var result = entries.Adapt<IEnumerable<CbtJournalEntryDto>>();
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Fail($"Failed to retrieve entries: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CbtJournalEntryDto>> UpdateEntryAsync(Guid id, UpdateCbtJournalEntryDto dto)
        {
            try
            {
                var entry = await _repository.GetByIdAsync(id);
                if (entry == null)
                    return ServiceResult<CbtJournalEntryDto>.Fail("CBT journal entry not found");

                if (dto.MoodAfter != null)
                {
                    var moodAfter = new EmotionalCoordinates(dto.MoodAfter.Valence, dto.MoodAfter.Arousal);
                    entry.UpdateMoodAfter(moodAfter);
                }

                if (!string.IsNullOrEmpty(dto.Trigger))
                    entry.UpdateEntry(dto.Trigger, entry.AutomaticThought, entry.Distortion, entry.RationalResponse);

                if (!string.IsNullOrEmpty(dto.AutomaticThought))
                    entry.UpdateEntry(entry.Trigger, dto.AutomaticThought, entry.Distortion, entry.RationalResponse);

                if (!string.IsNullOrEmpty(dto.RationalResponse))
                    entry.UpdateEntry(entry.Trigger, entry.AutomaticThought, entry.Distortion, dto.RationalResponse);

                if (dto.Distortion.HasValue)
                    entry.UpdateEntry(entry.Trigger, entry.AutomaticThought, dto.Distortion.Value, entry.RationalResponse);

                await _unitOfWork.SaveChangesAsync();

                var result = entry.Adapt<CbtJournalEntryDto>();
                return ServiceResult<CbtJournalEntryDto>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<CbtJournalEntryDto>.Fail($"Failed to update CBT journal entry: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteEntryAsync(Guid id)
        {
            try
            {
                var entry = await _repository.GetByIdAsync(id);
                if (entry == null)
                    return ServiceResult.Fail("CBT journal entry not found");

                _repository.Delete(entry);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Ok("CBT journal entry deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Failed to delete CBT journal entry: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetLatestEntriesAsync(int count = 10)
        {
            try
            {
                var entries = await _repository.GetLatestEntriesAsync(count);
                var result = entries.Adapt<IEnumerable<CbtJournalEntryDto>>();
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Fail($"Failed to retrieve latest entries: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDistortionAsync(CognitiveDistortion distortion)
        {
            try
            {
                var entries = await _repository.GetByDistortionAsync(distortion);
                var result = entries.Adapt<IEnumerable<CbtJournalEntryDto>>();
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<CbtJournalEntryDto>>.Fail($"Failed to retrieve entries by distortion: {ex.Message}");
            }
        }
    }
}
