using Life.Domain.Physiology;
using System;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface ISleepArchitectureRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<SleepArchitecture> GetByIdAsync(Guid id);
        Task AddAsync(SleepArchitecture sleepArchitecture);
        void Update(SleepArchitecture sleepArchitecture);
        void Delete(SleepArchitecture sleepArchitecture);
    }
}
