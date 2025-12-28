using Life.Domain.Professional;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface IDeepWorkSessionRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<DeepWorkSession?> GetByIdAsync(Guid id);
        Task<IEnumerable<DeepWorkSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<DeepWorkSession>> GetIncompleteSessionsAsync();
        Task<IEnumerable<DeepWorkSession>> GetOptimalFlowSessionsAsync();
        Task AddAsync(DeepWorkSession session);
        void Update(DeepWorkSession session);
        void Delete(DeepWorkSession session);
    }
}
