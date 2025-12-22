using Life.Domain.Professional;
using System;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface IDeepWorkSessionRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<DeepWorkSession> GetByIdAsync(Guid id);
        Task AddAsync(DeepWorkSession session);
        void Update(DeepWorkSession session);
        void Delete(DeepWorkSession session);
    }
}
