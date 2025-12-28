using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Life.Application.Common;
using Life.Application.DTOs;
using Life.Domain.Psychology;

namespace Life.Application.Interfaces
{
    public interface ICbtJournalService
    {
        Task<ServiceResult<CbtJournalEntryDto>> CreateEntryAsync(CreateCbtJournalEntryDto dto);
        Task<ServiceResult<CbtJournalEntryDto>> GetEntryAsync(Guid id);
        Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<CbtJournalEntryDto>> UpdateEntryAsync(Guid id, UpdateCbtJournalEntryDto dto);
        Task<ServiceResult> DeleteEntryAsync(Guid id);
        Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetLatestEntriesAsync(int count = 10);
        Task<ServiceResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDistortionAsync(CognitiveDistortion distortion);
    }
}
